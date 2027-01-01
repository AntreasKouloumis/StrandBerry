using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace StrandBerry
{
    /// <summary>The last picture of a game, on the island: the raft sails off with its crew, drifts away empty, or breaks apart in the storm.</summary>
    public sealed partial class Game
    {
        const float Zoom = 1.25f, Shift = -30, SkyTop = 104;
        static readonly Vector2 RaftAt = new Vector2(262, 164);

        void Finale()
        {
            int count = S.players.Count;
            var all = Enumerable.Range(0, count).ToList();
            var home = all.Where(i => match.P(i).gone).ToList();
            var swam = home.Where(i => match.P(i).fate == Fate.Floated).ToList();
            bool stolen = S.outcome == Outcome.Stolen;
            var thieves = home.Where(i => match.P(i).fate == Fate.Stole && !(stolen && S.today.steal.Contains(i))).ToList();      // They left on an earlier night.
            var crew = home.Except(swam).Except(thieves).ToList();
            // Whoever pushed and did not get home fell into the sea.
            var fell = all.Except(home).Where(i => S.secrets.Any(x => x.who == i && x.deed == StrandBerry.Deed.Pushed)).ToList();
            var beach = all.Except(home).Except(fell).ToList();
            bool stormy = S.outcome == Outcome.Storm || S.outcome == Outcome.Nobody, empty = crew.Count == 0;
            int logs = Mathf.Max(S.wood, crew.Count * Balance.SeatWood);
            // An unfinished raft always breaks. A finished one without a crew breaks or drifts off, the same way each time the page is built.
            bool raft = logs > 0, breaks = raft && empty && (S.wood < Balance.SeatWood || (S.wood + S.day) % 2 == 0);
            string mode = stormy ? "storm" : stolen ? "dusk" : "day";
            int sky = stormy ? 0x4b6c82 : stolen ? 0xffab7d : 0x8fdcf5, sand = stormy ? 0xb99c6c : stolen ? 0xf3b86c : 0xf7c36c;

            var on = Open(sand, false, Finale, null, true);
            music.Play(home.Count > 0 ? "win" : "lose");
            var view = on.Box("fill party");
            var isle = new Island(mode, logs, crew.Select(i => (Fruit(i), Mood(i))).ToList(), beach.Select(Remains).ToList());
            Place(view, isle, sky, 0);
            var ship = isle.Ship;
            if (ship != null) ship.style.transformOrigin = new TransformOrigin(RaftAt.x, RaftAt.y);
            if (stormy) RainDrops(view, 40);

            // Swimmers with a life jacket, and those who fell in.
            var float_ = new List<(VisualElement e, float phase)>();
            foreach (int i in swam)
            {
                var one = isle.Box("swimmer at");
                one.Picture(Face(i, "ok"), "swimmerFruit"); one.Picture("icon_jacket", "swimmerJacket");
                one.style.left = 120 + 46 * float_.Count; one.style.top = 118; one.style.scale = new Scale(new Vector2(.55f, .55f));
                float_.Add((one, float_.Count));
            }
            const float Big = 58;
            var jump = fell.Select(i => isle.PictureAt(Face(i, "sly"), 0, 0, Big, Big * 1.117f, 0)).ToList();
            var heads = fell.Select((i, k) =>
            {
                // Only the upper part of the fruit is above the water.
                var cut = isle.Box("at head"); cut.style.width = Big; cut.style.height = Big * .84f;
                cut.PictureAt(Face(i, "scared"), 0, 4, Big, Big * 1.117f, 2);
                cut.style.left = Landing(k).x - Big / 2; cut.style.top = Landing(k).y - Big * .84f; cut.style.display = DisplayStyle.None;
                return cut;
            }).ToList();
            var flash = view.Box("fill"); flash.style.backgroundColor = Color.white; flash.style.opacity = 0;

            var p = on.Box("pad centre finale" + (stormy ? " finaleStorm" : ""));
            p.style.paddingTop = safeTop + Bar;
            string head = home.Count > 0 ? T("e." + S.outcome, home.Count, count) : T(!raft ? "end.NoRaft" : breaks ? "end.Broke" : "end.Empty");
            var title = p.Text(head, "big h1 middle");
            title.style.visibility = Visibility.Hidden;      // The words come after the picture has told the story.
            var foot = p.Box("end");
            void Line(string words) { foot.Text(words, "b middle finaleText"); }
            if (fell.Count > 0) Line(T("p.fell", Names(fell)));
            var away = home.Except(thieves).ToList();
            if (stolen) Line(T("end.Stolen", Names(away)));
            else if (away.Count > 0 && home.Count < count) Line(T("p.sails", Names(away)));
            if (thieves.Count > 0) Line(T("end.Thieves", Names(thieves)));
            var left = beach.Where(i => match.P(i).fate == Fate.Left).ToList();
            if (left.Count > 0) Line(T("p.left", Names(left)));
            foot.Button("go", () => { sounds.Play(home.Count > 0 ? "win" : "bad"); WinnerPage(); }, T("next"));
            foot.style.visibility = Visibility.Hidden;

            float start = fell.Count > 0 ? 1.7f : .7f, length = start + (raft ? 3.4f : 1.2f), nextShove = 0;
            bool splashed = false, sailing = false, broken = false, thunder = false;
            // The first two land on both sides of the raft, the others in two rows on the left.
            Vector2 Landing(int k) { return RaftAt + (k == 1 ? new Vector2(46, 62) : k % 2 == 0 ? new Vector2(-96 - 40 * (k / 2), 46) : new Vector2(-76 - 40 * (k / 2 - 1), 10)); }
            Animate(view, length, t =>
            {
                float now = t * length, seconds = Time.unscaledTime;
                foreach (var (e, phase) in float_) e.style.translate = new Translate(now * 22, 5 * Mathf.Sin(seconds * 3 + phase));
                // First the shoving, then two long jumps into the water.
                for (int k = 0; k < jump.Count; k++)
                {
                    float shove = Mathf.Clamp01(now / .8f), fly = Mathf.Clamp01((now - .8f) / .7f), side = k % 2 == 0 ? -1 : 1;
                    var deck = RaftAt + new Vector2(side * 24, 0);
                    var at = Vector2.Lerp(deck, Landing(k), fly) + new Vector2(shove < 1 ? -side * 12 * Mathf.Abs(Mathf.Sin(now * 13)) : 0, -70 * Mathf.Sin(fly * Mathf.PI));
                    jump[k].style.left = at.x - Big / 2; jump[k].style.top = at.y - Big;
                    jump[k].style.rotate = new Rotate(side * 200 * fly);
                    jump[k].style.display = fly < 1 ? DisplayStyle.Flex : DisplayStyle.None;
                    heads[k].style.display = fly < 1 ? DisplayStyle.None : DisplayStyle.Flex;
                }
                if (jump.Count > 0 && now < .8f && now >= nextShove) { nextShove = now + .24f; sounds.Play("punch"); }
                if (jump.Count > 0 && now > 1.5f && !splashed)
                {
                    splashed = true; sounds.Play("splash");
                    for (int k = 0; k < jump.Count; k++) Splash(isle, Landing(k));
                }
                if (!raft)
                {
                    if (stormy && !thunder && now > .5f) { thunder = true; sounds.Play("thunder"); }
                    flash.style.opacity = thunder ? .8f * Mathf.Clamp01(1 - (now - .5f) * 3) : 0;
                    return;
                }
                float way = Mathf.Clamp01((now - start) / 2.8f), rock = stormy ? 5 : 1.5f;
                if (way > 0 && !sailing) { sailing = true; sounds.Play(empty ? "wind" : "sail"); }
                ship.style.rotate = new Rotate(rock * Mathf.Sin(seconds * 3.4f));
                if (breaks)
                {
                    // It gets a little way, then lightning strikes.
                    float go = Mathf.Min(way, .4f) / .4f;
                    ship.style.translate = new Translate(20 * go, -8 * go);
                    if (way < .4f) return;
                    if (!broken) { broken = true; sounds.Play("thunder"); sounds.Play("smash"); BreakUp(isle); }
                    flash.style.opacity = .9f * Mathf.Clamp01(1 - (way - .4f) * 7);
                    return;
                }
                float ease = way * way * (3 - 2 * way), size = Mathf.Lerp(1, .2f, ease);
                ship.style.translate = new Translate(70 * ease, -40 * ease);
                ship.style.scale = new Scale(new Vector2(size, size));
                ship.style.opacity = Mathf.Clamp01((1 - way) * 8);
            }, () =>
            {
                title.style.visibility = foot.style.visibility = Visibility.Visible;
                title.Pop();
                foreach (var e in foot.Children()) e.Pop();
                // The swimmers keep bobbing while the page is open.
                foreach (var e in heads) e.Sway(e.parent.IndexOf(e), 6, 5, new TransformOrigin(Length.Percent(50), Length.Percent(100)));
            });
        }

        /// <summary>Puts a large picture of the island on a page, with more sky above it. down moves it to make room for a long title.</summary>
        void Place(VisualElement view, Island isle, int sky, float down)
        {
            // Tall screens get a little more sky.
            float top = safeTop + SkyTop + down + Mathf.Max(0, lastFit.y / panel.scale - 711) * .45f;
            var air = view.Box("at");
            air.style.left = 0; air.style.top = 0; air.style.width = 400; air.style.height = top + 2; air.style.backgroundColor = Hex(sky);
            isle.style.position = Position.Absolute; isle.style.left = Shift; isle.style.top = top;
            isle.style.transformOrigin = new TransformOrigin(0, 0); isle.style.scale = new Scale(new Vector2(Zoom, Zoom));
            view.Add(isle);
        }

        /// <summary>Nobody got home, so the island is the winner: the next morning its palm tree wears the crown.</summary>
        void IslandWins()
        {
            var on = Open(0xf3b86c, false, IslandWins, null, true);
            music.Play("lose");
            var isle = new Island("wins", 0, new List<(int fruit, string mood)>(), Enumerable.Range(0, S.players.Count).Select(Remains).ToList());
            Place(on.Box("fill party"), isle, 0xffab7d, 64);
            isle.style.overflow = Overflow.Visible;      // The rays reach into the sky above the picture.
            // The top of the palm tree in island_wins.svg.
            var rays = isle.PictureAt("rays", 190 - 400, 56 - 400, 800, 800);
            isle.Insert(1, rays);       // Behind the fruits.
            rays.style.opacity = .22f;
            rays.schedule.Execute(() => rays.style.rotate = new Rotate(Time.unscaledTime * 14 % 360)).Every(16);
            isle.PictureAt("crown", 190 - 40, 8, 80, 80).Pop(.5f);
            var p = on.Box("pad centre finale");
            p.style.paddingTop = safeTop + Bar;
            p.Text(T("e." + S.outcome, 0, S.players.Count), "big h2 middle outcome");
            p.Text(T("islandWins"), "big winnerWord").Pop(.2f);
            p.Box("end").Button("go", Credits, T("next"));
        }

        /// <summary>Every log and the mast fly their own way and sink.</summary>
        static void BreakUp(Island isle)
        {
            Splash(isle, RaftAt);
            foreach (var piece in isle.Pieces)
            {
                float side = Random.Range(-120f, 120f), up = Random.Range(70f, 190f), turn = Random.Range(-160f, 160f);
                Animate(piece, 1.6f, t =>
                {
                    piece.style.translate = new Translate(side * t, -up * 4 * t * (1 - t) + 34 * t);
                    piece.style.rotate = new Rotate(turn * t);
                    piece.style.opacity = Mathf.Clamp01((1 - t) * 3);
                });
            }
        }

        static void Splash(VisualElement on, Vector2 at)
        {
            for (int k = 0; k < 14; k++)
            {
                float side = Random.Range(-60f, 60f), up = Random.Range(30f, 90f), size = Random.Range(5f, 12f);
                var e = on.Box("at splash");
                e.style.left = at.x - size / 2; e.style.top = at.y - size / 2; e.style.width = size; e.style.height = size;
                Animate(e, .7f, t => { e.style.translate = new Translate(side * t, -up * 4 * t * (1 - t)); e.style.opacity = 1 - t * t; }, e.RemoveFromHierarchy);
            }
        }
    }
}
