using System;
using System.Collections.Generic;
using System.Linq;

namespace StrandBerry
{
    public enum PactEnd { Shared, Betrayed, Fight, Raft }

    /// <summary>What came out of the secret choices of one pact.</summary>
    public class PactResult
    {
        public PactEnd end;
        public Need need;
        /// <summary>The fruit that was betrayed, with its verdict.</summary>
        public int target = -1;
        public Verdict verdict;
        /// <summary>The fruit that won the fight with the only bat, or -1.</summary>
        public int bat = -1;
        /// <summary>What a fight spilled.</summary>
        public int food, water;
        public List<int> hungry = new List<int>(), ate = new List<int>(), starved = new List<int>();
        /// <summary>The raft: who sails, who stays, and who pushed so hard that they fell into the sea.</summary>
        public List<int> sailed = new List<int>(), left = new List<int>(), fell = new List<int>();
    }

    /// <summary>
    /// When something runs out, each fruit chooses in secret: share, or betray somebody.
    /// Shared: everyone goes hungry. That kills a fruit that was hungry the night before or has a snake bite. Betrayed: the fruit that was named most is dinner.
    /// Too many betrayals are a fight, which costs the whole store. The only bat wins it.
    /// </summary>
    public sealed partial class Match
    {
        public const int Share = -1;

        public bool Few { get { return Living.Count <= Balance.FewPlayers; } }
        /// <summary>This fruit was hungry last night.</summary>
        public bool Starving(int i) { return P(i).hungry == S.day - 1; }
        /// <summary>A snake bite lasts for the day of the bite and the day after.</summary>
        public bool Sick(int i) { return P(i).bitten >= 0 && P(i).bitten >= S.day - 1; }
        /// <summary>This fruit does not live through another hungry night.</summary>
        public bool Weak(int i) { return Starving(i) || Sick(i); }
        /// <summary>So many betrayals among n fruits are a fight: more than half. With 3 fruits, two may still agree on the third, so there only a tie is a fight.</summary>
        public static int FightFrom(int n) { return n / 2 + 1; }

        /// <summary>choice holds Share or the betrayed fruit for each one in who. For the raft, any other number than Share is a push.</summary>
        public PactResult Settle(IList<int> who, IList<int> choice)
        {
            var r = new PactResult { need = S.vote.need };
            if (r.need == Need.Raft) { Push(who, choice, r); return r; }

            var votes = new Dictionary<int, int>();
            for (int k = 0; k < who.Count; k++)
            {
                if (choice[k] == Share) continue;
                Note(who[k], Deed.Betrayed, choice[k]);
                votes[choice[k]] = votes.TryGetValue(choice[k], out int v) ? v + 1 : 1;
            }
            if (votes.Count == 0) { Hunger(r); return r; }

            var top = votes.Where(v => v.Value == votes.Values.Max()).Select(v => v.Key).ToList();
            if (who.Count <= Balance.FewPlayers ? top.Count > 1 : votes.Values.Sum() >= FightFrom(who.Count))
            {
                var armed = Enumerable.Range(0, who.Count).Where(k => choice[k] != Share && HasBat(who[k])).ToList();
                if (armed.Count != 1)
                {
                    r.end = PactEnd.Fight;
                    r.food = S.food; r.water = S.water;
                    S.food = S.water = 0;
                    Hunger(r);
                    S.meals.Clear();
                    return r;
                }
                r.bat = who[armed[0]];
                r.target = choice[armed[0]];
            }
            else r.target = Pick(top);      // Luck decides a tie among many.
            r.end = PactEnd.Betrayed;
            r.verdict = Condemn(r.target);
            return r;
        }

        /// <summary>Nobody gets a full meal. A hidden ration is eaten now and comes to light.</summary>
        void Hunger(PactResult r)
        {
            var ration = r.need == Need.Food ? Item.Food : Item.Water;
            var bags = new List<Item>();
            foreach (int i in Candidates)
            {
                var p = P(i);
                if (p.Has(ration)) { p.Remove(ration); r.ate.Add(i); }
                else if (Weak(i)) { r.starved.Add(i); bags.AddRange(Die(i, Starving(i) ? Fate.Starved : Fate.Snake)); }
                else { p.hungry = S.day; r.hungry.Add(i); }
            }
            EndMeal();
            Inherit(bags);
        }

        /// <summary>Returns what was in the bag.</summary>
        List<Item> Die(int i, Fate fate)
        {
            var p = P(i); var bag = p.Bag();
            p.alive = false; p.fate = fate;
            p.food = p.water = 0; p.items.Clear();
            return bag;
        }

        /// <summary>The camp keeps the rations and planks of a dead fruit. The rest is lost.</summary>
        void Inherit(List<Item> bag)
        {
            S.food += bag.Count(k => k == Item.Food); S.water += bag.Count(k => k == Item.Water);
            S.wood += Balance.PlankWood * bag.Count(k => k == Item.Planks);
        }

        /// <summary>Those who push go first. If they do not all fit, they fall into the sea and the others take the places.</summary>
        void Push(IList<int> who, IList<int> choice, PactResult r)
        {
            r.end = PactEnd.Raft;
            var pushers = Enumerable.Range(0, who.Count).Where(k => choice[k] != Share).Select(k => who[k]).ToList();
            foreach (int i in pushers) Note(i, Deed.Pushed);
            if (!Fits(pushers)) { r.fell = pushers; foreach (int i in pushers) Leave(i); }
            foreach (int i in Living.OrderBy(i => pushers.Contains(i) ? 0 : 1).ThenBy(i => random.Next()).ToList())
            {
                r.sailed.Add(i);
                if (Fits(r.sailed)) continue;
                r.sailed.Remove(i); r.left.Add(i);
            }
            foreach (int i in r.left) Leave(i);
            S.vote = new Ballot();
            if (r.sailed.Count > 0) Sail(Outcome.Storm);
            else S.outcome = S.players.Any(p => p.gone) ? Outcome.Storm : Outcome.Nobody;
        }

        /// <summary>The secret choice of a bot in a practice game. A weak bot trusts nobody, and a caught raft thief is the first choice.</summary>
        public int BotPact(int bot)
        {
            double mean = .15 + P(bot).greed * .45 + (Weak(bot) ? .4 : 0);
            if (Chance() >= mean) return Share;
            if (S.vote.need == Need.Raft) return bot;
            var others = Candidates.Where(x => x != bot).ToList(); var hot = others.Where(x => S.today.steal.Contains(x)).ToList();
            return hot.Count > 0 && Chance() < .7 ? Pick(hot) : Pick(others);
        }
    }
}
