using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace StrandBerry
{
    /// <summary>The pages of the pact, which takes the place of the vote with 2 or 3 fruits: the problem, one secret choice each, the reveal, and what came of it.</summary>
    public sealed partial class Game
    {
        void PactStart()
        {
            bool raft = S.vote.need == Need.Raft;
            var who = raft ? match.Living : match.Candidates;
            if (who.Count == 1) { PactOutcome(match.Settle(who, new[] { Match.Share })); return; }
            var hungry = who.Where(match.Starving).ToList();
            var p = Open(Coral, false, PactStart).Box("pad centre");
            music.Play("vote");
            p.Text(T("p." + S.vote.need, S.vote.need == Need.Food ? S.food : S.water, who.Count), "big h1 middle pactTop");
            if (raft) p.Text(T("raftHas", match.Seats, S.food, S.water, who.Count), "b middle");
            var row = p.Box("haul");
            foreach (int i in who) row.Picture(Face(i, "scared"), "loser").Pop();
            p.Text(T(raft ? "p.raftInfo" : "p.info"), "info middle");
            if (!raft && hungry.Count > 0) p.Text(T("p.already", Names(hungry)), "b middle say");
            Bats(p, "p.bat");
            p.Box("end").Button("go light", () => Ask(who, new List<int>()), T("p.go"));
        }

        /// <summary>Everyone chooses alone. The phone goes on at once, so nobody sees the choice.</summary>
        void Ask(List<int> who, List<int> choice)
        {
            while (choice.Count < who.Count && match.P(who[choice.Count]).bot) choice.Add(match.BotPact(who[choice.Count]));
            if (choice.Count == who.Count) { var r = match.Settle(who, choice); Reveal(who, choice, r); return; }
            int i = who[choice.Count];
            sounds.Play("pass");
            Pass(i, Choose, false);

            void Pick(int c) { sounds.Play("tick"); choice.Add(c); Ask(who, choice); }

            void Choose()
            {
                bool raft = S.vote.need == Need.Raft;
                var p = OpenFor(i, Choose);
                music.Play("vote");
                var head = p.Box("who");
                head.Picture(Face(i, "sly"), "whoFruit");
                head.Text(T(raft ? "p.askRaft" : "p.ask"), "big whoText");
                if (!raft && match.Starving(i)) p.Text(T("p.starving"), "b say");
                void Big(string classes, string title, string info, Action press)
                {
                    var b = p.Button(classes + " pactChoice", press);
                    b.Text(title, "big pactTitle middle"); b.Text(info, "info middle");
                }
                Big("light", T(raft ? "p.after" : "p.share"), T(raft ? "p.afterInfo" : "p.shareInfo"), () => Pick(Match.Share));
                if (raft) { Big("dark", T("p.push"), T("p.pushInfo"), () => Pick(i)); return; }
                p.Text(T("p.betray"), "big h1 middle");
                p.Text(T("p.betrayInfo"), "info middle");
                Faces(p, who.Where(x => x != i), "scared", Pick);
            }
        }

        /// <summary>The choices turn over one by one, with a drum beat for each.</summary>
        void Reveal(List<int> who, List<int> choice, PactResult r)
        {
            bool raft = r.need == Need.Raft;
            var p = Open(Night, true, () => Reveal(who, choice, r)).Box("pad");
            p.Text(T("p.truth"), "big h1 middle");
            var list = p.Box("pactList");
            var words = new List<Label>();
            foreach (int i in who)
            {
                var c = list.Box("pactCard");
                c.Picture(Face(i, "ok"), "whoFruit");
                c.Text(Name(i), "big whoText");
                words.Add(c.Text("?", "big pactWord"));
            }
            // What the choices lead to, in one line, before the next page shows it.
            var sum = p.Text(r.end == PactEnd.Fight ? T("p.clash") : r.bat >= 0 ? T("p.batWins", Name(r.bat)) : "", "big h2 middle pactSum");
            sum.style.visibility = Visibility.Hidden;
            var go = p.Box("end").Button("go", () => { if (r.end == PactEnd.Fight) Fight(who.Where((x, k) => choice[k] != Match.Share).ToList(), r); else PactOutcome(r); }, T("next"));
            go.style.visibility = Visibility.Hidden;
            Next(0);
            void Next(int k)
            {
                p.schedule.Execute(() =>
                {
                    if (k == who.Count) { go.style.visibility = sum.style.visibility = Visibility.Visible; if (sum.text != "") { sounds.Play("punch"); sum.Pop(); } return; }
                    bool kind = choice[k] == Match.Share;
                    sounds.Play("drum" + Math.Min(3, k + 1));
                    sounds.Play(kind ? "share" : "knife");
                    words[k].text = kind ? T(raft ? "p.didAfter" : "p.didShare") : raft ? T("p.didPush") : T("p.didBetray", Texts.Whom(Fruit(choice[k])));
                    words[k].parent.AddToClassList(kind ? "pactKind" : "pactMean");
                    words[k].Pop();
                    Next(k + 1);
                }).ExecuteLater(k == who.Count ? 500 : 950);
            }
        }

        /// <summary>Betrayed each other: a fight that nobody wins. First the blows, then what it cost, line by line.</summary>
        void Fight(List<int> who, PactResult r)
        {
            var p = Open(Night, true, () => Fight(who, r)).Box("pad");
            p.Text(T("p.fight"), "big h1 middle");
            var ring = p.Box("ring");
            var pics = who.Select((i, k) => ring.PictureAt(Face(i, "sly"), 0, 28, 112, 125, 0)).ToList();
            // After the blows both look the way they feel.
            var sore = who.Select(i => ring.PictureAt(Face(i, match.P(i).alive ? "scared" : "dead"), 0, 28, 112, 125, 0)).ToList();
            var spill = new List<VisualElement>();
            for (int k = 0; k < 8; k++) spill.Add(ring.PictureAt(k % 2 == 0 ? "icon_fish" : "icon_water", 164, 58, 48, 48, 0));
            var facts = p.Box("facts");
            void Fact(string art, string words, string classes = "")
            {
                var c = facts.Box("fact " + classes);
                if (art != null) c.Picture(art, "factPic");
                c.Text(words, "b grow");
            }
            Fact(null, T("p.fightWho", Names(who)));
            Fact("icon_fish", T("p.lostFood", r.food), "factBad");
            Fact("icon_water", T("p.lostWater", r.water), "factBad");
            if (r.ate.Count > 0) Fact(null, T("p.ate" + r.need, Names(r.ate)));
            if (r.hungry.Count > 0) Fact(Face(r.hungry[0], "scared"), T("p.fightHungry", Names(r.hungry)));
            if (r.starved.Count > 0) Fact(Face(r.starved[0], "dead"), T("p.fightDead", Names(r.starved)), "factBad");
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
            if (r.end == PactEnd.Betrayed) { sounds.Play(r.verdict.result == Result.Saved ? "sly" : "eat"); ShowVerdict(r.verdict, null, true); return; }
            if (r.end == PactEnd.Raft) { End(); return; }      // The last picture shows who sailed, who stayed and who fell.
            bool bad = r.starved.Count > 0;
            sounds.Play(r.starved.Count > 0 ? "bad" : r.hungry.Count > 0 ? "growl" : "good");
            Show();
            void Show()
            {
                var p = Open(bad ? Night : Sun, bad, Show).Box("pad centre");
                string head = r.starved.Count > 0 ? T("p.starved", Names(r.starved)) : r.hungry.Count > 0 ? T("p.hungry", Names(r.hungry)) : T("p.allAte");
                p.Text(head, "big h1 middle pactTop");
                var row = p.Box("haul losers");
                foreach (int i in r.ate) row.Picture(Face(i, "ok"), "loser").Pop();
                foreach (int i in r.hungry) row.Picture(Face(i, "scared"), "loser").Pop(.15f);
                foreach (int i in r.starved) row.Picture(Face(i, "dead"), "loser").Pop(.3f);
                if (r.ate.Count > 0) p.Text(T("p.ate" + r.need, Names(r.ate)), "info middle");
                if (r.hungry.Count > 0) p.Text(T("p.hungryInfo"), "info middle");
                p.Box("end").Button("go", Dinner, T("next"));
            }
        }
    }
}
