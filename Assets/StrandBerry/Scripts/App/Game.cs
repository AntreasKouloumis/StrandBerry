using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace StrandBerry
{
    /// <summary>Starts the game, runs the order of the screens, and owns the timer and the saved game. The screens are in Screens.cs.</summary>
    public sealed partial class Game : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Launch() { new GameObject("StrandBerry").AddComponent<Game>(); }

        Match match;
        Sounds sounds;
        Music music;
        PanelSettings panel;
        VisualElement root, column, page;
        List<int> picked;
        bool timer;
        Action rebuild, onBack, late;
        // Seconds left on this page of the turn. The clock only runs while the player can act.
        float left; bool ticking; VisualElement sun;
        Vector4 lastFit;

        State S { get { return match.S; } }

        void Awake()
        {
            DontDestroyOnLoad(gameObject);
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            if (Camera.allCamerasCount == 0)
            {
                var cam = new GameObject("Camera").AddComponent<Camera>();
                cam.transform.SetParent(transform);
                cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Hex(0x0c5f77); cam.cullingMask = 0;
                cam.gameObject.AddComponent<AudioListener>();
            }
            sounds = gameObject.AddComponent<Sounds>();
            sounds.On = PlayerPrefs.GetInt("sound", 1) == 1;
            music = gameObject.AddComponent<Music>();
            music.On = PlayerPrefs.GetInt("music", 1) == 1;
            timer = PlayerPrefs.GetInt("timer", 1) == 1;
            Texts.Greek = PlayerPrefs.GetInt("greek", Application.systemLanguage == SystemLanguage.Greek ? 1 : 0) == 1;
            picked = PlayerPrefs.GetString("fruits", "0,1,2,3,4").Split(',').Where(x => x.Length > 0).Select(int.Parse).ToList();

            panel = Instantiate(Resources.Load<PanelSettings>("StrandBerry/Panel"));
            var doc = gameObject.AddComponent<UIDocument>();
            doc.panelSettings = panel;
            root = doc.rootVisualElement;
            root.styleSheets.Add(Resources.Load<StyleSheet>("StrandBerry/Game"));
            root.AddToClassList("root");
            column = root.Box("column");
            column.pickingMode = PickingMode.Position;
        }

        void Start() { Fit(); Home(); }

        void SaveSettings()
        {
            PlayerPrefs.SetInt("sound", sounds.On ? 1 : 0);
            PlayerPrefs.SetInt("music", music.On ? 1 : 0);
            PlayerPrefs.SetInt("timer", timer ? 1 : 0);
            PlayerPrefs.SetInt("greek", Texts.Greek ? 1 : 0);
            PlayerPrefs.SetString("fruits", string.Join(",", picked));
            PlayerPrefs.Save();
        }

        // ---- Saved game: written before every turn and every night, so closing the app loses at most one turn.

        static string Saved { get { return PlayerPrefs.GetString("game", ""); } set { PlayerPrefs.SetString("game", value); PlayerPrefs.Save(); } }
        void Save(bool night) { Saved = (night ? "n" : "t") + JsonUtility.ToJson(S); }

        State LoadSaved()
        {
            try
            {
                var s = Saved.Length < 2 ? null : JsonUtility.FromJson<State>(Saved.Substring(1));
                return s != null && s.players.Count >= Balance.MinPlayers && s.outcome == Outcome.None ? s : null;
            }
            catch (ArgumentException) { return null; }
        }

        void Resume(State s)
        {
            bool night = Saved[0] == 'n';
            match = new Match(s, new System.Random());
            if (night) Report(); else NextTurn();
        }

        // ---- Order of the screens

        void NewGame(bool bots)
        {
            SaveSettings();
            sounds.Play("start");
            step = Step.Pick;
            match = Match.New(picked, bots, new System.Random());
            NextTurn();
        }

        /// <summary>Bots move at once. The next person gets the pass screen. An empty queue ends the lap.</summary>
        void NextTurn()
        {
            if (S.pinched.Count > 0) { CrabPage(); return; }
            while (true)
            {
                if (S.heard < S.today.shots.Count) { Bang(NextTurn); return; }
                if (match.LapDone) break;
                if (!match.P(match.Current).bot)
                {
                    Save(false);
                    sounds.Play("pass");
                    step = Step.Pick;
                    int i = match.Current;
                    Pass(i, OpenTurn, true);
                    return;
                }
                match.BotTurn();
            }
            match.EndLap();
            if (S.outcome != Outcome.None) { End(); return; }
            sounds.Play(match.LastDay ? "thunder" : S.today.caught ? "alarm" : "evening");
            Save(true);
            Report();
        }

        void OpenTurn() { sounds.Play("plop"); Go(Step.Find); }

        bool Timed { get { return timer && S.day >= Balance.TimerFromDay; } }

        void Update()
        {
            Fit();
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (menu != null) CloseMenu(); else if (onBack != null) onBack(); else if (match != null) OpenMenu();
            }
#endif
            if (!ticking || !Timed || menu != null) return;
            int before = Mathf.CeilToInt(left);
            left -= Time.unscaledDeltaTime;
            if (sun != null) sun.style.width = Length.Percent(Mathf.Clamp01(left / Balance.TurnSeconds) * 100);
            if (left < 3 && Mathf.CeilToInt(left) < before && left > 0) sounds.Play("tick");
            if (left <= 0) TimeUp();
        }

        /// <summary>A running job is given to the camp in full. Without a job the fruit goes fishing. On the trade page the turn ends. late is what happens on a page outside of a turn.</summary>
        void TimeUp()
        {
            ticking = false;
            if (late != null) { sounds.Play("bad"); late(); return; }
            if (step == Step.Find) { Go(Step.Pick); return; }
            if (step == Step.Trade) { EndTurn(); return; }
            match.Cancel();
            if (S.haul.job == Job.None) match.Start(Job.Fish);
            if (S.haul.job == Job.Fish && step != Step.Result) match.Catch(-1);      // Waiting must not beat a catch.
            sounds.Play("bad");
            Bank(false);
        }

        void Bank(bool hide)
        {
            ticking = false;
            var h = S.haul;
            if (!hide) sounds.Play(h.job == Job.Fish && h.n > 0 ? "giveFood" : h.job == Job.Water && h.n > 0 ? "giveWater" : h.job == Job.Wood && h.n > 0 ? "giveWood" : "good");
            match.Bank(hide);
            // Thieves and watchers stay at the raft until the night, so they do not trade. Both turns end alike, and nobody can tell them apart.
            if (h.job == Job.Steal || h.job == Job.Watch) { EndTurn(); return; }
            if (match.P(match.Current).alive) Go(Step.Trade); else Perished(match.Current);
        }

        void EndTurn()
        {
            ticking = false;
            match.EndTurn();
            NextTurn();
        }

        /// <summary>After the report and after every verdict: share or betray, end the game or start the next day.</summary>
        void Dinner()
        {
            int day = S.day;
            if (match.Night()) { PactStart(); return; }
            if (S.outcome != Outcome.None) { End(); return; }
            if (S.day != day) NextTurn();
        }

        // ---- Fitting the screen

        /// <summary>The column is always 400 units wide. On short and wide screens it stands in the middle.</summary>
        void Fit()
        {
            float w = panel.targetTexture ? panel.targetTexture.width : Screen.width, h = panel.targetTexture ? panel.targetTexture.height : Screen.height;
            var safe = panel.targetTexture ? new Rect(0, 0, w, h) : Screen.safeArea;
            var fit = new Vector4(w, h, safe.yMin, safe.yMax);
            if (fit == lastFit || w < 1 || h < 1) return;
            lastFit = fit;
            float scale = Mathf.Min(w / 400, h / 711);
            panel.scaleMode = PanelScaleMode.ConstantPixelSize;
            panel.scale = scale;
            safeTop = (h - safe.yMax) / scale; safeBottom = safe.yMin / scale;
            if (rebuild != null) ApplySafeArea();
        }

        float safeTop, safeBottom;

        static Color Hex(int rgb) { return new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255); }
    }
}
