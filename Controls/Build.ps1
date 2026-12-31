# Builds Builds\StrandBerry.apk with the installed Unity 6, then installs it on a phone connected by USB.
# UnityRoots is only passed by tests. Normally the Unity Hub folders are found automatically.
param([string[]]$UnityRoots)
$ErrorActionPreference = 'Stop'
$project = Split-Path -Parent $PSScriptRoot
$apk = Join-Path $project 'Builds/StrandBerry.apk'
$log = Join-Path $project 'Logs/build.log'

function Stop-With($message) { Write-Host ''; Write-Host $message -ForegroundColor Yellow; exit 1 }

# Unity ends with the same exit code for every problem, so the reason comes from its log and from what it prints.
# That the project is open already is only printed.
function Get-Reason($log, $said) {
    $lines = @(foreach ($file in $log, $said) { if (Test-Path $file) { Get-Content $file } })
    $errors = @($lines | Where-Object { $_ -match '^\S.*\(\d+,\d+\): error ' } | Select-Object -Unique)
    if ($errors.Count -gt 0) {
        $first = $errors[0] -replace '^.*[\\/](?=[^\\/]+\(\d+,\d+\): error )', '' -replace ' and no accessible extension method.*$', ''
        return "The code has $($errors.Count) compile error(s). The first one:`n$first"
    }
    if ($lines -match 'another Unity instance is running|Multiple Unity instances cannot open') { return 'This project is open in Unity. Close it, then run this again.' }
    if ($lines -match 'No valid Unity Editor license') { return 'Unity has no license. Sign in to Unity Hub, then run this again.' }
    return 'The reason is in the log.'
}

if (-not $UnityRoots) {
    $UnityRoots = @(Join-Path $env:ProgramFiles 'Unity/Hub/Editor')
    # Unity Hub stores a custom install folder as one quoted string.
    $custom = Join-Path $env:APPDATA 'UnityHub/secondaryInstallPath.json'
    if (Test-Path $custom) {
        $folder = Get-Content $custom -Raw | ConvertFrom-Json
        if ($folder) { $UnityRoots += $folder }
    }
}

$found = @(foreach ($root in $UnityRoots) {
    if (Test-Path $root) {
        Get-ChildItem $root -Directory | Where-Object { $_.Name -match '^6000\.(\d+)\.(\d+)f(\d+)$' } | ForEach-Object {
            [pscustomobject]@{
                Name = $_.Name
                Order = [int]$Matches[1] * 1000000 + [int]$Matches[2] * 1000 + [int]$Matches[3]
                Exe = Join-Path $_.FullName 'Editor/Unity.exe'
                Android = Join-Path $_.FullName 'Editor/Data/PlaybackEngines/AndroidPlayer'
            }
        }
    }
})
if ($found.Count -eq 0) { Stop-With 'Unity 6 was not found. Install it in Unity Hub > Installs > Install Editor, with Android Build Support ticked.' }
$ready = @($found | Where-Object { (Test-Path $_.Exe) -and (Test-Path $_.Android) } | Sort-Object Order -Descending)
if ($ready.Count -eq 0) {
    Stop-With ("Unity " + $found[0].Name + " has no Android Build Support.`nUnity Hub > Installs > gear icon > Add modules > tick Android Build Support and both items under it > Install.")
}

# Stay on the version the project already uses, when it is installed.
$used = (Get-Content (Join-Path $project 'ProjectSettings/ProjectVersion.txt') | Select-Object -First 1) -replace '^m_EditorVersion:\s*', ''
$unity = $ready | Where-Object { $_.Name -eq $used } | Select-Object -First 1
if (-not $unity) { $unity = $ready[0] }

New-Item -ItemType Directory -Force (Join-Path $project 'Logs') | Out-Null
if (Test-Path $apk) { Remove-Item $apk }
if (Test-Path $log) { Remove-Item $log -ErrorAction SilentlyContinue }   # An old log would give an old reason.
Write-Host ("Building with Unity " + $unity.Name + ". The first build is the slowest. Keep this window open.")
$options = @('-batchmode', '-projectPath', "`"$project`"", '-buildTarget', 'Android', '-executeMethod', 'StrandBerry.ProjectSetup.BuildFromControls', '-logFile', "`"$log`"")
$said = Join-Path $project 'Logs/build-output.txt'
$run = Start-Process -FilePath $unity.Exe -ArgumentList $options -PassThru -NoNewWindow -RedirectStandardOutput $said
$null = $run.Handle   # Windows PowerShell only reports the exit code if the handle was read.
$run.WaitForExit()
if ($run.ExitCode -ne 0 -or -not (Test-Path $apk)) {
    Stop-With ("The build failed. " + (Get-Reason $log $said) + "`nDetails: $log")
}
Write-Host "APK saved: $apk" -ForegroundColor Green

$adb = Join-Path $unity.Android 'SDK/platform-tools/adb.exe'
$phones = @()
if (Test-Path $adb) {
    $ErrorActionPreference = 'Continue'   # adb writes normal messages to the error stream.
    $phones = @(& $adb devices 2>$null | Where-Object { $_ -match '^\S+\s+device\s*$' } | ForEach-Object { ($_ -split '\s+')[0] })
}
# The build itself worked, so from here on the exit code stays 0.
if ($phones.Count -eq 0) {
    Write-Host "No phone with USB debugging is connected, so nothing was installed.`nConnect it and run this again, or copy the APK to the phone and open it there." -ForegroundColor Yellow
    exit 0
}
foreach ($phone in $phones) {
    $answer = (& $adb -s $phone install -r $apk 2>&1 | Out-String).Trim()
    Write-Host $answer
    if ($LASTEXITCODE -ne 0) {
        if ($answer -match 'INSTALL_FAILED_UPDATE_INCOMPATIBLE') {
            Write-Host 'The StrandBerry on the phone was built somewhere else, so Android does not let this one replace it. Uninstall it on the phone, then run this again.' -ForegroundColor Yellow
            exit 0
        }
        Write-Host 'The phone refused the install. Unlock it, accept any prompt, then run this again.' -ForegroundColor Yellow
        exit 0
    }
}
Write-Host 'StrandBerry is installed on the phone.' -ForegroundColor Green
exit 0
