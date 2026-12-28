using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace StrandBerry
{
    /// <summary>Every screen of the game. Each one clears the column and builds itself again.</summary>
    public sealed partial class Game
    {
        // Screen colours of the fruits, in the order of the pictures.
        static readonly int[] Hues = { 0xffb81c, 0xf0384a, 0x7cc644, 0x4f73f2, 0xff8a1f, 0x9a58dc, 0xff9d9d, 0x96613c };
        const int White = 0xffffff, Sand = 0xf7c36c, Sea = 0x18a7b5, Coral = 0xff7a5c, Night = 0x1c2b4a, Lime = 0x7cc644, Sun = 0xffb81c;

        static string T(string key, params object[] args) { return Texts.Get(key, args); }
        int Fruit(int i) { return match.P(i).fruit; }
        string Name(int i) { return Texts.Name(Fruit(i)); }
        string Who(int i) { return Texts.Who(Fruit(i)); }
        string Names(IEnumerable<int> l) { return Texts.List(l.Select(Name)); }
        string Face(int i, string mood) { return "fruit_" + Fruit(i) + "_" + mood; }

        static string IconOf(Item k)
        {
            return "icon_" + (k == Item.Food ? "fish" : k == Item.Water ? "water" : k.ToString().ToLowerInvariant());
        }

        /// <summary>Starts a new screen and returns its content. A dark background gets white text.</summary>
        VisualElement Open(int colour, bool dark, Action again, Action back = null, bool scene = false)
        {
            ticking = false; sun = null; rebuild = again; onBack = back;
            column.Clear();
            root.EnableInClassList("greek", Texts.Greek);
            root.EnableInClassList("latin", !Texts.Greek);
            column.EnableInClassList("onDark", dark);
            column.RemoveFromClassList("hue");
            column.style.backgroundColor = Hex(colour);
            var scroll = new ScrollView(ScrollViewMode.Vertical) { horizontalScrollerVisibility = ScrollerVisibility.Hidden, verticalScrollerVisibility = ScrollerVisibility.Hidden };
            scroll.AddToClassList("scroll");
            scroll.contentContainer.AddToClassList("content");
            column.Add(scroll);
            page = scroll.contentContainer;
            hasScene = scene;
            ApplySafeArea();
            return page;
        }

        bool hasScene;
        /// <summary>A picture at the top may lie under the camera hole. Text and buttons may not.</summary>
        void ApplySafeArea()
        {
            if (page == null) return;
            page.style.paddingTop = hasScene ? 0 : safeTop;
            page.style.paddingBottom = safeBottom;
        }

        VisualElement OpenFor(int i, Action again, Action back = null)
        {
            int f = Fruit(i);
            var p = Open(Hues[f], f % 2 == 1, again, back).Box("pad");
            column.AddToClassList("hue");
            return p;
        }

        // ---- Home and rules

        void Home()
        {
            match = null;
            int n = picked.Count;
            var p = Open(Sand, false, Home, null, true);
            p.Add(new Island("day", 15, 5, new[] { (0, "ok"), (1, "sly"), (6, "scared"), (2, "ok"), (5, "sly") }));
            var title = p.Text("StrandBerry", "big title");
            title.style.top = Mathf.Max(8, safeTop);
            var b = p.Box("pad home");
            b.Text(T("pick"), "big h2");
            var grid = b.Box("grid");
            for (int f = 0; f < Balance.Fruits; f++)
            {
                int fruit = f, at = picked.IndexOf(f);
                var t = grid.Button("tile" + (at < 0 ? " off" : ""), () => { if (!picked.Remove(fruit)) picked.Add(fruit); sounds.Play("tick"); SaveSettings(); Home(); });
                t.Picture("fruit_" + f + "_ok", "tileFruit");
                t.Text(Texts.Name(f), "tileName");
                if (at >= 0) t.Text((at + 1).ToString(), "big seat");
            }
            var set = b.Box("row");
            set.Button("setting", () => { timer = !timer; SaveSettings(); Home(); }, timer ? T("timerOn", Balance.TurnSeconds) : T("timerOff"));
            set.Button("setting", () => { sounds.On = !sounds.On; sounds.Play("good"); SaveSettings(); Home(); }, T(sounds.On ? "soundOn" : "soundOff"));
            set.Button("setting", RulesPage, T("rules"));
            set.Button("setting other", () => { Texts.Greek = !Texts.Greek; SaveSettings(); Home(); }, T("language"));
            var end = b.Box("end");
            var saved = LoadSaved();
            if (saved != null) end.Button("dark", () => Resume(saved), T("resume", saved.day));
            end.Button("go", () => NewGame(false), n < Balance.MinPlayers ? T("few") : T("start", n)).SetEnabled(n >= Balance.MinPlayers);
            end.Button("", () => NewGame(true), T("bots", Mathf.Max(3, n - 1))).SetEnabled(n >= Balance.MinPlayers);
        }

        void RulesPage()
        {
            var p = Open(White, false, RulesPage, Home).Box("pad");
            p.Text(T("rules"), "big h1");
            for (int k = 0; k < Texts.Rules.Length; k++)
            {
                var r = p.Box("rule");
                r.Text((k + 1).ToString(), "big ruleNumber");
                r.Text(Texts.Rules[k][Texts.Greek ? 1 : 0], "grow");
            }
            p.Box("end").Button("go", Home, T("back"));
        }

        // ---- Heads-up display

        void Hud(VisualElement p)
        {
            int n = match.Living.Count;
            var h = p.Box("hud");
            void Part(string art, string big, string small, bool low = false)
            {
                var c = h.Box("hudPart");
                c.Picture(art, "hudIcon");
                c.Text(big, "big hudNumber" + (low ? " low" : ""));
                c.Text(small, "hudText");
            }
            Part("icon_fish", S.food.ToString(), T("food"), S.food < n);
            Part("icon_water", S.water.ToString(), T("water"), S.water < n);
            Part("icon_steal", T("seatsOf", match.Seats, n), T("seats"));
            Part("icon_storm", T("day", S.day), match.LastDay ? T("stormTonight") : S.day < Balance.StormMin ? T("stormFrom", Balance.StormMin) : T("stormNear"));
        }

        // ---- Passing the phone

        /// <summary>Nothing secret is on this screen. turn is false when the phone only changes hands for a trade.</summary>
        void Pass(int i, Action open, bool turn)
        {
            var p = OpenFor(i, () => Pass(i, open, turn));
            p.AddToClassList("centre");
            if (turn)
            {
                Hud(p);
                p.Text(match.LastDay ? T("lastDay") : T("rain", S.rain), "b");
            }
            p.Box("disc").Picture(Face(i, "ok"), "discFruit").Pop();
            p.Text(T(match.Practice ? "yourTurn" : "passTo"), "b");
            p.Text(Name(i), "big name");
            p.Add(new HoldButton(open));
            if (!turn) return;
            bool sure = false;
            Button quit = null;
            quit = p.Button("quiet", () =>
            {
                if (sure) { Saved = ""; Home(); return; }
                sure = true; quit.Q<Label>().text = T("quitSure");
            }, T("quit"));
        }

        // ---- A turn

        void Clock(VisualElement p)
        {
            if (!Timed) return;
            sun = p.Box("sun").Box("sunBar");
            sun.style.width = Length.Percent(Mathf.Clamp01(left / Balance.TurnSeconds) * 100);
        }

        void Turn(string note)
        {
            int i = match.Current; var me = match.P(i);
            var p = OpenFor(i, () => Turn(note));
            Clock(p);
            ticking = true;
            if (S.haul.job != Job.None) { Haul(p); return; }

            var who = p.Box("who");
            who.Picture(Face(i, "sly"), "whoFruit");
            who.Text(T("what", Name(i)), "big whoText");
            Hud(p);
            if (note != null) p.Text(note, "say b").Pop();

            var jobs = p.Box("jobs");
            void Do(Job job, string art, string name, string info)
            {
                var b = jobs.Button("job", () => { match.Start(job); sounds.Play("good"); Turn(null); });
                b.Picture(art, "jobIcon");
                b.Text(name, "big jobName");
                b.Text(info, "jobInfo");
            }
            Do(Job.Fish, "icon_fish", T("fish"), T("fishInfo"));
            Do(Job.Water, "icon_water", T("waterJob"), T("waterInfo", S.rain));
            Do(Job.Wood, "icon_wood", T("wood"), T("woodInfo", Balance.SeatWood - S.wood % Balance.SeatWood));
            Do(Job.Wreck, "icon_wreck", T("wreck"), T("wreckInfo"));
            if (match.CanSteal)
            {
                var b = p.Button("dark wide", () => { match.Start(Job.Steal); sounds.Play("sly"); Turn(null); });
                b.Picture("icon_steal", "wideIcon");
                var t = b.Box("grow");
                t.Text(T("steal"), "big wideName"); t.Text(T("stealInfo", match.Seats), "wideInfo");
            }
            var bag = p.Box("bag end");
            bag.Text(T("bag"), "b");
            void Row(string art, string name, string info, string label, Action act)
            {
                var r = bag.Box("bagRow");
                r.Picture(art, "bagIcon");
                var t = r.Box("grow");
                t.Text(name, "b"); if (info != null) t.Text(info, "bagInfo");
                if (act != null) r.Button("bagButton", act, label);
            }
            void Ration(Item k, int n, string words)
            {
                if (n > 0) Row(IconOf(k), T(words, n), null, T("give"), () => { match.Give(i, k); Turn(T("gave", T("the." + k))); });
            }
            Ration(Item.Food, me.food, "hiddenFood");
            Ration(Item.Water, me.water, "hiddenWater");
            foreach (var g in me.items.GroupBy(k => k).OrderByDescending(g => match.CanUse(i, g.Key)))
            {
                var k = g.Key;
                Row(IconOf(k), (g.Count() > 1 ? g.Count() + " x " : "") + Texts.Item(k), T("info." + k), T(k == Item.Gun ? "aim" : "use"),
                    !match.CanUse(i, k) ? (Action)null : () => { if (Match.Aims(k)) Aim(k); else { sounds.Play("good"); Turn(Tell(match.Use(i, k))); } });
            }
            if (!S.traded && match.Living.Count > 1) bag.Button("tradeButton", () => Aim(Item.None), T("trade"));
        }

        /// <summary>Chooses a fruit for an item, or for a trade when k is None.</summary>
        void Aim(Item k)
        {
            int i = match.Current;
            var p = OpenFor(i, () => Aim(k), () => Turn(null));
            Clock(p);
            ticking = true;
            var who = p.Box("who");
            if (k != Item.None) who.Picture(IconOf(k), "whoIcon");
            who.Text(k == Item.None ? T("tradeWith") : T("aimAt", Texts.Item(k)), "big whoText");
            Faces(p, match.Living.Where(x => x != i), "ok", to =>
            {
                if (k == Item.None) { FillBox(i, to, box => Offer(i, to, box), () => Turn(null)); return; }
                var e = match.Use(i, k, to);
                if (k == Item.Gun) { var note = Tell(e); Bang(() => Turn(note)); return; }
                sounds.Play("sly");
                Turn(Tell(e));
            });
            p.Box("end").Button("", () => Turn(null), T("back"));
        }

        void Faces(VisualElement p, IEnumerable<int> l, string mood, Action<int> pressed)
        {
            var g = p.Box("grid faces");
            foreach (int x in l)
            {
                int to = x;
                var b = g.Button("face", () => pressed(to));
                b.Picture(Face(x, mood), "faceFruit");
                b.Text(Name(x), "tileName b");
            }
        }

        string Tell(Effect e)
        {
            string whose = e.target >= 0 ? Texts.Whose(Fruit(e.target)) : "";
            switch (e.item)
            {
                case Item.Baro: return T("did.Baro" + Mathf.Min(e.days, 2), e.days);
                case Item.Crab: return T("did.Crab", Who(e.target));
                case Item.Spy: return T("did.Spy", whose, Texts.Bag(e.bag));
                case Item.Hook: return e.loot == Item.None ? T("did.Hook0", whose) : T("did.Hook", Texts.Lower(e.loot));
                case Item.Gun: return S.today.shots.Last().pan ? T("did.GunPan") : T("did.Gun", whose, Texts.Bag(e.bag));
                default: return T("did." + e.item);
            }
        }

        /// <summary>What the chosen job brought. The player decides what the camp gets.</summary>
        void Haul(VisualElement p)
        {
            var h = S.haul;
            var got = p.Box("got");
            var pics = got.Box("haul");
            void Pics(string art, int n) { for (int k = 0; k < n; k++) pics.Picture(art, n == 1 ? "haulOne" : "haulIcon").Pop(k * .07f); }
            void Words(string head, string info) { got.Text(head, "big h1 middle"); got.Text(info, "info middle"); }
            var row = p.Box("row duo");
            if (h.job == Job.Steal)
            {
                Pics("icon_steal", 1);
                Words(T("waitRaft"), T("waitInfo", match.Seats));
                row.Button("dark choice", () => { match.Cancel(); Turn(null); }, T("goBack"));
                row.Button("go choice", () => Bank(false), T("doIt"));
            }
            else if (h.job == Job.Wreck)
            {
                Pics(IconOf(h.item), 1);
                Words(Texts.Item(h.item), T("info." + h.item));
                row.Button("go choice", () => Bank(false), T("toBag"));
            }
            else if (h.job == Job.Wood && h.bitten)
            {
                Pics("icon_snake", 1);
                Words(T("bite"), T("biteInfo"));
                row.Button("go choice", () => Bank(false), T("limp"));
            }
            else if (h.job == Job.Wood)
            {
                Pics("icon_wood", h.n);
                Words(Texts.Count("logs", h.n), match.CanCarryMore ? T("logRisk", Balance.SnakeOdds - h.risk) : T("logFull"));
                row.Button("dark choice", () => { match.Deeper(); sounds.Play(S.haul.bitten ? "bad" : "good"); Turn(null); }, T("more")).SetEnabled(match.CanCarryMore);
                row.Button("go choice", () => Bank(false), T("takeBack", h.n));
            }
            else
            {
                bool fish = h.job == Job.Fish;
                Pics(fish ? "icon_fish" : "icon_water", h.n);
                Words(T(fish ? "gotFood" : "gotWater", h.n), T("gotInfo"));
                row.Button("dark choice", () => { sounds.Play("sly"); Bank(true); }, T("hide", h.n - 1));
                row.Button("go choice", () => Bank(false), h.n == 1 ? T("giveIt") : T("giveAll", h.n));
            }
        }

        // ---- Trade. The clock stands still until the phone is back.

        void FillBox(int from, int to, Action<Item> send, Action back)
        {
            var p = OpenFor(from, () => FillBox(from, to, send, back), back);
            var who = p.Box("who");
            who.Picture(Face(to, "ok"), "whoFruit");
            who.Text(T("box"), "big whoText");
            p.Text(T("boxInfo"), "info");
            foreach (var g in match.P(from).Bag().GroupBy(k => k))
            {
                var k = g.Key;
                var b = p.Button("wide", () => send(k));
                b.Picture(IconOf(k), "wideIcon");
                b.Text(Texts.Item(k), "b grow");
            }
            p.Button("dark", () => send(Item.None), T("empty"));
            p.Box("end").Button("quiet", back, T("back"));
        }

        void Offer(int from, int to, Item box)
        {
            if (match.P(to).bot)
            {
                if (match.BotTrade(to, out var answer)) { match.Trade(from, to, box, answer); Opened(from, answer, () => Turn(null)); }
                else Refused(to);
                return;
            }
            Pass(to, Answer, false);

            void Answer()
            {
                var p = OpenFor(to, Answer);
                var got = p.Box("got");
                got.Picture("box", "haulOne").Pop();
                got.Text(T("offer", Who(from)), "big h1 middle");
                got.Text(T("offerInfo"), "info middle");
                var row = p.Box("row duo");
                row.Button("dark choice", () => Pass(from, () => Refused(to), false), T("refuse"));
                row.Button("go choice", () => FillBox(to, from, mine =>
                {
                    match.Trade(from, to, box, mine);
                    Opened(to, box, () => Pass(from, () => Opened(from, mine, () => Turn(null)), false));
                }, Answer), T("next"));
            }
        }

        void Refused(int by) { S.traded = true; Turn(T("refused", Who(by))); }

        void Opened(int by, Item k, Action next)
        {
            sounds.Play(k == Item.None || Match.Junk(k) ? "bad" : "good");
            Show();
            void Show()
            {
                var p = OpenFor(by, Show);
                var got = p.Box("got");
                got.Picture(k == Item.None ? "box" : IconOf(k), "haulOne").Pop();
                got.Text(k == Item.None ? T("openedNone") : T("opened", Texts.Item(k)), "big h1 middle");
                got.Text(T("openedInfo"), "info middle");
                p.Button("go", next, T("next"));
            }
        }

        // ---- A shot, for everyone to see

        void Bang(Action next)
        {
            var shot = S.today.shots[S.heard++];
            sounds.Play(shot.pan ? "clang" : "bang");
            Show();
            void Show()
            {
                var p = Open(Night, true, Show).Box("pad centre");
                p.Text(T(shot.pan ? "clang" : "bang"), "big bang").Pop();
                p.Picture(shot.pan ? "icon_pan" : "jam_" + Fruit(shot.to), "plate").Pop(.1f);
                p.Text(T(shot.pan ? "pan" : "jam", Who(shot.to)), "big h1 middle");
                p.Text(T(shot.pan ? "panInfo" : "jamInfo", Who(shot.by)), "info middle");
                p.Box("end").Button("go light", next, T("next"));
            }
        }

        // ---- The night

        void Report()
        {
            var t = S.today; int n = match.Living.Count; bool last = match.LastDay;
            string lack = S.water < n ? "noWater" : S.food < n ? "noFood" : null;
            var p = Open(White, false, Report, null, true);
            p.Add(new Island(last ? "storm" : "dusk", S.wood, n, match.Living.Select(i => (Fruit(i), t.steal.Contains(i) ? "sly" : last || lack != null ? "scared" : "ok")).ToList()));
            page.Text(T("fits", Mathf.Min(match.Seats, n), n), "b fits").style.top = Mathf.Max(10, safeTop);
            var b = p.Box("pad sheet");
            b.Text(last ? T("stormHere") : T("night", S.day), "big h1");
            void Row(string art, string words, bool bad = false)
            {
                var r = b.Box("reportRow" + (bad ? " bad" : ""));
                r.Picture(art, "reportIcon");
                r.Text(words, "grow" + (bad ? " b" : ""));
            }
            foreach (var x in t.shots) Row(x.pan ? "icon_pan" : "icon_gun", T("r.shot", Who(x.by), Texts.Whom(Fruit(x.to))), true);
            if (t.caught) Row("icon_steal", T(t.steal.Count < t.needed ? "r.few" : "r.many", Names(t.steal), t.needed), true);
            if (t.fish.who > 0) Row("icon_fish", T("r.fish", t.fish.who, t.fish.got));
            if (t.water.who > 0) Row("icon_water", T("r.water", t.water.who, t.water.got, S.rain));
            if (t.wood.who > 0) Row("icon_wood", T("r.wood", t.wood.who, t.wood.got));
            if (t.wreck > 0) Row("icon_wreck", T("r.wreck", t.wreck));
            if (t.bitten.Count > 0) Row("icon_snake", T("r.bitten", Names(t.bitten)));
            if (t.crab.Count > 0) Row("icon_crab", T("r.crab", Names(t.crab)));
            void Bar(string name, int have, string colour)
            {
                var r = b.Box("needRow");
                r.Text(name, "b needName");
                var bar = r.Box("needBar");
                for (int k = 0; k < n; k++) bar.Box("needPart" + (k < have ? " " + colour : ""));
                r.Text(have < n ? T("short", n - have) : T("for", have, n), "b needText" + (have < n ? " low" : ""));
            }
            Bar(T("Water"), S.water, "blue");
            Bar(T("Food"), S.food, "fishy");
            if (last) b.Text(T(match.Seats == 1 ? "seatInfo1" : "seatInfo2", match.Seats, n));
            b.Box("end").Button("go", Dinner, T(last ? "run" : lack ?? "sleep"));
        }

        // ---- Vote

        void Vote()
        {
            var c = match.Candidates;
            if (c.Count == 1) { Judge(c[0], null); return; }
            if (match.Practice) { Ballot(); return; }
            int left = 3;
            sounds.Play("tick");
            Count();
            void Count()
            {
                var p = Open(Coral, false, Count).Box("pad centre");
                p.Text(T("v." + S.vote.need), "big h1 middle");
                p.Text(T("middle"), "info middle");
                Bats(p);
                var number = p.Text(left.ToString(), "big count").Pop();
                number.schedule.Execute(() =>
                {
                    left--;
                    sounds.Play(left > 0 ? "tick" : "point");
                    if (left > 0) Count(); else Ballot();
                }).ExecuteLater(750);
            }
        }

        void Bats(VisualElement p)
        {
            var l = match.Living.Where(match.HasBat).ToList();
            if (l.Count == 0) return;
            var r = p.Box("say bats");
            r.Picture("icon_bat", "reportIcon");
            r.Text(T("bat", Names(l)), "b grow");
        }

        void Ballot()
        {
            var c = match.Candidates; bool solo = match.Practice;
            var p = Open(Coral, false, Ballot).Box("pad");
            p.Text(solo ? T("v." + S.vote.need) : T("point"), "big h1 middle");
            p.Text(T(solo ? "tapYours" : "tapMost"), "info middle");
            if (S.vote.need == Need.Raft) p.Text(T("raftHas", match.Seats, S.food, S.water, match.Living.Count), "b middle");
            Bats(p);
            Faces(p, c, "scared", i =>
            {
                if (!solo) { Judge(i, null); return; }
                int x = match.BotVote(0, i, out int top, out int all);
                Judge(x, T("fingers", top, all));
            });
            if (solo) return;
            var end = p.Box("end");
            end.Text(T("tied", Name(S.first)), "middle");
            if (c.Count == 2) end.Button("", () => Judge(c[UnityEngine.Random.Range(0, 2)], null), T("coin"));
        }

        void Judge(int i, string fingers)
        {
            var v = match.Condemn(i);
            sounds.Play(v.result == Result.Juice || v.result == Result.Salad ? "eat" : v.result == Result.Left ? "bad" : "sly");
            Show();
            void Show()
            {
                int f = Fruit(i); string who = Who(i), art, head, info = ""; int colour;
                switch (v.result)
                {
                    case Result.Juice: colour = Sea; art = "juice_" + f; head = T("x.Juice", who); info = T("x.JuiceInfo"); break;
                    case Result.Salad: colour = Lime; art = "salad_" + f; head = T("x.Salad", who); info = T("x.SaladInfo"); break;
                    case Result.Saved: colour = Sun; art = "fruit_" + f + "_sly"; head = T("x.Saved" + v.need, who); info = T(S.vote.need != Need.None ? "x.SavedInfo" : "x.SavedAll"); break;
                    case Result.Left: colour = Sand; art = "fruit_" + f + "_scared"; head = T("x.Left", who); break;
                    default: colour = Sea; art = "icon_jacket"; head = T("x.Floated", who); info = T("x.FloatedInfo"); break;
                }
                if (v.bag.Count > 0) info += " " + T("inBag", Texts.Bag(v.bag));
                var p = Open(colour, false, Show).Box("pad centre");
                if (fingers != null) p.Text(fingers, "b");
                p.Picture(art, "plate").Pop();
                p.Text(head, "big h1 middle");
                p.Text(info, "info middle");
                p.Box("end").Button("go", Dinner, T("next"));
            }
        }

        // ---- The end

        void End()
        {
            Saved = "";
            sounds.Play(S.outcome == Outcome.Nobody ? "bad" : "win");
            EndPage();
        }

        void EndPage()
        {
            var all = Enumerable.Range(0, S.players.Count).ToList();
            var home = all.Where(i => match.P(i).gone).ToList();
            bool bots = match.Practice;
            var p = Open(White, false, EndPage, Home, true);
            p.Add(new Island(S.outcome == Outcome.All ? "day" : S.outcome == Outcome.Stolen ? "dusk" : "storm", S.wood, home.Count, new (int, string)[0],
                home.Select(i => (Fruit(i), S.outcome == Outcome.Stolen ? "sly" : "ok")).ToList()));
            var b = p.Box("pad sheet");
            b.Text(T("e." + S.outcome, home.Count, all.Count), "big h1");
            b.Text(T("truth"), "big h2");
            foreach (int i in all.OrderByDescending(i => S.secrets.Count(x => x.who == i)))
            {
                var me = match.P(i);
                var r = b.Box("truth");
                r.Picture(Face(i, me.gone ? "ok" : "dead"), "truthFruit" + (me.gone ? "" : " faded"));
                var t = r.Box("grow");
                t.Text(Name(i), "b truthName");
                var deeds = S.secrets.Where(x => x.who == i).GroupBy(Deed).Select(g => g.Count() > 1 ? T("times", g.Key, g.Count()) : g.Key).ToList();
                var junk = me.items.Where(Match.Junk).Select(Texts.Lower).ToList();
                t.Text(T("f." + me.fate) + " " + (deeds.Count > 0 ? T("secretly", string.Join(", ", deeds)) : T("straight")) + (junk.Count > 0 ? " " + T("kept", string.Join(", ", junk)) : ""), "bagInfo");
            }
            var end = b.Box("end");
            end.Button("go", () => NewGame(bots), T("again"));
            end.Button("", Home, T("change"));
        }

        string Deed(Secret x)
        {
            if (x.target < 0) return T("d." + x.deed);
            int f = Fruit(x.target);
            bool owner = x.deed == StrandBerry.Deed.Crab || x.deed == StrandBerry.Deed.Looked || x.deed == StrandBerry.Deed.StoleItem;
            return T("d." + x.deed, owner ? Texts.Whose(f) : Texts.Whom(f), x.item == Item.None ? "" : Texts.Lower(x.item));
        }
    }
}
