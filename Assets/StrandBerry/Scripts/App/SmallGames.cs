using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace StrandBerry
{
    /// <summary>The small games of a turn. Each takes a few seconds and sets the haul. The numbers are in Balance.cs.</summary>
    public sealed partial class Game
    {
        /// <summary>Title and one line of help. Returns the free space below, which takes touches.</summary>
        VisualElement SmallGame(int colour, bool dark, Action again, string title, string info, string track)
        {
            var p = Open(colour, dark, again).Box("pad");
            music.Play(track);
            Clock(p);
            ticking = true;
            p.Text(title, "big h1 middle");
            p.Text(info, "info middle");
            var space = p.Box("space");
            space.pickingMode = PickingMode.Position;
            return space;
        }

        void Won(string note, string sound)
        {
            sounds.Play(sound);
            Go(Step.Result, note);
        }

        // ---- Fishing: tap one of three shadows. A big fish is rare and fast, and only its middle counts. A tap right in front of a fish catches it too, because it swims into the hook. After a miss or a touch at the edge, a tiny fish takes the hook, so nobody comes back with nothing.

        void FishGame()
        {
            var sea = SmallGame(Sea, true, FishGame, T("fishTap"), T("fishHelp", match.Fishes[0], match.Fishes[1], match.Fishes[2]), "fish");
            // front is how far before the mouth a tap still catches the fish, and tail how much of the half behind the middle holds.
            float[] front = { 30, 30, 38 }, tail = { 1f, .8f, .25f };
            // core is the part of a fish, up and down from its middle, that the hook holds. rest is the longest time without this fish. lane is the height at which it mostly swims.
            float[] size = { 92, 127, 176 }, seconds = { 2.9f, 1.75f, .9f }, core = { 1f, .8f, .49f }, rest = { .85f, 1.05f, 1.75f }, lane = { .06f, .72f, .36f };
            var level = new float[3]; var dash = new float[3];
            var fish = new VisualElement[3];
            var start = new float[3]; var way = new int[3]; int caught = -1; bool near = false;
            void Swim(int k, float wait) { start[k] = Time.unscaledTime + wait; way[k] = UnityEngine.Random.value < .5f ? -1 : 1; level[k] = Mathf.Lerp(lane[k], UnityEngine.Random.value, .5f); dash[k] = UnityEngine.Random.Range(-.045f, .045f); }
            for (int k = 0; k < 3; k++)
            {
                fish[k] = sea.PictureAt("icon_fish", -400, 0, size[k], size[k]);
                fish[k].AddToClassList("shadowFish");
                Swim(k, k * .7f);
            }
            sea.schedule.Execute(() =>
            {
                float w = sea.resolvedStyle.width, h = sea.resolvedStyle.height;
                if (float.IsNaN(w) || w < 1) return;
                for (int k = 0; k < 3; k++)
                {
                    if (k == caught) continue;
                    float t = (Time.unscaledTime - start[k]) / seconds[k];
                    if (t > 1) { Swim(k, UnityEngine.Random.Range(.2f, rest[k])); t = 0; }
                    t = Mathf.Max(0, t);
                    float x = Mathf.Lerp(-size[k], w, t + dash[k] * Mathf.Sin(t * Mathf.PI * 2));      // Now slower, now faster.
                    fish[k].style.left = way[k] > 0 ? x : w - size[k] - x;
                    fish[k].style.top = level[k] * (h - size[k]) + 12 * Mathf.Sin(t * 9);
                    // The picture looks to the left.
                    fish[k].style.scale = new Scale(new Vector2(-way[k], 1));
                }
            }).Every(16);
            bool done = false; int slipped = -1;
            sea.RegisterCallback<PointerDownEvent>(e =>
            {
                if (done) return;
                done = true;
                ticking = false;
                Vector2 at = e.localPosition;
                for (int k = 0; k < 3; k++)
                {
                    float x = fish[k].resolvedStyle.left, y = fish[k].resolvedStyle.top;
                    float ahead = (at.x - x - size[k] / 2) * way[k], half = size[k] / 2, down = Mathf.Abs(at.y - y - size[k] / 2) / (size[k] * .38f);
                    if (ahead < -half || ahead > half + front[k] || down > 1 || fish[k].style.left.value.value < -size[k]) continue;
                    bool edge = ahead < -tail[k] * half || down > core[k];
                    if (caught >= 0 && (edge || !near)) continue;      // A firm hold beats a touch.
                    caught = k; near = edge;
                }
                if (near) { slipped = caught; caught = -1; }
                Reel(at);
            });

            // A hook drops from above, and pulls the fish by its mouth out of the top of the screen. After a miss a new tiny fish bites.
            void Reel(Vector2 at)
            {
                const float Hook = 90, Tiny = 60;
                int k = caught;
                // The tiny fish appears when the hook is in the water.
                var prey = k < 0 ? sea.PictureAt("icon_fish", -400, 0, Tiny, Tiny) : fish[k];
                int facing = k < 0 ? 1 : way[k];
                float half = (k < 0 ? Tiny : size[k]) / 2, high = sea.worldBound.y - sea.panel.visualTree.worldBound.y;
                Vector2 middle = k < 0 ? at : new Vector2(fish[k].resolvedStyle.left + half, fish[k].resolvedStyle.top + half);
                var line = sea.Box("line");
                var hook = sea.PictureAt("hook", 0, 0, Hook, Hook);
                bool bitten = false;
                sounds.Play("cast");
                Animate(hook, 1.15f, t =>
                {
                    float drop = Mathf.Clamp01(t / .24f), turn = Mathf.Clamp01((t - .24f) / .2f), pull = Mathf.Clamp01((t - .34f) / .66f);
                    pull *= pull;
                    if (drop >= 1 && !bitten)
                    {
                        bitten = true;
                        if (k < 0) sounds.Play(near ? "slip" : "plop");
                        sounds.Play("reel");
                        prey.RemoveFromClassList("shadowFish");
                    }
                    float rise = pull * (middle.y + half + high + 160), a = turn * Mathf.PI / 2;
                    Vector2 mouth = middle + new Vector2(facing * Mathf.Cos(a), -Mathf.Sin(a)) * half * .84f;
                    mouth.y -= rise;
                    if (k >= 0 || bitten)
                    {
                        prey.style.left = middle.x - half; prey.style.top = middle.y - half - rise;
                        if (k < 0) { float grow = Mathf.Clamp01((t - .24f) / .1f); prey.style.scale = new Scale(new Vector2(-facing * grow, grow)); }
                        prey.style.rotate = new Rotate(-facing * 90 * turn + 9 * turn * Mathf.Sin(t * 45));
                    }
                    // The bend of the hook sits at the mouth.
                    float top = Mathf.Lerp(-high - Hook, mouth.y - Hook * .86f, 1 - (1 - drop) * (1 - drop));
                    hook.style.left = mouth.x - Hook * .62f; hook.style.top = top;
                    line.style.left = mouth.x - Hook * .12f - 1.5f; line.style.top = top - 1200 + Hook * .06f;
                }, () =>
                {
                    match.Catch(near ? slipped : k, near);
                    Won(T(near ? "fishNear" : k < 0 ? "fishMiss" : "fish" + k), k < 0 ? "good" : k == 2 ? "tada" : "splash");
                });
            }
        }

        // ---- Water: hold to fill the bucket. The mark at which the finger lets go is the water. The top mark is the thinnest.

        void WaterGame()
        {
            const int top = Balance.Marks;
            const float Brim = 1.05f;      // The water stands a little above the edge before it runs over.
            int rain = S.rain;
            var space = SmallGame(new[] { 0xffe3a6, 0xcdeef8, 0x9fd6ea, 0x6fb4d2 }[rain], false, WaterGame, T("rain" + rain), T("waterHelp", match.Water(top), match.Water(1)), "water");
            RainDrops(space, rain * 14);
            // The water is between the inside of the bucket and the wood in front of it.
            var pail = space.Box("bucket");
            pail.Picture("bucket_back", "fill stretched");
            var stream = pail.Box("stream");
            var bucket = pail.Box("bucketIn");
            var water = bucket.Box("bucketWater");
            var marks = new List<VisualElement>();
            for (int k = 1; k <= top; k++)
            {
                var m = bucket.Box("mark" + (k == top ? " markTop" : ""));
                m.style.bottom = Length.Percent(Balance.Mark(k - 1) * 100);
                m.style.height = Length.Percent((Balance.Mark(k) - Balance.Mark(k - 1)) * 100);
                m.Text(match.Water(k).ToString(), "big markNumber");
                marks.Add(m);
            }
            pail.Picture("bucket_front", "fill stretched");
            // The rain is a little faster or slower every time.
            float level = 0, held = 0, poured = 0, speed = UnityEngine.Random.Range(.8f, 1.2f);
            bool holding = false, done = false;
            int At() { for (int k = 1; k <= top; k++) if (Mathf.Min(level, 1) <= Balance.Mark(k)) return level > Brim ? 0 : k; return 0; }
            void Stop()
            {
                if (done || !holding) return;
                holding = false; stream.style.display = DisplayStyle.None;
                if (level < .06f) return;       // A short touch by accident.
                done = true;
                int got = At();
                if (got == 0) { Spill(); return; }
                match.Fill(got);
                Won(T(got == top ? "waterFull" : "waterSafe"), got == top ? "tada" : "good");
            }
            // The water runs over the edge and down the front of the bucket, so everybody sees the spill before the words.
            void Spill()
            {
                ticking = false;
                sounds.Play("spill");
                var puddle = pail.Box("puddle");
                float[] from = { 15, 27, 41, 58, 72 }, wide = { 9, 12, 14, 11, 9 }, late = { .22f, .08f, 0, .14f, .28f }, down = { 58, 74, 81, 66, 47 };
                var runs = new List<VisualElement>();
                for (int k = 0; k < from.Length; k++)
                {
                    var run = pail.Box("flood");
                    run.style.left = Length.Percent(from[k]); run.style.width = Length.Percent(wide[k]);
                    runs.Add(run);
                }
                var brim = pail.Box("floodTop");
                Animate(pail, 1.3f, t =>
                {
                    brim.style.scale = new Scale(new Vector2(1, Mathf.Clamp01(t * 7)));
                    for (int k = 0; k < runs.Count; k++)
                    {
                        float fall = Mathf.Clamp01((t - .08f - late[k]) / .4f);
                        runs[k].style.height = Length.Percent(down[k] * fall * fall);
                    }
                    puddle.style.scale = new Scale(new Vector2(Mathf.Clamp01((t - .45f) * 2.4f), 1));
                }, () => { match.Fill(0); Won(T("waterSpilled"), "plop"); });
            }
            stream.style.display = DisplayStyle.None;
            space.RegisterCallback<PointerDownEvent>(e => { if (done) return; holding = true; stream.style.display = DisplayStyle.Flex; space.CapturePointer(e.pointerId); });
            space.RegisterCallback<PointerUpEvent>(e => { space.ReleasePointer(e.pointerId); Stop(); });
            space.RegisterCallback<PointerCancelEvent>(e => Stop());
            float last = Time.unscaledTime; int shown = 0;
            space.schedule.Execute(() =>
            {
                float now = Time.unscaledTime, step = now - last; last = now;
                if (!holding || done) return;
                held += step;
                if (held > poured) { poured = held + .13f; sounds.Play("pour", .8f + level * .9f); }      // A full bucket sounds higher.
                level += step * speed * (.3f + held * .4f);
                water.style.height = Length.Percent(Mathf.Min(1, level) * 100);
                int at = At();
                if (at != shown)
                {
                    shown = at;
                    for (int k = 1; k <= top; k++) marks[k - 1].EnableInClassList("markOn", k == at);
                    if (at > 0) sounds.Play("tick");
                }
                if (level > Brim) Stop();
            }).Every(16);
        }

        static void RainDrops(VisualElement on, int count)
        {
            var sky = on.Box("fill");
            var drops = new List<(VisualElement e, float x, float speed, float phase)>();
            for (int k = 0; k < count; k++) drops.Add((sky.Box("drop"), UnityEngine.Random.Range(0f, 365f), UnityEngine.Random.Range(700f, 1000f), UnityEngine.Random.Range(0f, 2000f)));
            if (count > 0) sky.schedule.Execute(() =>
            {
                float h = sky.resolvedStyle.height;
                if (float.IsNaN(h)) return;
                foreach (var (e, x, speed, phase) in drops) e.style.translate = new Translate(x, Mathf.Repeat(Time.unscaledTime * speed + phase, h + 60) - 40);
            }).Every(16);
        }

        /// <summary>Calls step with 0..1 for some seconds, then done. It stops by itself when the page changes.</summary>
        static void Animate(VisualElement on, float seconds, Action<float> step, Action done = null)
        {
            float start = Time.unscaledTime; IVisualElementScheduledItem item = null;
            step(0);
            item = on.schedule.Execute(() =>
            {
                float t = Mathf.Clamp01((Time.unscaledTime - start) / seconds);
                step(t);
                if (t < 1) return;
                item.Pause();
                done?.Invoke();
            }).Every(16);
        }

        // ---- Wreck: choose a crate, a barrel or a chest and break it open with three taps.

        void WreckGame()
        {
            var space = SmallGame(0x7d4c2e, true, WreckGame, T("crateTap"), T("crateHelp"), "wreck");
            // The page is the inside of the ship: a wall of wide boards.
            var hull = space.parent.Box("fill hull");
            for (int k = 0; k < 6; k++) hull.Box("board");
            hull.SendToBack();
            int chosen = -1, taps = 0;
            var crates = new List<Button>();

            void Splinter(VisualElement from, int count, float power)
            {
                Vector2 middle = space.WorldToLocal(from.worldBound.center);
                for (int k = 0; k < count; k++)
                {
                    float size = UnityEngine.Random.Range(50f, 50 + 70 * power), side = UnityEngine.Random.Range(-1f, 1f) * 330 * power, up = UnityEngine.Random.Range(.4f, 1f) * 520 * power, turn = UnityEngine.Random.Range(-700f, 700f), first = UnityEngine.Random.Range(0f, 360f);
                    var piece = space.PictureAt("plank", middle.x - size / 2, middle.y - size / 2, size, size);
                    Animate(piece, .9f, t =>
                    {
                        piece.style.translate = new Translate(side * t, -up * t + 900 * t * t);
                        piece.style.rotate = new Rotate(first + turn * t);
                        piece.style.opacity = Mathf.Clamp01((1 - t) * 4);
                    }, piece.RemoveFromHierarchy);
                }
            }

            for (int k = 0; k < Balance.Crates; k++)
            {
                int me = k;
                Button b = null; VisualElement art = null;
                b = space.Button("crate", () =>
                {
                    if (taps >= 3) return;
                    if (chosen < 0)
                    {
                        chosen = me;
                        foreach (var other in crates) if (other != b) other.SetEnabled(false);
                    }
                    taps++;
                    sounds.Play(taps == 3 ? "smash" : "crack");
                    if (taps < 3)
                    {
                        Splinter(b, 3, .6f);
                        float from = taps * 8 * (taps == 1 ? -1 : 1);
                        Animate(art, .3f, t =>
                        {
                            art.style.scale = new Scale(Vector2.one * (1 + .12f * taps + .16f * (1 - t)));
                            art.style.rotate = new Rotate(from + 14 * Mathf.Sin(t * 22) * (1 - t));
                        });
                        return;
                    }
                    ticking = false;        // The choice is made. The clock waits for the pieces to land.
                    var rest = match.OpenCrate(me);
                    art.style.display = DisplayStyle.None;
                    var item = b.Picture(IconOf(S.haul.item), "crateItem");
                    Animate(item, .45f, t => item.style.scale = new Scale(Vector2.one * (t < .7f ? t / .7f * 1.35f : Mathf.Lerp(1.35f, 1, (t - .7f) / .3f))));
                    Splinter(b, 14, 1);
                    b.schedule.Execute(() => sounds.Play("item_" + S.haul.item)).ExecuteLater(420);
                    b.schedule.Execute(() => Won(T("crateRest", string.Join(", ", rest.Select(Texts.Lower))), "good")).ExecuteLater(1300);
                });
                art = b.Picture("crate_" + k, "crateArt");
                crates.Add(b);
            }
        }

        // ---- Wood: every log lies deeper in the jungle. Nobody knows what waits there until the walk is over.

        void JungleGame()
        {
            var p = Open(0x06180f, true, JungleGame, null, true).Box("jungle");
            music.Play("jungle");
            var view = p.Box("fill");
            // Rings of leaves, one behind the other. Walking brings them closer, and a ring that has passed goes to the far end.
            const int Rings = 6; const float Size = 1600;
            var rings = new List<VisualElement>();
            for (int k = 0; k < Rings; k++) rings.Add(view.PictureAt("jungle", 200 - Size / 2, 0, Size, Size));
            foreach (var r in rings) r.style.top = new Length(42, LengthUnit.Percent);
            var eyes = view.Box("eyes"); eyes.Box("eye"); eyes.Box("eye");
            eyes.style.opacity = 0;
            float way = 0, dark = 0;
            int order = -1;
            void Draw()
            {
                float sway = Mathf.Sin(Time.unscaledTime * 1.1f);
                for (int k = 0; k < Rings; k++)
                {
                    float depth = Mathf.Repeat(k - way, Rings);
                    var r = rings[k];
                    float scale = 2.5f * Mathf.Pow(.62f, depth);
                    r.style.translate = new Translate(sway * depth * 2, new Length(-Size / 2 + 5 * Mathf.Abs(Mathf.Sin(way * 9)), LengthUnit.Pixel));
                    r.style.scale = new Scale(new Vector2(scale, scale));
                    r.style.rotate = new Rotate(k * 67 + sway * 1.5f);
                    r.style.opacity = Mathf.Clamp01(Mathf.Min(depth / .7f, (Rings - depth) * 2));
                    float light = Mathf.Clamp01(1.05f - depth * .17f) * (1 - dark);
                    r.style.unityBackgroundImageTintColor = new Color(light, light, light, 1);
                }
                int near = Mathf.CeilToInt(way);
                if (near == order) return;
                order = near;
                foreach (var r in rings.OrderBy(r => Mathf.Repeat(rings.IndexOf(r) - way, Rings)).ToList()) r.SendToBack();
            }
            view.schedule.Execute(Draw).Every(16);

            var front = p.Box("pad jungleFront");
            front.style.paddingTop = Bar + safeTop; front.style.paddingBottom = 16 + safeBottom;
            Rest();

            void Rest()
            {
                var h = S.haul;
                front.Clear();
                left = Balance.TurnSeconds;
                Clock(front);
                if (sun != null) sun.parent.style.top = safeTop + 24;
                ticking = true;
                dark = h.risk * .09f;
                Draw();
                front.Text(match.CanCarryMore ? T("logRisk", Balance.SnakeOdds - h.risk) : T("logFull"), "say b middle jungleRisk");
                // What was collected lies right above the two buttons that decide about it.
                var end = front.Box("end");
                var pics = end.Box("haul");
                for (int k = 0; k < h.n; k++) { var log = pics.Picture("icon_wood", "jungleLog"); if (k == h.n - 1) log.Pop(); }
                end.Text(Texts.Count("logs", h.n), "big h1 middle jungleCount");
                var row = end.Box("row duo");
                if (match.CanCarryMore) row.Button("dark choice", Walk, T("more"));
                row.Button("go choice", () => Bank(false), T("takeBack", h.n));
            }

            void Walk()
            {
                ticking = false; sun = null;
                int risk = S.haul.risk;
                front.Clear();
                var words = front.Text(T("walk0"), "big h1 middle walkWords");
                float seconds = 2.3f + risk * .25f + UnityEngine.Random.Range(0f, .7f), from = way, night = dark, beat = 0; int said = 0;
                sounds.Play("rustle");
                Animate(front, seconds, t =>
                {
                    // Fast at first, slower and slower, and quite still before the end.
                    way = from + 3.4f * (1 - Mathf.Pow(1 - Mathf.Clamp01(t / .85f), 2.2f));
                    dark = Mathf.Lerp(night, Mathf.Min(.72f, .4f + risk * .08f), t);
                    int say = t < .4f ? 0 : t < .75f ? 1 : 2;
                    if (say != said) { said = say; words.text = T("walk" + say); if (say == 1) sounds.Play("rustle"); }
                    // The eyes come on every walk, so they give nothing away.
                    eyes.style.opacity = t < .5f || (t > .68f && t < .73f) ? 0 : 1;
                    if (t * seconds < beat || t > .93f) return;
                    beat = t * seconds + Mathf.Lerp(.62f, .24f, t);
                    sounds.Play("heart");
                }, () =>
                {
                    eyes.style.opacity = 0;
                    match.Deeper();
                    if (S.haul.bitten) Bite(); else { sounds.Play("chop"); Rest(); }
                });
            }

            // One second: the head shoots out of the dark, keeps growing, and fades into the next page with the small friendly snake.
            void Bite()
            {
                front.Clear();
                var head = p.PictureAt("snake_bite", 0, 0, 400, 400);
                head.style.top = new Length(45, LengthUnit.Percent);
                var fade = p.Box("fill");
                fade.style.backgroundColor = Hex(Sun);
                fade.style.opacity = 0;
                sounds.Play("hiss");
                Animate(head, 1f, t =>
                {
                    float jump = Mathf.Clamp01(t / .14f), calm = Mathf.Clamp01(1 - t / .6f);
                    head.style.scale = new Scale(Vector2.one * (Mathf.Lerp(.04f, 1.1f, jump * jump) + 1.3f * t * t));
                    head.style.translate = new Translate(9 * calm * Mathf.Sin(t * 70), -200);
                    fade.style.opacity = Mathf.Clamp01((t - .72f) / .28f);
                }, () => { if (match.Starving(match.Current)) Bank(false); else Go(Step.Result); });      // A bite kills a hungry fruit at once.
            }
        }
    }
}
