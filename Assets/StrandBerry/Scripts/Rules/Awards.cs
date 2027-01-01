using System;
using System.Collections.Generic;
using System.Linq;

namespace StrandBerry
{
    public enum Award { Trigger, Traitor, Thief, Fingers, Liar, Roommate, Nosy, Snacker, Snake, Wreck, Trader, Wood, Fish, Water, Company }

    /// <summary>What each player was the best at, for the credits at the end of a game.</summary>
    public static class Awards
    {
        static int Count(State s, int i, Award a)
        {
            var p = s.players[i];
            int Deeds(params Deed[] d) { return s.secrets.Count(x => x.who == i && d.Contains(x.deed)); }
            switch (a)
            {
                case Award.Trigger: return Deeds(Deed.Shot);
                case Award.Traitor: return Deeds(Deed.Betrayed, Deed.Pushed);
                case Award.Thief: return Deeds(Deed.TriedRaft);
                case Award.Fingers: return Deeds(Deed.StoleItem);
                case Award.Liar: return Deeds(Deed.EmptyBox, Deed.JunkBox);
                case Award.Roommate: return Deeds(Deed.Crab);
                case Award.Nosy: return Deeds(Deed.Looked);
                case Award.Snacker: return Deeds(Deed.HidFish, Deed.HidWater);
                case Award.Snake: return p.bites;
                case Award.Wreck: return p.wrecks;
                case Award.Trader: return p.trades;
                case Award.Wood: return p.gaveWood;
                case Award.Fish: return p.gaveFood;
                case Award.Water: return p.gaveWater;
                default: return 0;
            }
        }

        /// <summary>One award for each player. Nobody gets an award in which another player did better. Company is for the rest.</summary>
        public static List<(Award award, int count)> For(State s)
        {
            var all = Enumerable.Range(0, s.players.Count).ToList();
            var got = all.Select(i => (Award.Company, 0)).ToList();
            foreach (Award a in Enum.GetValues(typeof(Award)))
            {
                if (a == Award.Company) continue;
                int best = all.Max(i => Count(s, i, a));
                int who = best == 0 ? -1 : all.FindIndex(i => got[i].Item1 == Award.Company && Count(s, i, a) == best);
                if (who >= 0) got[who] = (a, best);
            }
            return got;
        }

        public static int Brought(Player p) { return p.gaveFood + p.gaveWater + p.gaveWood; }

        /// <summary>The fruit that got home and brought the camp the most. Raft thieves come last. -1 when nobody got home.</summary>
        public static int Winner(State s)
        {
            var home = Enumerable.Range(0, s.players.Count).Where(i => s.players[i].gone).ToList();
            return home.Count == 0 ? -1 : home.OrderBy(i => s.players[i].fate == Fate.Stole).ThenByDescending(i => Brought(s.players[i])).First();
        }
    }
}
