using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace StrandBerry
{
    /// <summary>The end of a game: the winner with confetti, then the newspaper that tells every secret.</summary>
    public sealed partial class Game
    {
        void End()
        {
            Saved = "";
            paperOpen = false;
            step = Step.Trade;      // No small game is open any more, so the menu may build the page again.
            Finale();
        }

        /// <summary>Everybody who got home is a winner and stands on the raft. The one who brought the most wears the crown.</summary>
        void WinnerPage()
        {
            int best = Awards.Winner(S), count = S.players.Count;
            var home = Enumerable.Range(0, count).Where(i => match.P(i).gone).ToList();
            var swam = home.Where(i => match.P(i).fate == Fate.Floated).ToList();
            var crew = home.Except(swam).ToList();
            // The crown goes to the front row, where it is not covered.
            if (crew.Count > 1 && crew.Remove(best)) crew.Insert(1, best);
            if (home.Count == 0) { IslandWins(); return; }
            var p = Open(Sea, true, WinnerPage).Box("pad centre");
            music.Play("win");
            var back = p.Box("fill party");
            back.style.top = -safeTop - Bar;      // Up to the edge of the screen, behind the menu button.
            var rays = back.PictureAt("rays", -400, 0, 1200, 1200);
            rays.style.top = new Length(45, LengthUnit.Percent);
            rays.style.opacity = .22f;
            rays.schedule.Execute(() => { rays.style.translate = new Translate(0, -600); rays.style.rotate = new Rotate(Time.unscaledTime * 14 % 360); }).Every(16);
            p.Text(T("e." + S.outcome, home.Count, count), "big h2 middle outcome");
            p.Text(home.Count == 1 ? T("madeIt1", Name(home[0])) : T("madeIt2", home.Count), "big winnerWord").Pop(.2f);
            if (crew.Count > 0) p.Add(new Island(crew.Select(i => (Fruit(i), Mood(i))).ToList(), crew.IndexOf(best)).Pop(.4f));
            if (swam.Count > 0)
            {
                var row = p.Box("haul");
                foreach (int i in swam)
                {
                    var one = row.Box("swimmer");
                    var fruit = one.Picture(Face(i, "ok"), "swimmerFruit");
                    if (i == best) fruit.ElementAt(0).Picture("crown", "crown");
                    one.Picture("icon_jacket", "swimmerJacket");
                }
                p.Text(T("swam", Names(swam)), "middle");
            }
            if (home.Count > 1) p.Text(Names(home), "big h2 middle winnerNames");
            p.Text(T("winWhy", Name(best), Awards.Brought(match.P(best))), "middle");
            Confetti(p);
            p.Box("end").Button("go", Credits, T("next"));
        }

        /// <summary>The face of a fruit that got home. Raft thieves are proud of it.</summary>
        string Mood(int i) { return match.P(i).fate == Fate.Stole ? "sly" : "ok"; }

        /// <summary>This fruit died on the island. One that was left on the beach is out of the game too, but it still lives in the last pictures.</summary>
        bool Dead(int i) { return !match.P(i).alive && match.P(i).fate != Fate.Left; }

        /// <summary>What is left of a fruit: the fruit itself, alive or dead, or the dish it became.</summary>
        string Remains(int i)
        {
            var me = match.P(i); int f = Fruit(i);
            return me.fate == Fate.Juice ? "juice_" + f : me.fate == Fate.Salad ? "salad_" + f : me.fate == Fate.Jam ? "jam_" + f : Face(i, Dead(i) ? "dead" : me.gone ? "ok" : "scared");
        }

        static void Confetti(VisualElement on)
        {
            var back = on.Box("fill party");
            var bits = new List<(VisualElement e, float x, float speed, float phase)>();
            for (int k = 0; k < 46; k++)
            {
                var e = back.Box("confetti");
                e.style.backgroundColor = Hex(k % 5 == 0 ? White : Hues[k % Hues.Length]);
                bits.Add((e, Random.Range(0f, 390f), Random.Range(130f, 270f), Random.Range(0f, 1000f)));
            }
            back.schedule.Execute(() =>
            {
                float h = back.resolvedStyle.height, t = Time.unscaledTime;
                if (float.IsNaN(h)) return;
                foreach (var (e, x, speed, phase) in bits)
                {
                    e.style.translate = new Translate(x + 18 * Mathf.Sin(t * 2 + phase), Mathf.Repeat(t * speed + phase, h + 40) - 30);
                    e.style.rotate = new Rotate((t * speed + phase * 9) % 360);
                    e.style.scale = new Scale(new Vector2(1, Mathf.Cos(t * 5 + phase)));
                }
            }).Every(16);
        }

        /// <summary>The paper falls only once for each game. After a change in the menu it lies open.</summary>
        bool paperOpen;

        /// <summary>The credits: a folded newspaper falls on the table, opens and rolls by without end.</summary>
        void Credits()
        {
            bool bots = match.Practice;
            music.Play("news");
            var p = Open(0x54402f, true, Credits, Home).Box("pad");
            var window = p.Box("window");
            window.pickingMode = PickingMode.Position;
            var roll = window.Box("roll");
            var first = Newspaper(roll); Newspaper(roll);        // Two copies, so the end runs into the start.
            float y = 0, last = Time.unscaledTime, rest = 4; bool held = false;
            window.RegisterCallback<PointerDownEvent>(e => { held = true; window.CapturePointer(e.pointerId); });
            window.RegisterCallback<PointerMoveEvent>(e => { if (held) y -= e.deltaPosition.y; });
            window.RegisterCallback<PointerUpEvent>(e => { held = false; rest = 1; window.ReleasePointer(e.pointerId); });
            window.RegisterCallback<PointerCancelEvent>(e => held = false);
            window.schedule.Execute(() =>
            {
                float one = first.layout.height + 24, now = Time.unscaledTime, step = now - last; last = now;
                if (float.IsNaN(one) || one < 100 || !paperOpen) return;
                if (!held && rest > 0) rest -= step; else if (!held) y += step * 38;
                y = Mathf.Repeat(y, one);
                roll.style.translate = new Translate(0, -y);
            }).Every(16);
            var end = p.Box("end");
            end.Button("go", () => NewGame(bots), T("again"));
            end.Button("", Home, T("change"));
            if (paperOpen) return;
            window.style.visibility = end.style.visibility = Visibility.Hidden;
            bool started = false;
            window.RegisterCallback<GeometryChangedEvent>(e =>
            {
                if (started || window.layout.height < 100) return;
                started = true;
                Unfold(p, window.layout, () => { paperOpen = true; window.style.visibility = end.style.visibility = Visibility.Visible; });
            });
        }

        /// <summary>The upper half falls and spins. After the landing the lower half folds down.</summary>
        void Unfold(VisualElement on, Rect place, System.Action done)
        {
            float w = place.width, half = Mathf.Round(place.height / 2);
            var stage = on.Box("at");
            stage.style.left = place.x; stage.style.top = place.y; stage.style.width = w; stage.style.height = place.height;
            stage.style.transformOrigin = new TransformOrigin(w / 2, half / 2);
            var back = stage.Box("at paperBack"); back.style.left = 3; back.style.top = 5; back.style.width = w; back.style.height = half;
            VisualElement Half(float top, float shift)
            {
                var cut = stage.Box("at paperHalf"); cut.style.top = top; cut.style.width = w; cut.style.height = half;
                var inside = cut.Box("at"); inside.style.top = shift; inside.style.width = w;
                Newspaper(inside);
                return cut;
            }
            var low = Half(half, -half); Half(0, 0);
            low.style.transformOrigin = new TransformOrigin(0, 0);
            var shade = low.Box("fill"); shade.style.backgroundColor = Color.black;
            const float Fall = 1f, Lie = 1.45f, Length_ = 2.05f, Small = .82f;
            bool landed = false, opening = false;
            sounds.Play("paperFall");
            Animate(stage, Length_, t =>
            {
                float now = t * Length_, fall = Mathf.Clamp01(now / Fall), open = Mathf.Clamp01((now - Lie) / (Length_ - Lie));
                fall *= fall; open = open * open * (3 - 2 * open);
                if (fall >= 1 && !landed) { landed = true; sounds.Play("paperLand"); }
                if (open > 0 && !opening) { opening = true; sounds.Play("unfold"); }
                float bounce = landed ? .05f * Mathf.Exp(-(now - Fall) * 9) * Mathf.Cos((now - Fall) * 26) : 0;
                float size = Mathf.Lerp(Mathf.Lerp(1.5f, Small, fall) + bounce, 1, open);
                stage.style.translate = new Translate(Mathf.Lerp(-70, 0, fall), Mathf.Lerp(Mathf.Lerp(-place.height * 1.3f, half / 2, fall), 0, open));
                stage.style.rotate = new Rotate(Mathf.Lerp(Mathf.Lerp(-560, -7, fall), 0, open));
                stage.style.scale = new Scale(new Vector2(size, size));
                low.style.scale = new Scale(new Vector2(1, open));
                shade.style.opacity = .55f * (1 - open);
                back.style.opacity = 1 - open;
            }, () => { done(); stage.RemoveFromHierarchy(); });
        }

        /// <summary>One whole newspaper: the front page about the game, then one story with every secret for each player. The hero comes last.</summary>
        VisualElement Newspaper(VisualElement on)
        {
            int best = Awards.Winner(S), count = S.players.Count;
            var awards = Awards.For(S);
            var all = Enumerable.Range(0, count).ToList();
            var home = all.Where(i => match.P(i).gone).ToList(); var lost = all.Except(home).ToList();
            var n = on.Box("paper");
            Ui.Newsprint = true;
            try
            {
                var ears = n.Box("ears");
                ears.Text(T("n.no"), "tiny"); ears.Text(T("day", S.day), "tiny"); ears.Text(T("n.price"), "tiny");
                n.Text(T("n.name"), "ink masthead middle");
                n.Box("rules2");
                n.Text(T("n." + S.outcome, home.Count, count), "ink headline middle");
                n.Text(T("n.sub", S.day, count), "middle subline");

                var photo = n.Box("photo lead");
                bool stormy = S.outcome == Outcome.Storm || S.outcome == Outcome.Nobody;
                var crew = home.Where(i => match.P(i).fate != Fate.Floated).ToList();
                var isle = new Island(stormy ? "storm" : S.outcome == Outcome.Stolen ? "dusk" : "day", Mathf.Max(S.wood, crew.Count * Balance.SeatWood), crew.Select(i => (Fruit(i), Mood(i))).ToList(), all.Except(crew).Select(Remains).ToList());
                isle.AddToClassList("leadIsle");
                photo.Add(isle);
                n.Text(T("n.photo"), "tiny caption");

                var two = n.Box("columns");
                var a = two.Box("column"); two.Box("between"); var b = two.Box("column");
                a.Text(home.Count > 0 ? T("n.home", S.day, Names(home)) : T("n.none", S.day));
                var dead = lost.Where(Dead).ToList(); var missing = lost.Except(dead).ToList();
                if (home.Count > 0 && missing.Count > 0) a.Text(T("n.lost", Names(missing)));
                if (dead.Count > 0) a.Text(T("n.dead", Names(dead)));
                var box = b.Box("boxed");
                box.Text(T("n.count"), "ink storyHead");
                foreach (var line in new[] { T("a2.Fish", S.players.Sum(x => x.gaveFood)), T("a2.Water", S.players.Sum(x => x.gaveWater)), T("a2.Wood", S.players.Sum(x => x.gaveWood)), T("a2.Snake", S.players.Sum(x => x.bites)), T("a2.Trader", S.players.Sum(x => x.trades)), T("n.secrets", S.secrets.Count) }) box.Text(line);

                n.Text(T("truth"), "ink banner middle");
                two = n.Box("columns");
                a = two.Box("column"); var line2 = two.Box("between"); b = two.Box("column");
                // One story alone takes the whole width.
                if (all.Count(i => i != best) == 1) line2.style.display = b.style.display = DisplayStyle.None;
                // Each story goes into the column that is shorter so far.
                int left = 0, right = 0;
                foreach (int i in all.Where(i => i != best))
                {
                    string words = Story(i); int size = 260 + words.Length;
                    var c = left <= right ? a : b;
                    if (left <= right) left += size; else right += size;
                    var s = c.Box("story");
                    s.Text(T("a." + awards[i].award), "ink storyHead");
                    Photo(s, i, "storyPhoto");
                    s.Text(Name(i), "ink");
                    s.Text(words);
                }
                if (best >= 0)
                {
                    var s = n.Box("hero");
                    s.Text(T("n.best"), "ink headline middle");
                    var row = s.Box("columns");
                    Photo(row, best, "heroPhoto").Picture("crown", "crown");
                    var c = row.Box("column heroWords");
                    c.Text(Name(best), "ink storyHead");
                    c.Text(T("a." + awards[best].award) + ". " + Story(best));
                }
                var ads = n.Box("columns");
                for (int k = 1; k <= 2; k++) { var ad = ads.Box("boxed column"); ad.Text(T("n.ad" + k), "ink middle"); ad.Text(T("n.ad" + k + "b"), "middle"); if (k == 1) ads.Box("between noLine"); }
            }
            finally { Ui.Newsprint = false; }
            return n;

            VisualElement Photo(VisualElement to, int i, string classes)
            {
                string art = Remains(i);
                return to.Box("photo " + classes).Picture(art, art.StartsWith("fruit_") ? "photoFruit" : "photoDish").ElementAt(0);
            }

            string Story(int i)
            {
                var me = match.P(i); var (award, number) = awards[i];
                var deeds = S.secrets.Where(x => x.who == i).GroupBy(Deed).Select(g => g.Count() > 1 ? T("times", g.Key, g.Count()) : g.Key).ToList();
                var junk = me.items.Where(Match.Junk).Select(Texts.Lower).ToList();
                string what = award == Award.Company && Dead(i) ? "" : T("a2." + award, number).TrimEnd('.') + ". ";      // A dead fruit was not there the whole time.
                return T("f." + me.fate) + " " + what + (deeds.Count > 0 ? T("secretly", string.Join(", ", deeds)) : T("straight"))
                    + " " + T("stats", me.gaveFood, me.gaveWater, me.gaveWood) + "." + (junk.Count > 0 ? " " + T("kept", string.Join(", ", junk)) : "");
            }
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
