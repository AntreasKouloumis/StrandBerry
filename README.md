<p align="center"><img src=".github/icon.png" width="96" alt="StrandBerry"></p>

# StrandBerry

A pass-the-phone party game for 4 to 8 players. Shipwrecked fruits gather food, water and wood, build a raft, and vote on who becomes dinner. English and Greek.

Made for Unity 6000.3.9f1. Version 0.1.6.

## Play it

- On the computer: open the project in Unity, set the Game view to a portrait size such as 1080x2280, and press Play.
- On an Android phone: connect it with USB debugging switched on and run `Controls/Build APK.bat`. The file is saved as `Builds/StrandBerry.apk`, also when no phone is connected. Unity must be closed or have another project open.

## Change things

| What | Where in `Assets/StrandBerry` |
| --- | --- |
| Tuning numbers | `Scripts/Rules/Balance.cs` |
| Rules | `Scripts/Rules/Match.cs` |
| Words, English and Greek | `Scripts/App/Texts.cs` |
| Screens | `Scripts/App/Screens.cs`, styles in `Resources/StrandBerry/Game.uss` |
| Raft and island | `Scripts/App/Island.cs` |
| Pictures and icon | `Resources/StrandBerry/Art` and `Icons`, made by the Blender scripts in the `ArtSource` folder of the project |

Rules tests: Window > General > Test Runner > EditMode > Run All.

Bagel Fat One, Figtree, Dela Gothic One and Commissioner are under the SIL Open Font License (`Assets/StrandBerry/Licenses`).
