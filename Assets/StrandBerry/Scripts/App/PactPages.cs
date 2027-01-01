using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace StrandBerry
{
    /// <summary>The pages of the pact, for the nights when something runs out: the problem, one secret choice each, the reveal, and what came of it.</summary>
    public sealed partial class Game
    {
        void PactStart()
        {
            bool raft = S.vote.need == Need.Raft;
            var who = raft ? match.Living : match.Candidates;
            if (who.Count == 1) { PactOutcome(match.Settle(who, new[] { Match.Share })); return; }
            var weak = who.Where(match.Weak).ToList();
            var p = Open(Coral, false, PactStart).Box("pad centre");
            music.Play("vote");
            p.Text(T("p." + S.vote.need, S.vote.need == Need.Food ? S.food : S.water, who.Count), "big h1 middle pactTop");
            if (raft) p.Text(T("raftHas", match.Seats, S.food, S.water, who.Count), "b middle");
            var row = p.Box("haul" + (who.Count > 4 ? " crowd" : ""));
            foreach (int i in who) Cast(row, i, Face(i, "scared"), 0);
            p.Text(T(raft ? "p.raftInfo" : "p.info"), "info middle");
            if (!raft && weak.Count > 0) p.Text(T("p.already", Names(weak)), "b middle warn");
            Bats(p, "p.bat");
            p.Box("end").Button("go light", () => Ask(who, new List<int>()), T("p.go"));
        }

        /// <summary>A fruit in a row, with a word below it when it is hungry or bitten.</summary>
        void Cast(VisualElement row, int i, string art, float wait)
        {
            var c = row.Box("cast");
            c.Picture(art, "loser").Pop(wait);
            Warn(c, i, "tag", "castWarn");
        }

        /// <summary>Everyone chooses alone. The phone goes on at once, so nobody sees the choice.</summary>
        void Ask(List<int> who, List<int> choice)
        {
            while (choice.Count < who.Count && match.P(who[choice.Count]).bot) choice.Add(match.BotPact(who[choice.Count]));
            if (choice.Count == who.Count) { var r = match.Settle(who, choice); Reveal(who, choice, r); return; }
            int i = who[choice.Count];
            sounds.Play("pass");
            left = Balance.TurnSeconds;
            Pass(i, Choose, false);

            void Pick(int c) { sounds.Play("tick"); choice.Add(c); Ask(who, choice); }

            void Choose()
            {
                bool raft = S.vote.need == Need.Raft;
                var p = OpenFor(i, Choose);
                music.Play("vote");
                // Too slow is the same as sharing, so nobody waits for long.
                Clock(p);
                ticking = true; late = () => Pick(Match.Share);
                var head = p.Box("who");
                head.Picture(Face(i, "sly"), "whoFruit");
                head.Text(T(raft ? "p.askRaft" : "p.ask"), "big whoText");
                if (!raft) Warn(p, i, "p.weak", "");
                void Big(string classes, string title, string info, Action press)
                {
                    var b = p.Button(classes + " pactChoice", press);
                    b.Text(title, "big pactTitle middle"); b.Text(info, "info middle");
                }
                Big("light", T(raft ? "p.after" : "p.share"), T(raft ? "p.afterInfo" : "p.shareInfo"), () => Pick(Match.Share));
                if (raft) { Big("dark", T("p.push"), T("p.pushInfo"), () => Pick(i)); return; }
                p.Text(T("p.betray"), "big h1 middle");
                p.Text(who.Count <= Balance.FewPlayers ? T("p.betrayInfo") : T("p.betrayMany", Match.FightFrom(who.Count)), "info middle");
                if (who.Count > 3) Tiles(p, who.Where(x => x != i), "scared", Pick); else Faces(p, who.Where(x => x != i), "scared", Pick);
            }
        }

        /// <summary>The camp at night behind a page: stars that twinkle, the moon, the island, and a fire between the fruits. around is how many fruits stand side by side on the sand, or 0 for no fire.</summary>
        void Camp(VisualElement on, int around)
        {
            const float Up = 140;       // How high the lower edge of the island picture lies.
            var view = on.Box("fill party");
            var sand = view.Box("at");
            sand.style.left = 0; sand.style.right = 0; sand.style.bottom = 0; sand.style.height = Up + 2; sand.style.backgroundColor = Hex(0x75636a);
            var isle = view.PictureAt("island_night", Shift, 0, Island.Width * Zoom, Island.Height * Zoom);
            isle.style.top = StyleKeyword.Auto; isle.style.bottom = Up;
            // The same sky each time the page is built. No star lies on the palm tree or the moon.
            var r = new System.Random(7); var stars = new List<VisualElement>();
            while (stars.Count < 34)
            {
                float x = r.Next(4, 394), up = r.Next(410, 860), size = r.Next(2, 6);
                if (x < 175 && up < 490 || Mathf.Abs(x - 345) < 42 && Mathf.Abs(up - 475) < 42) continue;
                var s = view.Box("at star");
                s.style.left = x; s.style.bottom = up; s.style.width = s.style.height = size;
                stars.Add(s);
            }
            view.schedule.Execute(() => { for (int k = 0; k < stars.Count; k++) stars[k].style.opacity = .55f + .45f * Mathf.Sin(Time.unscaledTime * (1 + k % 4 * .5f) + k); }).Every(50);
            if (around < 1 || around > 3) return;
            float middle = around == 1 ? 310 : 12 + 376f * (around / 2) / around;
            var glow = view.Box("at glow"); glow.style.left = middle - 110; glow.style.bottom = 72;
            var fire = view.PictureAt("fire", middle - 42, 0, 84, 84);
            fire.style.top = StyleKeyword.Auto; fire.style.bottom = 172;
            fire.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(90));
            fire.schedule.Execute(() =>
            {
                float t = Time.unscaledTime, flicker = Mathf.Sin(t * 9) * .5f + Mathf.Sin(t * 14.3f) * .5f;
                fire.style.scale = new Scale(new Vector2(1 - .04f * flicker, 1 + .09f * flicker));
                glow.style.scale = new Scale(new Vector2(1, .3f) * (1 + .05f * flicker));      // A flat pool of light.
            }).Every(16);
        }

        /// <summary>The choices turn over one by one, with a drum beat for each. Two or three fruits stand around the fire and speak. More fruits get one line each.</summary>
        void Reveal(List<int> who, List<int> choice, PactResult r)
        {
            bool raft = r.need == Need.Raft;
            bool many = who.Count > 3;
            var on = Open(Night, true, () => Reveal(who, choice, r));
            Camp(on, many ? 0 : who.Count);
            var p = on.Box("pad camped");
            p.Text(T("p.truth"), "big h1 middle");
            var list = p.Box(many ? "pactList pactMany" : "campers");
            var words = new List<Label>(); var signs = new List<VisualElement>();
            foreach (int i in who)
            {
                var spot = many ? null : list.Box("camper");
                var c = many ? list.Box("pactCard") : spot.Box("bubble");
                // The choices are settled already, but this page does not tell yet who dies. So everybody looks as weak as at the moment of the choice.
                string face = "fruit_" + Fruit(i) + "_" + Ailing(i, "ok");
                if (many) c.Picture(face, "whoFruit"); else { c.Box("bubbleTail"); spot.Picture(face, "camperFruit"); }
                c.Text(Name(i), many ? "big whoText" : "b middle");
                signs.Add(c.Box("sign"));
                words.Add(c.Text("?", "big pactWord"));
            }
            // What the choices lead to, in one line, before the next page shows it.
            var sum = p.Text(r.bat >= 0 ? T("p.batWins", Name(r.bat)) : r.end == PactEnd.Fight ? who.Count == 2 ? T("p.clash") : T("p.clashMany", choice.Count(c => c != Match.Share)) : r.end == PactEnd.Shared ? T("p.allShared") : r.end == PactEnd.Betrayed ? T("p.named", Name(r.target)) : "", "big h2 middle pactSum" + (many ? "" : " campSum"));
            sum.style.visibility = Visibility.Hidden;
            var go = p.Box("end").Button("go", () => { if (r.end == PactEnd.Fight) Fight(who.Where((x, k) => choice[k] != Match.Share).ToList(), r); else PactOutcome(r); }, T("next"));
            go.style.visibility = Visibility.Hidden;
            Next(0);
            void Next(int k)
            {
                p.schedule.Execute(() =>
                {
                    if (k == who.Count) { go.style.visibility = sum.style.visibility = Visibility.Visible; if (r.end == PactEnd.Fight || r.bat >= 0) sounds.Play("punch"); sum.Pop(); return; }
                    bool kind = choice[k] == Match.Share;
                    sounds.Play("drum" + Math.Min(3, k + 1));
                    sounds.Play(kind ? "share" : "knife");
                    words[k].text = kind ? T(raft ? "p.didAfter" : "p.didShare") : raft ? T("p.didPush") : T("p.didBetray", Texts.Whom(Fruit(choice[k])));
                    words[k].parent.AddToClassList(kind ? "pactKind" : "pactMean");
                    words[k].AddToClassList("pactTold");
                    // The choice as a picture: the thing that is shared, the betrayed fruit, or the raft, pale for a fruit that waits.
                    signs[k].Picture(raft ? "icon_steal" : !kind ? "fruit_" + Fruit(choice[k]) + "_scared" : r.need == Need.Food ? "icon_fish" : "icon_water", kind || raft ? "signThing" : "signFruit").Pop().style.opacity = raft && kind ? .35f : StyleKeyword.Null;
                    words[k].Pop();
                    Next(k + 1);
                }).ExecuteLater(k == who.Count ? 500 : Math.Min(950, 3600 / who.Count));
            }
        }

        /// <summary>Too many betrayals: a fight that nobody wins. First the blows, then the result step by step: nobody is eaten, the store is empty, and who goes hungry or dies.</summary>
        void Fight(List<int> who, PactResult r)
        {
            var on = Open(Night, true, () => Fight(who, r));
            Camp(on, 0);
            var p = on.Box("pad");
            p.Text(who.Count == 2 ? T("p.both") : T("p.manyBetrayed", who.Count), "big h1 middle");
            var ring = p.Box("ring");
            var pics = who.Select((i, k) => ring.PictureAt("fruit_" + Fruit(i) + "_sly", 0, 12, 112, 125, 0)).ToList();
            // After the blows both look the way they feel.
            var sore = who.Select(i => ring.PictureAt(After(i), 0, 12, 112, 125, 0)).ToList();
            string After(int i) { return "fruit_" + Fruit(i) + (r.starved.Contains(i) ? "_dead" : r.hungry.Contains(i) ? "_hungry" : "_scared"); }
            var spill = new List<VisualElement>();
            for (int k = 0; k < 8; k++) spill.Add(ring.PictureAt(k % 2 == 0 ? "icon_fish" : "icon_water", 164, 58, 48, 48, 0));
            var facts = p.Box("facts");
            void Fact(string classes, string head, string words, List<int> faces = null)
            {
                var c = facts.Box("fact " + classes);
                // The ring already shows the fighters, so faces come only when there is room.
                if (faces != null && r.hungry.Count + r.starved.Count <= 3 && (r.hungry.Count == 0 || r.starved.Count == 0)) { var row = c.Box("haul factFaces"); foreach (int i in faces) row.Picture(After(i), "factFace"); }
                if (head != null) c.Text(head, "big factHead middle");
                if (words != null) c.Text(words, "b middle");
            }
            Fact("factGood", T("p.nobodyWon"), null);
            // What the camp had and lost, as two big numbers.
            var lost = facts.Box("lost factBad");
            void Lost(string art, int n, string what)
            {
                var c = lost.Box("lostPart");
                c.Picture(art, "lostIcon");
                var words = c.Box("grow");
                words.Text(n > 0 ? "-" + n : "0", "big lostNumber"); words.Text(what, "b");
            }
            Lost("icon_fish", r.food, T("p.lostFood")); Lost("icon_water", r.water, T("p.lostWater"));
            if (r.ate.Count > 0) Fact("factGood", null, T("p.ate" + r.need, Names(r.ate)));
            if (r.hungry.Count > 0) Fact("factHungry", T("p.fightHungry", Names(r.hungry)), T("p.fightWarn"), r.hungry);
            if (r.starved.Count > 0) Fact("factBad", T("p.fightDead", Names(r.starved)), T("p.fightDeadWhy"), r.starved);
            var go = p.Box("end").Button("go", Dinner, T("next"));
            foreach (var f in facts.Children()) f.style.visibility = Visibility.Hidden;
            go.style.visibility = Visibility.Hidden;
            sounds.Play("brawl");
            int blows = 0, told = 0;
            float length = 1.7f + facts.childCount * .75f;
            Animate(ring, length, t =>
            {
                float now = t * length, burst = Mathf.Clamp01((now - .5f) / 1f);
                for (int k = 0; k < pics.Count; k++)
                {
                    float side = pics.Count == 1 ? 0 : k * 2f / (pics.Count - 1) - 1, hit = now < 1.6f ? Mathf.Abs(Mathf.Sin(now * 7)) : 0;
                    pics[k].style.left = 188 - 56 + side * (96 - 52 * hit);
                    pics[k].style.rotate = new Rotate(-side * 24 * hit);
                    sore[k].style.left = pics[k].style.left;
                    pics[k].style.visibility = now < 1.6f ? Visibility.Visible : Visibility.Hidden;
                    sore[k].style.visibility = now < 1.6f ? Visibility.Hidden : Visibility.Visible;
                }
                if (now < 1.6f && now * 7 / Mathf.PI > blows + .5f) { blows++; sounds.Play("punch"); }
                for (int k = 0; k < spill.Count; k++)
                {
                    float way = (k - 3.5f) * 52;
                    spill[k].style.translate = new Translate(way * burst, -150 * 4 * burst * (1 - burst) * (.6f + k % 3 * .2f) + 110 * burst);
                    spill[k].style.rotate = new Rotate(way * 2 * burst);
                    spill[k].style.opacity = burst <= 0 ? 0 : Mathf.Clamp01((1 - burst) * 3);
                }
                while (told < facts.childCount && now > 1.6f + told * .75f)
                {
                    var f = facts[told++];
                    f.style.visibility = Visibility.Visible; f.Pop();
                    sounds.Play(f.ClassListContains("factBad") ? "bad" : "tick");
                }
            }, () => { go.style.visibility = Visibility.Visible; });
        }

        void PactOutcome(PactResult r)
        {
            if (r.end == PactEnd.Betrayed) { sounds.Play(r.verdict.result == Result.Saved ? "sly" : "eat"); ShowVerdict(r.verdict); return; }
            if (r.end == PactEnd.Raft) { End(); return; }      // The last picture shows who sailed, who stayed and who fell.
            bool bad = r.starved.Count > 0;
            sounds.Play(r.starved.Count > 0 ? "bad" : r.hungry.Count > 0 ? "growl" : "good");
            Show();
            void Show()
            {
                int all = r.ate.Count + r.hungry.Count + r.starved.Count;
                var on = Open(bad ? Night : Sun, bad, Show);
                if (bad) Camp(on, all);
                var p = on.Box("pad centre" + (bad ? " camped" : ""));
                string head = r.starved.Count > 0 ? T("p.starved", Names(r.starved)) : r.hungry.Count > 0 ? T("p.hungry", Names(r.hungry)) : T("p.allAte");
                p.Text(head, "big h1 middle pactTop");
                var row = p.Box("haul losers" + (all > 4 ? " crowd" : ""));
                foreach (int i in r.ate) row.Picture(Face(i, "ok"), "loser").Pop();
                foreach (int i in r.hungry) row.Picture("fruit_" + Fruit(i) + "_hungry", "loser").Pop(.15f);
                foreach (int i in r.starved) row.Picture(Face(i, "dead"), "loser").Pop(.3f);
                if (r.ate.Count > 0) p.Text(T("p.ate" + r.need, Names(r.ate)), "info middle");
                if (r.hungry.Count > 0) p.Text(T("p.hungryInfo"), "b middle warn");
                p.Box("end").Button("go", Dinner, T("next"));
            }
        }
    }
}
