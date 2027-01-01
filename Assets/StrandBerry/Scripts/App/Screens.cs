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
        const int White = 0xffffff, Sand = 0xf7c36c, Sea = 0x18a7b5, Coral = 0xff7a5c, Night = 0x1c2b4a, Dusk = 0x4a2f9e, Lime = 0x7cc644, Sun = 0xffb81c;

        static string T(string key, params object[] args) { return Texts.Get(key, args); }
        int Fruit(int i) { return match.P(i).fruit; }
        string Name(int i) { return Texts.Name(Fruit(i)); }
        string Who(int i) { return Texts.Who(Fruit(i)); }
        string Names(IEnumerable<int> l) { return Texts.List(l.Select(Name)); }
        string Face(int i, string mood) { return "fruit_" + Fruit(i) + "_" + Mood(i, mood); }
        /// <summary>A fruit that would not live through a hungry night looks like it on every page.</summary>
        string Mood(int i, string mood)
        {
            if (mood == "dead" || !match.P(i).alive || match.P(i).gone) return mood;
            return Ailing(i, mood);
        }
        string Ailing(int i, string mood) { return match.Sick(i) ? "sick" : match.Starving(i) ? "hungry" : mood; }

        /// <summary>The red or green warning for a weak fruit. key is "tag" for a word, "weak" for a short line, or "weakYou" for the fruit itself.</summary>
        VisualElement Warn(VisualElement p, int i, string key, string classes)
        {
            if (!match.P(i).alive || !match.Weak(i)) return null;
            bool sick = match.Sick(i);
            return p.Text(T(key + (sick ? ".sick" : ".hungry")), "b middle warn " + (sick ? "warnSick " : "") + classes).Pulse();
        }

        static string IconOf(Item k)
        {
            return "icon_" + (k == Item.Food ? "fish" : k == Item.Water ? "water" : k.ToString().ToLowerInvariant());
        }

        /// <summary>Starts a new screen and returns its content. A dark background gets white text.</summary>
        VisualElement Open(int colour, bool dark, Action again, Action back = null, bool scene = false)
        {
            ticking = false; sun = null; late = null; rebuild = again; onBack = back;
            column.Clear();
            column.EnableInClassList("greek", Texts.Greek);
            column.EnableInClassList("latin", !Texts.Greek);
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
            if (match != null) MenuButton();
            return page;
        }

        bool hasScene;
        /// <summary>A picture at the top may lie under the camera hole. Text and buttons may not.</summary>
        void ApplySafeArea()
        {
            if (page == null) return;
            page.style.paddingTop = hasScene ? 0 : safeTop + (match != null ? Bar : 0);
            var burger = column.Q(className: "burger");
            if (burger != null) burger.style.top = safeTop + 8;
            page.style.paddingBottom = safeBottom;
        }

        VisualElement OpenFor(int i, Action again, Action back = null)
        {
            int f = Fruit(i);
            var p = Open(Hues[f], f % 2 == 1, again, back).Box("pad");
            column.AddToClassList("hue");
            music.Play("day");
            return p;
        }

        // ---- Home and rules

        void Home()
        {
            match = null;
            int n = picked.Count;
            var p = Open(Sand, false, Home, null, true);
            music.Play("home");
            // The chosen fruits stand on the beach, in seating order.
            string[] moods = { "ok", "sly", "scared", "ok", "sly" };
            var isle = new Island("day", 15, Mathf.Max(Balance.PracticePlayers, n), picked.Select((f, k) => (f, moods[k % moods.Length])).ToList());
            // A short screen shows a little less sky.
            isle.style.marginTop = -Mathf.Clamp(756 - lastFit.y / panel.scale, 0, 40);
            p.Add(isle);
            var title = p.Text("StrandBerry", "big title");
            title.style.top = Mathf.Max(8, safeTop);
            var b = p.Box("pad home");
            b.Text(T("pick"), "big h2");
            var grid = b.Box("grid");
            for (int f = 0; f < Balance.Fruits; f++)
            {
                int fruit = f, at = picked.IndexOf(f);
                var t = grid.Button("tile" + (at < 0 ? " off" : ""), () => { if (!picked.Remove(fruit)) picked.Add(fruit); sounds.Play("plop"); SaveSettings(); Home(); });
                t.Picture("fruit_" + f + "_ok", "tileFruit");
                t.Text(Texts.Name(f), "tileName");
                if (at >= 0) t.Text((at + 1).ToString(), "big seat");
            }
            Settings(b, Home, RulesPage);
            var end = b.Box("end");
            var saved = LoadSaved();
            end.Button("go", () => NewGame(false), n < Balance.MinPlayers ? T("few") : T("start", n)).SetEnabled(n >= Balance.MinPlayers);
            var row = end.Box("row duo more");
            if (saved != null) row.Button("dark choice", () => Resume(saved), T("resume", saved.day));
            row.Button("choice", () => NewGame(true), n < Balance.PracticePlayers ? T("botsFew") : T("bots", n - 1)).SetEnabled(n >= Balance.PracticePlayers);
        }

        void RulesPage()
        {
            var p = Open(White, false, RulesPage, Home).Box("pad");
            p.Text(T("rules"), "big h1");
            RulesList(p);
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
            if (!turn && S.vote.need != Need.None) music.Play("vote");
            if (turn)
            {
                Hud(p);
                p.Text(match.LastDay ? T("lastDay") : T("rainToday", T("rain" + S.rain), match.Water(1), match.Water(Balance.Marks)), "b");
            }
            var disc = p.Box("disc");
            disc.Picture(Face(i, "ok"), "discFruit").Pop();
            Warn(disc, i, "weak", "discWarn");
            p.Text(T(match.Practice ? "yourTurn" : "passTo"), "b");
            p.Text(Name(i), "big name");
            p.Add(new HoldButton(open));
        }

        // ---- A turn

        void Clock(VisualElement p)
        {
            if (!Timed) return;
            sun = p.Box("sun").Box("sunBar");
            sun.style.width = Length.Percent(Mathf.Clamp01(left / Balance.TurnSeconds) * 100);
        }

        /// <summary>A turn has five pages: find something on the beach, choose a job, play its small game, decide what the camp gets, and trade.</summary>
        enum Step { Pick, Play, Result, Trade, Find }
        Step step;

        void Go(Step to, string note = null)
        {
            step = to; left = Balance.TurnSeconds;
            Turn(note);
        }

        void Turn(string note)
        {
            if (step == Step.Find) { FindPage(); return; }
            if (step == Step.Pick) { PickJob(); return; }
            if (step == Step.Trade) { TradePage(note); return; }
            if (step == Step.Play)
            {
                if (S.haul.job == Job.Fish) { FishGame(); return; }
                if (S.haul.job == Job.Water) { WaterGame(); return; }
                if (S.haul.job == Job.Wreck) { WreckGame(); return; }
                if (S.haul.job == Job.Wood) { JungleGame(); return; }
                step = Step.Result;     // The raft has no small game.
            }
            var p = OpenFor(match.Current, () => Turn(note));
            Clock(p);
            ticking = true;
            Haul(p, note);
        }

        /// <summary>The morning after a crab. Everybody sees who stays in bed, so nobody wonders why that fruit is skipped.</summary>
        void CrabPage()
        {
            var l = S.pinched;
            var p = Open(Sand, false, CrabPage).Box("pad centre");
            music.Play("day");
            sounds.Play("item_Crab");
            p.Text(T("pinched"), "big h1 middle");
            var beds = p.Box("beds" + (l.Count > 1 ? " bedsMany" : ""));
            foreach (int i in l)
            {
                var bed = beds.Box("bed");
                bed.Box("pillow");
                bed.Picture(Face(i, "scared"), "sleeper");
                bed.Box("blanket"); bed.Box("sheetEdge");
                bed.Picture("icon_crab", "pincher").Pop(.35f);
            }
            p.Text(T("pinchedWho" + Mathf.Min(l.Count, 2), l.Count == 1 ? Who(l[0]) : Names(l)), "big h2 middle");
            p.Text(T("pinchedInfo"), "info middle");
            p.Box("end").Button("go", () => { S.pinched.Clear(); NextTurn(); }, T("next"));
        }

        /// <summary>Every turn starts with a present from the sea. It needs no choice, only one press.</summary>
        void FindPage()
        {
            int i = match.Current; var k = match.Wash();
            var p = OpenFor(i, FindPage);
            Clock(p);
            ticking = true;
            var got = p.Box("got");
            got.Text(T("washed"), "say b middle");
            got.Picture(IconOf(k), "haulOne").Pop();
            got.Text(Texts.Item(k), "big h1 middle");
            got.Text(T("info." + k), "info middle");
            p.Box("end").Button("go", () => { sounds.Play("pick"); Go(Step.Pick); }, T("toBag"));
        }

        /// <summary>Four big buttons that fill the screen. Each one is also a bar: the colour rises to the part of the need that the camp has.</summary>
        void PickJob()
        {
            int i = match.Current, n = match.Living.Count;
            var p = OpenFor(i, PickJob);
            Clock(p);
            ticking = true;
            var who = p.Box("who");
            who.Picture(Face(i, "sly"), "whoFruit");
            who.Text(T("what", Name(i)), "big whoText");
            if (Warn(p, i, "weakYou", "") != null) p.AddToClassList("tight");
            VisualElement row = null;
            void Do(Job job, string art, string name, string info, string camp, string colour, float have, float need)
            {
                if (row == null || row.childCount == 2) row = p.Box("jobs");
                var b = row.Button("job", () => { match.Start(job); sounds.Play("pick"); Go(Step.Play); });
                if (need > 0)
                {
                    var fill = b.Q(className: "top").Box("jobFill " + colour);
                    fill.schedule.Execute(() => fill.style.height = Length.Percent(Mathf.Clamp01(have / need) * 100)).ExecuteLater(60);
                }
                b.Picture(art, "jobIcon");
                b.Text(name, "big jobName");
                b.Text(camp, need > 0 ? "big jobCamp middle" + (have < need && job != Job.Wood ? " low" : "") : "b jobInfo middle");
                b.Text(info, "jobInfo middle");
            }
            Do(Job.Fish, "icon_fish", T("fish"), T("fishInfo", match.Fishes[2]), T("campHas", S.food, n), "fillFood", S.food, n);
            Do(Job.Water, "icon_water", T("waterJob"), T("waterInfo", T("rain" + S.rain), match.Water(1), match.Water(Balance.Marks)), T("campHas", S.water, n), "fillWater", S.water, n);
            Do(Job.Wood, "icon_wood", T("wood"), T("woodInfo", Balance.SeatWood - S.wood % Balance.SeatWood), T("seatsHas", Mathf.Min(match.Seats, n), n), "fillWood", S.wood, n * Balance.SeatWood);
            Do(Job.Wreck, "icon_wreck", T("wreck"), T("wreckInfo"), T("wreckHas"), "", 0, 0);
            if (!match.RaftTempts) return;
            // Two small buttons: take the raft, or spend the day next to it. The second one turns bright when enough fruits have packed for the trip.
            bool packed = match.Suspicious(i);
            var pair = p.Box("row duo raftPair");
            void Half(Job job, string colour, string sound, string name, string info, bool on)
            {
                var b = pair.Button(colour + " choice", () => { match.Start(job); sounds.Play(sound); Go(Step.Play); });
                b.Text(name, "big wideName middle");
                var line = b.Text(info, "wideInfo middle");
                if (colour == "go") line.Pulse();
                b.SetEnabled(on);
            }
            p.AddToClassList("crowded");
            Half(Job.Steal, "dark", "sly", T("steal"), T("stealPact" + Mathf.Min(match.Seats, 2), match.Seats, Balance.Pack), match.CanSteal);
            Half(Job.Watch, packed ? "go" : "dark", "pick", T("watch"), T(packed ? "watchNow" : "watchInfo"), true);
        }

        /// <summary>One line with a reason to trade. It is true, and it never says who has the thing.</summary>
        string TradeHint(int i)
        {
            var me = match.P(i);
            var others = match.Living.Where(x => x != i).Select(match.P).ToList();
            bool Has(Item k) { return others.Any(p => p.Has(k)); }
            if (me.Has(Item.Gun) && !me.Has(Item.Bullet)) return T(Has(Item.Bullet) ? "hintBullet" : "hintNoBullet");
            if (me.Has(Item.Bullet) && !me.Has(Item.Gun)) return T(Has(Item.Gun) ? "hintGun" : "hintNoGun");
            if (!me.Has(Item.Water) && Has(Item.Water)) return T("hintWater");
            if (!me.Has(Item.Food) && Has(Item.Food)) return T("hintFood");
            var things = others.SelectMany(p => p.items).Distinct().OrderBy(k => k).ToList();
            // The same thing for the whole page, another one tomorrow.
            return things.Count == 0 ? T("hintAny") : T("hintThing", Texts.Lower(things[(S.day + i) % things.Count]));
        }

        /// <summary>Every turn ends with this page: the job is done, and now a trade. The bag is here too.</summary>
        void TradePage(string note)
        {
            int i = match.Current; var me = match.P(i);
            var p = OpenFor(i, () => TradePage(note));
            Clock(p);
            ticking = true;
            bool full = me.Bag().Count > 0, open = !S.traded && full && match.Living.Count > 1;
            if (note != null) p.Text(note, "say b").Pop();
            if (open)
            {
                var deal = p.Box("deal");
                var head = deal.Box("who");
                head.Picture("box", "dealBox");
                var words = head.Box("grow");
                words.Text(T("tradeAsk"), "big dealTitle");
                words.Text(TradeHint(i), "dealInfo");
                Tiles(deal, match.Living.Where(x => x != i), "ok", to => FillBox(i, to, box => Offer(i, to, box), () => Turn(null)));
            }
            else p.Text(T(S.traded || full ? "tradeDone" : "tradeEmpty"), "big h2 middle");

            var bag = p.Box("bag");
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
                if (n > 0) Row(IconOf(k), T(words, n), null, T("give"), () => { match.Give(i, k); sounds.Play(k == Item.Food ? "giveFood" : "giveWater"); Turn(T("gave", T("the." + k))); });
            }
            Ration(Item.Food, me.food, "hiddenFood");
            Ration(Item.Water, me.water, "hiddenWater");
            foreach (var g in me.items.GroupBy(k => k).OrderByDescending(g => match.CanUse(i, g.Key)))
            {
                var k = g.Key;
                Row(IconOf(k), (g.Count() > 1 ? g.Count() + " x " : "") + Texts.Item(k), T(k == Item.Gun && !me.Has(Item.Bullet) ? "info.GunEmpty" : "info." + k), T(k == Item.Gun ? "aim" : "use"),
                    !match.CanUse(i, k) ? (Action)null : () => { if (Match.Aims(k)) Aim(k); else { sounds.Play("item_" + k); After(match.Use(i, k)); } });
            }
            if (me.Bag().Count == 0) bag.Text(T("bagEmpty"), "bagInfo");
            // A full bag can be longer than the screen, so this button stays in place below it.
            var foot = column.Box("foot");
            foot.style.paddingBottom = 16 + safeBottom;
            foot.Button(open ? "dark" : "go", EndTurn, T(open ? "noTrade" : "endTurn"));
        }

        /// <summary>Chooses a fruit for an item.</summary>
        void Aim(Item k)
        {
            int i = match.Current;
            var p = OpenFor(i, () => Aim(k), () => Turn(null));
            Clock(p);
            ticking = true;
            var who = p.Box("who");
            who.Picture(IconOf(k), "whoIcon");
            who.Text(k == Item.Crab ? T("aimCrab") : T("aimAt", Texts.Item(k)), "big whoText");
            Faces(p, match.Living.Where(x => x != i), "ok", to =>
            {
                var e = match.Use(i, k, to);
                if (k == Item.Gun) { Bang(() => After(e)); return; }
                sounds.Play("sly");
                After(e);
            });
            p.Box("end").Button("dark", () => Turn(null), T("back"));
        }

        /// <summary>Small fruits to choose from, up to four in a row.</summary>
        void Tiles(VisualElement p, IEnumerable<int> l, string mood, Action<int> pressed)
        {
            var all = l.ToList();
            var g = p.Box("dealFaces");
            foreach (int x in all)
            {
                int to = x;
                var b = g.Button("dealFace", () => pressed(to));
                if (all.Count == 5 || all.Count == 6) b.style.width = 108;      // Two rows of three.
                b.Picture(Face(x, mood), "tileFruit");
                b.Text(Name(x), "tileName b");
            }
        }

        void Faces(VisualElement p, IEnumerable<int> l, string mood, Action<int> pressed)
        {
            var all = l.ToList();
            var g = p.Box("grid faces" + (all.Count > 4 ? " many" : ""));
            foreach (int x in all)
            {
                int to = x;
                var b = g.Button("face", () => pressed(to));
                b.Picture(Face(x, mood), "faceFruit");
                b.Text(Name(x), "tileName b");
            }
        }

        /// <summary>An item that tells its owner something opens a page with pictures. The others leave one line on the trade page.</summary>
        void After(Effect e)
        {
            bool shows = e.item == Item.Spy || e.item == Item.Hook || e.item == Item.Baro || e.item == Item.Gun && !match.P(e.target).alive;
            if (shows) Shown(e); else Turn(Tell(e));
        }

        string Tell(Effect e)
        {
            return e.item == Item.Crab ? T("did.Crab", Who(e.target), Texts.Whose(Fruit(e.target))) : T(e.item == Item.Gun ? "did.GunPan" : "did." + e.item);
        }

        /// <summary>What an item brought to light, as pictures: a bag through the spyglass, the thing on the hook, the bag of a shot fruit, or the days until the storm. The clock stands still.</summary>
        void Shown(Effect e)
        {
            int i = match.Current;
            var p = OpenFor(i, () => Shown(e));
            var got = p.Box("got");
            void Whose(string art, string key)
            {
                var who = got.Box("who shownWho");
                who.Picture(art, "whoFruit");
                who.Text(T(key, Texts.Whose(Fruit(e.target))), "big whoText");
            }
            if (e.item == Item.Baro)
            {
                got.Picture("icon_baro", "haulOne").Pop();
                var row = got.Box("days");
                // One tile for each day: the fruit stands on today, and the last one has the storm.
                for (int d = S.day; d <= S.day + e.days; d++)
                {
                    bool now = d == S.day, storm = d == S.day + e.days;
                    var tile = row.Box("dayTile" + (storm ? " dayStorm" : now ? " dayNow" : "")).Pop(.2f + (d - S.day) * .15f);
                    var art = tile.Box("row");
                    if (now) art.Picture(Face(i, storm ? "scared" : "ok"), "dayFruit");
                    if (storm) art.Picture("icon_storm", "dayIcon");
                    tile.Text(T("day", d), "b middle");
                }
            }
            else if (e.item == Item.Hook)
            {
                const float Hook = 130;
                var reel = got.Box("reel");
                var line = reel.Box("line");
                line.style.left = Hook * .515f + 43; line.style.top = Hook * .06f - 1200;
                if (e.loot != Item.None) reel.PictureAt(IconOf(e.loot), 40, Hook * .72f, 160, 160, 0);
                reel.PictureAt("hook", 45, 0, Hook, Hook);
                // The catch comes up out of the bag.
                Animate(reel, .6f, t => reel.style.translate = new Translate(0, 260 * (1 - t) * (1 - t)));
                Whose(Face(e.target, e.loot == Item.None ? "sly" : "ok"), e.loot == Item.None ? "did.Hook0" : "fromBag");
            }
            else
            {
                bool spy = e.item == Item.Spy;
                var inside = got.Box(spy ? "lens" : "loot").Pop();
                if (e.bag.Count == 0) inside.Text(T("empty"), "big h1 middle"); else Things(inside, e.bag, spy ? 212 : 280);
                Whose(spy ? Face(e.target, "ok") : Remains(e.target), spy ? "bagOf" : "bagYours");
            }
            p.Box("end").Button("go", () => Turn(null), T("next"));
        }

        /// <summary>Every single thing of a bag as a picture, in a square grid. The more there are, the smaller they get.</summary>
        void Things(VisualElement p, List<Item> bag, float width, float most = 140)
        {
            float z = Mathf.Min(most, width / Mathf.Ceil(Mathf.Sqrt(bag.Count)));
            var g = p.Box("haul");
            g.style.width = width + 1;      // Without the spare unit a full row can wrap by a rounding error.
            for (int k = 0; k < bag.Count; k++)
            {
                var e = g.Picture(IconOf(bag[k]), "").Pop(.2f + Mathf.Min(k, 12) * .07f);
                e.style.width = z; e.style.height = z;
            }
        }

        /// <summary>What the chosen job brought. The player decides what the camp gets. note says how the small game went.</summary>
        void Haul(VisualElement p, string note)
        {
            var h = S.haul;
            var got = p.Box("got");
            var pics = got.Box("haul");
            void Pics(string art, int n) { for (int k = 0; k < n; k++) pics.Picture(art, n == 1 ? "haulOne" : "haulIcon").Pop(k * .07f); }
            if (note != null && h.job != Job.Wreck) got.Text(note, "say b middle");
            void Words(string head, string info) { got.Text(head, "big h1 middle"); got.Text(info, "info middle"); }
            var row = p.Box("row duo");
            if (h.job == Job.Steal || h.job == Job.Watch)
            {
                Pics("icon_steal", 1);
                if (h.job == Job.Watch) Words(T("watchRaft"), T("watchWait"));
                else Words(T("waitRaft"), T("waitPact", match.Seats));
                row.Button("dark choice", () => { match.Cancel(); Go(Step.Pick); }, T("goBack"));
                row.Button("go choice", () => Bank(false), T("doIt"));
            }
            else if (h.job == Job.Wreck)
            {
                Pics(IconOf(h.item), 1);
                Words(Texts.Item(h.item), T(h.item == Item.Gun && !match.P(match.Current).Has(Item.Bullet) ? "info.GunEmpty" : "info." + h.item));
                if (note != null) got.Text(note, "say middle");
                row.Button("go choice", () => Bank(false), T("toBag"));
            }
            else if (h.job == Job.Wood)
            {
                pics.Picture("fruit_" + Fruit(match.Current) + "_sick", "patient").Pop();
                pics.Picture("icon_snake", "haulIcon").Pop(.15f);
                Words(T("bite"), T("biteInfo"));
                row.Button("go choice", () => Bank(false), T("limp"));
            }
            else
            {
                bool fish = h.job == Job.Fish;
                Pics(fish ? "icon_fish" : "icon_water", h.n);
                Words(T(fish ? "gotFood" : "gotWater", h.n), T("gotInfo"));
                if (match.CanHide) row.Button("dark choice", () => { sounds.Play("sly"); Bank(true); }, T("hide", h.n - 1));
                row.Button("go choice", () => Bank(false), h.n == 0 ? T("next") : h.n == 1 ? T("giveIt") : T("giveAll", h.n));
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
                var b = p.Button("wide", () => { sounds.Play("boxShut"); send(k); });
                b.Picture(IconOf(k), "wideIcon");
                b.Text(Texts.Item(k), "b grow");
            }
            p.Box("end").Button("dark", back, T("back"));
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
                bool can = match.P(to).Bag().Count > 0;
                got.Text(T(can ? "offerInfo" : "offerEmpty"), "info middle");
                var row = p.Box("row duo");
                row.Button("dark choice", () => Pass(from, () => Refused(to), false), T("refuse"));
                row.Button("go choice", () => FillBox(to, from, mine =>
                {
                    match.Trade(from, to, box, mine);
                    Opened(to, box, () => Pass(from, () => Opened(from, mine, () => Turn(null)), false));
                }, Answer), T("accept"))
                    .SetEnabled(can);
            }
        }

        void Refused(int by) { S.traded = true; sounds.Play("no"); Turn(T("refused", Who(by))); }

        /// <summary>Three beats while the box shakes harder, a moment of silence, and then the lid flies off.</summary>
        void Opened(int by, Item k, Action next)
        {
            bool junk = Match.Junk(k);
            var p = OpenFor(by, () => Opened(by, k, next));
            var got = p.Box("got");
            var stage = got.Box("stage");
            var rays = stage.PictureAt("rays", -590, -590, 1400, 1400);
            var box = stage.Box("fill");
            box.PictureAt("box_base", 0, 0, 220, 220);
            var item = box.PictureAt(IconOf(k), 35, 10, 150, 150);
            var lid = box.PictureAt("box_lid", 0, 0, 220, 220);
            rays.style.opacity = 0; item.style.opacity = 0;
            var words = got.Text(T("opening"), "big h1 middle");
            var info = got.Text(" ", "info middle");
            var go = p.Button("go", next, T("next"));
            go.style.visibility = Visibility.Hidden;
            int beat = 0;
            Animate(box, 2f, t =>
            {
                float at = t * 2 / .5f;     // One beat takes half a second.
                int now = Mathf.Min(3, 1 + (int)at);
                if (now > beat) { beat = now; sounds.Play("drum" + beat); }
                float fade = at < 3 ? 1 - at % 1 : 0;
                box.style.rotate = new Rotate(Mathf.Sin(at * 26) * 4 * beat * fade);
                box.style.scale = new Scale(Vector2.one * (1 + .05f * beat + .05f * beat * fade));
            }, () =>
            {
                sounds.Play("tada");      // The same for every item, because the others hear it too.
                words.text = T("opened", Texts.Item(k)); words.Pop();
                info.text = T("openedInfo");
                go.style.visibility = Visibility.Visible;
                item.style.opacity = 1;
                if (!junk) rays.schedule.Execute(() => rays.style.rotate = new Rotate(Time.unscaledTime * 20 % 360)).Every(16);
                Animate(lid, .7f, t =>
                {
                    lid.style.translate = new Translate(170 * t, -380 * t + 260 * t * t);
                    lid.style.rotate = new Rotate(150 * t);
                    lid.style.opacity = Mathf.Clamp01((1 - t) * 3);
                    float rise = 1 - Mathf.Pow(1 - t, 3);
                    item.style.scale = new Scale(Vector2.one * (.2f + 1.05f * rise));
                    item.style.translate = new Translate(0, -46 * rise);
                    if (!junk) rays.style.opacity = .35f * t;
                });
            });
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

        /// <summary>A snake bit a fruit that was already hungry. Everybody may see this page.</summary>
        void Perished(int i)
        {
            sounds.Play("bad");
            Show();
            void Show()
            {
                var p = Open(Night, true, Show).Box("pad centre");
                p.Picture("fruit_" + Fruit(i) + "_dead", "patient bigPatient").Pop();
                p.Text(T("snakeKills", Who(i)), "big h1 middle");
                p.Text(T("snakeKillsInfo"), "info middle").style.marginBottom = StyleKeyword.Auto;
                p.Box("end").Button("go light", EndTurn, T("next"));
            }
        }

        // ---- The night

        /// <summary>What everybody did today: one bright card for each job with its result, then the special events.</summary>
        void Report()
        {
            var t = S.today; int n = match.Living.Count; bool last = match.LastDay;
            bool lack = S.water < n || S.food < n;
            var p = Open(Dusk, true, Report, null, true);
            var isle = new Island(last ? "storm" : "dusk", S.wood, n, match.Living.Select(i => (Fruit(i), Mood(i, t.steal.Contains(i) ? "sly" : last || lack ? "scared" : "ok"))).ToList());
            // A short screen shows less sky, so the cards have room.
            isle.style.marginTop = -Mathf.Clamp(800 - lastFit.y / panel.scale, 0, 72);
            p.Add(isle);
            music.Play(last ? "vote" : "night");
            page.Text(T("fits", Mathf.Min(match.Seats, n), n), "b fits").style.top = safeTop + 8;
            var b = p.Box("pad sheet");
            b.Text(last ? T("stormHere") : T("night", S.day), "big h1");
            b.Text(T("nightSub"), "nightSub");
            int told = 0;
            // One card after the other, each with its own sound.
            void Tell(VisualElement e, string sound)
            {
                float wait = .3f + told++ * .3f;
                e.Pop(wait);
                if (sound != null) e.schedule.Execute(() => sounds.Play(sound)).ExecuteLater((long)(wait * 1000));
            }
            var grid = b.Box("dids"); VisualElement pair = null;
            void Did(string art, string key, int who, string number, string words, string sound)
            {
                if (pair == null || pair.childCount == 2) pair = grid.Box("didPair");
                var c = pair.Box("did did" + key + (who == 0 ? " didNone" : ""));
                var top = c.Box("didTop");
                top.Picture(art, "didIcon");
                if (who > 0) top.Text(number, "big didNumber");
                c.Text(words, "b didWords middle");
                Tell(c, who > 0 ? sound : null);
            }
            void Trip(string art, string key, Trip x, string sound) { Did(art, key, x.who, "+" + x.got, T("r." + key + Mathf.Min(x.who, 2), x.who, x.got), sound); }
            Trip("icon_water", "Water", t.water, "giveWater");
            Trip("icon_fish", "Fish", t.fish, "splash");
            Trip("icon_wood", "Wood", t.wood, "giveWood");
            Did("icon_wreck", "Wreck", t.wreck, "x" + t.wreck, T("r.Wreck" + Mathf.Min(t.wreck, 2), t.wreck), "crack");
            void Row(string art, string words, string sound, bool bad = false)
            {
                var r = b.Box("reportRow" + (bad ? " bad" : ""));
                r.Picture(art, "reportIcon");
                r.Text(words, "b grow");
                Tell(r, sound);
            }
            foreach (var x in t.shots) Row(x.pan ? "icon_pan" : "icon_gun", T(x.pan ? "r.shotPan" : "r.shot", Who(x.by), Texts.Whom(Fruit(x.to))), null, true);
            if (t.stolen) Row("icon_steal", T("r.stolen" + Mathf.Min(t.steal.Count, 2), Names(t.steal), t.needed), "sail", true);
            if (t.watch.Count > 0) Row("icon_steal", t.caught ? T("r.watchGot", Names(t.watch), Names(t.steal), t.seizedFood, t.seizedWater) : T("r.watch", Names(t.watch)), t.caught ? "alarm" : "good", t.caught);
            else if (t.caught) Row("icon_steal", T(t.steal.Count < t.needed ? "r.few" : "r.many", Names(t.steal), t.needed), "alarm", true);
            var dead = t.bitten.Where(i => match.P(i).fate == Fate.Snake).ToList(); var hurt = t.bitten.Where(i => match.P(i).alive).ToList();
            if (dead.Count > 0) Row("icon_snake", T("r.snakeDead", Names(dead)), "hiss", true);
            if (hurt.Count > 0) Row("icon_snake", T("r.bitten", Names(hurt)), "hiss");
            if (t.crab.Count > 0) Row("icon_crab", T("r.crab", Names(t.crab)), "item_Crab");
            // A new seat on the raft gets hammered on at the end.
            if (match.Seats > Mathf.Max(0, S.wood - t.wood.got) / Balance.SeatWood) b.schedule.Execute(() => sounds.Play("build")).ExecuteLater(300 + told * 300);
            b.Box("end").Button("go", Stock, T("next"));
        }

        /// <summary>The numbers of the night over the whole screen: what was there, what came in, what goes away and what is left.</summary>
        void Stock()
        {
            var t = S.today; int n = match.Living.Count; bool last = match.LastDay;
            string lack = S.water < n ? "noWater" : S.food < n ? "noFood" : null;
            var p = Open(Dusk, true, Stock, Report).Box("pad stock");
            music.Play(last ? "vote" : "night");
            p.Text(T(last ? "stockLast" : "stock", n), "big h1");
            VisualElement Card(string art, string name, string colour, string badge, bool bad)
            {
                var c = p.Box("card " + colour);
                var head = c.Box("who");
                head.Picture(art, "cardIcon");
                head.Text(name, "big cardName grow");
                head.Text(badge, "b badge" + (bad ? " badgeBad" : ""));
                return c;
            }
            void Cells(VisualElement c, params (string number, string words)[] all)
            {
                var r = c.Box("cells");
                foreach (var (number, words) in all)
                {
                    var x = r.Box("cell" + (r.childCount == all.Length - 1 ? " cellLast" : ""));
                    x.Text(number, "big cellNumber"); x.Text(words, "cellText middle");
                }
            }
            void Pips(VisualElement c, int count, Func<int, string> look)
            {
                var r = c.Box("pips");
                for (int k = 0; k < count; k++) r.Box("pip" + (count > 20 ? " pipSmall" : "") + " " + look(k));
            }
            void Ration(string art, string name, string colour, int have, int got, string eat, string dinner)
            {
                int rest = Mathf.Max(0, have - n);
                var c = Card(art, name, colour, have < n ? T("short", n - have) : T("enough"), have < n);
                Cells(c, ((have - got).ToString(), T("c.had")), ("+" + got, T("c.got")), ("-" + n, T(last ? "c.raft" : eat)), have < n ? ((n - have).ToString(), T("c.missing")) : (rest.ToString(), T("c.left")));
                if (have < n) c.Q(className: "cellLast").AddToClassList("low");
                // Full: stays. Pale: goes away tonight. Red outline: missing.
                Pips(c, Mathf.Max(have, n), k => k >= have ? "missing" : k < have - rest ? "leaving" : "");
                c.Text(have < n ? T(last ? "raftShort" : dinner) : last ? T("raftTakes") : rest >= n ? T("tomorrowOk", n) : T("tomorrowMore", n, n - rest), "b");
            }
            Ration("icon_water", T("Water"), "cardWater", S.water, t.water.got, "c.drink", "v.Water");
            Ration("icon_fish", T("Food"), "cardFood", S.food, t.fish.got, "c.eat", "v.Food");
            int seats = Mathf.Min(match.Seats, n), more = Mathf.Max(0, n * Balance.SeatWood - S.wood);
            var raft = Card("icon_wood", T("raft"), "cardWood", T("fits", seats, n), last && seats < n);
            Cells(raft, (Mathf.Max(0, S.wood - t.wood.got).ToString(), T("c.had")), ("+" + t.wood.got, T("c.got")), (S.wood.ToString(), T("c.wood")), (more.ToString(), T("c.more")));
            Pips(raft, n, k => k < seats ? "seatPip" : "seatPip leaving");
            p.Box("end").Button("go", () => { if (!last && lack == null) sounds.Play("munch"); Dinner(); }, T(last ? "run" : lack ?? "sleep"));
        }

        // ---- After a betrayal

        void Bats(VisualElement p, string words)
        {
            var l = match.Living.Where(match.HasBat).ToList();
            if (l.Count == 0) return;
            var r = p.Box("say bats");
            r.Picture("icon_bat", "reportIcon");
            r.Text(T(words, Names(l)), "b grow");
        }

        void ShowVerdict(Verdict v)
        {
            int i = v.who;
            Show();
            void Show()
            {
                int f = Fruit(i); string who = Who(i), art, head, info = ""; int colour;
                switch (v.result)
                {
                    case Result.Juice: colour = Sea; art = "juice_" + f; head = T("x.Juice", who); info = T("x.JuiceInfo"); break;
                    case Result.Salad: colour = Lime; art = "salad_" + f; head = T("x.Salad", who); info = T("x.SaladInfo"); break;
                    default: colour = Sun; art = "fruit_" + f + "_sly"; head = T("x.Saved" + v.need, who); info = T("p.saved"); break;
                }
                var p = Open(colour, false, Show).Box("pad centre");
                p.Picture(art, "plate").Pop();
                p.Text(head, "big h1 middle");
                p.Text(info, "info middle");
                if (v.bag.Count > 0)
                {
                    var loot = p.Box("loot lootLow");
                    loot.Text(T("inBag"), "b middle");
                    Things(loot, v.bag, 336, v.bag.Count > 12 ? 42 : 56);
                }
                p.Box("end").Button("go", Dinner, T("next"));
            }
        }
    }
}
