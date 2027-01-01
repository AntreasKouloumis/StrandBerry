using System;
using System.Collections.Generic;
using System.Linq;

namespace StrandBerry
{
    /// <summary>What an item did, for the text on the screen.</summary>
    public class Effect { public Item item; public int target = -1, days; public Item loot; public List<Item> bag = new List<Item>(); }

    /// <summary>The rules. No drawing, no timers and no text in this file.</summary>
    public sealed partial class Match
    {
        public readonly State S;
        readonly Random random;

        public Match(State state, Random random) { S = state; this.random = random; }

        public static Match New(IList<int> fruits, bool bots, Random random)
        {
            var s = new State();
            var m = new Match(s, random);
            int n = fruits.Count;
            s.storm = random.Next(Balance.StormMin, Balance.StormMax + 1);
            s.food = s.water = Balance.Start(n); s.wood = Balance.StartWood(n);
            for (int i = 0; i < n; i++) s.players.Add(new Player { fruit = fruits[i], bot = bots && i > 0, greed = (float)random.NextDouble() });

            // Everybody starts with an empty bag. Wash fills it, one thing each turn.
            m.NewDeck();
            m.BeginDay();
            return m;
        }

        // ---- Questions

        public Player P(int i) { return S.players[i]; }
        public int Current { get { return S.order[S.at]; } }
        public bool LapDone { get { return S.at >= S.order.Count; } }
        public bool LastDay { get { return S.day >= S.storm; } }
        public bool Practice { get { return S.players.Any(p => p.bot); } }
        public List<int> Living { get { return Enumerable.Range(0, S.players.Count).Where(i => P(i).alive && !P(i).gone).ToList(); } }
        public int Seats { get { return S.wood / Balance.SeatWood; } }
        /// <summary>A raft with at least one seat can be stolen, until everybody fits on it. It takes one thief for each seat to sail it.</summary>
        public bool RaftTempts { get { return S.day >= Balance.StealFromDay && Seats >= 1 && Seats < Living.Count; } }
        public bool CanSteal { get { return RaftTempts && Packed(Current); } }
        /// <summary>This fruit hides enough food and water to sail off without the camp.</summary>
        public bool Packed(int i) { return P(i).food >= Balance.Pack && P(i).water >= Balance.Pack; }
        /// <summary>Enough fruits have packed to sail the raft tonight, and not only this one. The game says so, and never says who.</summary>
        public bool Suspicious(int me) { return RaftTempts && Living.Count(Packed) >= Seats && Living.Any(i => i != me && Packed(i)); }
        public List<int> Candidates { get { return Living.Where(i => !S.vote.safe.Contains(i)).ToList(); } }
        public bool HasBat(int i) { return P(i).alive && !P(i).gone && P(i).items.Contains(Item.Bat); }

        public static bool Aims(Item k) { return k == Item.Crab || k == Item.Spy || k == Item.Hook || k == Item.Gun; }
        public static bool Junk(Item k) { return k == Item.Keys || k == Item.Ticket || k == Item.Brush || k == Item.Pants; }
        public static bool Weapon(Item k) { return k == Item.Gun || k == Item.Bullet || k == Item.Bat; }
        public bool CanUse(int i, Item k)
        {
            if (k == Item.Planks || k == Item.Baro) return true;
            return Aims(k) && Living.Count > 1 && (k != Item.Gun || P(i).items.Contains(Item.Bullet));
        }

        // ---- The day

        T Pick<T>(IList<T> a) { return a[random.Next(a.Count)]; }
        double Chance() { return random.NextDouble(); }

        void NewDeck()
        {
            S.deck.Clear();
            foreach (var d in Balance.Deck) for (int k = 0; k < d.count; k++) S.deck.Add(d.item);
            for (int i = S.deck.Count - 1; i > 0; i--) { int j = random.Next(i + 1); var x = S.deck[i]; S.deck[i] = S.deck[j]; S.deck[j] = x; }
        }

        Item Draw()
        {
            if (S.deck.Count == 0) NewDeck();
            var k = S.deck[S.deck.Count - 1];
            S.deck.RemoveAt(S.deck.Count - 1);
            return k;
        }

        /// <summary>How many life jackets can still be found.</summary>
        int JacketsLeft { get { return Balance.Jackets(S.players.Count) - S.players.Sum(p => p.items.Count(k => k == Item.Jacket)); } }

        void PutBack(Item k) { S.deck.Insert(random.Next(S.deck.Count + 1), k); }

        /// <summary>Puts a new find in a bag. Tins and bottles become rations. A gun is always found empty.</summary>
        void Find(Player p, Item k)
        {
            if (k == Item.Tin) p.food += Balance.TinFood;
            else if (k == Item.Bottle) p.water += Balance.BottleWater;
            else p.items.Add(k);
        }

        void Note(int who, Deed deed, int target = -1, Item item = Item.None)
        {
            S.secrets.Add(new Secret { who = who, deed = deed, target = target, item = item, day = S.day });
        }

        public void BeginDay()
        {
            S.day++;
            S.rain = LastDay ? Balance.StormRain : Pick(Balance.Rain);
            var l = Living;
            S.pinched = l.Where(S.today.crab.Contains).ToList();
            S.today = new Day();
            int k = (S.day - 1) % l.Count;
            S.order.Clear();
            foreach (int i in l.Skip(k).Concat(l.Take(k)))
                if (P(i).skip > 0) P(i).skip = 0; else S.order.Add(i);
            S.at = 0; S.heard = 0; S.traded = false; S.washed = Item.None;
            S.haul = new Haul(); S.vote = new Ballot();
            S.meals = new List<Need> { Need.Water, Need.Food };
        }

        // ---- One turn: Wash up one thing, Start a job, Bank what it brought, then trade and EndTurn.

        /// <summary>The sea brings the current fruit one thing for its bag. Another call in the same turn only tells what it was.</summary>
        public Item Wash()
        {
            if (S.washed != Item.None) return S.washed;
            var beach = Balance.Beach.Where(b => b.item != Item.Jacket || JacketsLeft > 0).ToList();
            int r = random.Next(beach.Sum(b => b.count)), k = 0;
            while ((r -= beach[k].count) >= 0) k++;
            Find(P(Current), S.washed = beach[k].item);
            return S.washed;
        }

        public void Start(Job job)
        {
            var h = S.haul = new Haul { job = job };
            if (job == Job.Fish) h.n = Math.Min(Pick(Balance.Fish), Fishes[2]);
            if (job == Job.Water) Fill(2);
            if (job == Job.Wood) h.n = 1;
            if (job == Job.Wreck)
            {
                while (h.crates.Count < Balance.Crates)
                {
                    // A life jacket too many is left out for good.
                    var k = Draw();
                    if (k != Item.Jacket || h.crates.Count(x => x == k) < JacketsLeft) h.crates.Add(k);
                }
                h.item = h.crates[0];
            }
        }

        // The small games. Without them, as for a bot or when the time runs out, Start has already set a result.

        /// <summary>Fishing: size is the number of the fish in Balance.FishSizes, or -1 for a miss. A miss and a touch at the edge still bring a tiny fish.</summary>
        public void Catch(int size, bool near = false)
        {
            S.haul.n = near || size < 0 ? Balance.TinyFish : Fishes[size];
        }

        /// <summary>Water: the mark that was reached, from 1 to 4. A spill leaves what the lowest mark brings.</summary>
        public void Fill(int mark) { S.haul.n = Water(Math.Max(1, mark)); }
        /// <summary>Food for the small, middle and big fish.</summary>
        public int[] Fishes { get { return Balance.FishSizes(S.players.Count); } }
        /// <summary>What a mark on the bucket brings today.</summary>
        public int Water(int mark) { return Balance.Water(mark, S.rain, S.players.Count); }
        /// <summary>A very small haul cannot be split, so there is nothing to hide.</summary>
        public bool CanHide { get { var h = S.haul; return (h.job == Job.Fish || h.job == Job.Water) && h.n >= Balance.HideFrom; } }

        /// <summary>Wreck: opens one crate and returns what was in the others.</summary>
        public List<Item> OpenCrate(int k)
        {
            var h = S.haul; h.item = h.crates[k];
            return h.crates.Where((x, at) => at != k).ToList();
        }

        public void Cancel() { if (S.haul.job == Job.Steal || S.haul.job == Job.Watch) S.haul = new Haul(); }

        public bool CanCarryMore { get { return S.haul.job == Job.Wood && !S.haul.bitten && S.haul.n < Balance.MostLogs; } }

        /// <summary>One more log. A snake bite leaves 1 wood and costs the next day. It kills a hungry fruit.</summary>
        public void Deeper()
        {
            var h = S.haul;
            if (random.Next(Balance.SnakeOdds - h.risk) == 0) { h.n = 1; h.bitten = true; }
            else { h.n++; h.risk++; }
        }

        /// <summary>Bank and EndTurn in one step, for a turn without a trade.</summary>
        public void Finish(bool hide) { Bank(hide); EndTurn(); }

        /// <summary>The camp or the bag gets the haul. The turn goes on, so the fruit can trade what it just found.</summary>
        public void Bank(bool hide)
        {
            int i = Current; var h = S.haul; var p = P(i); var t = S.today;
            if (h.job == Job.Steal) t.steal.Add(i);
            else if (h.job == Job.Watch) t.watch.Add(i);
            else if (h.job == Job.Wreck) { t.wreck++; p.wrecks++; Find(p, h.item); h.crates.Remove(h.item); foreach (var k in h.crates) PutBack(k); }
            else if (h.job != Job.None)
            {
                int kept = hide && CanHide ? 1 : 0;
                var trip = h.job == Job.Fish ? t.fish : h.job == Job.Water ? t.water : t.wood;
                trip.who++; trip.got += h.n - kept;
                if (h.job == Job.Fish) p.gaveFood += h.n - kept; else if (h.job == Job.Water) p.gaveWater += h.n - kept; else p.gaveWood += h.n;
                if (kept > 0) { p.Add(h.job == Job.Fish ? Item.Food : Item.Water); Note(i, h.job == Job.Fish ? Deed.HidFish : Deed.HidWater); }
                if (h.bitten)
                {
                    p.skip = 1; p.bites++; t.bitten.Add(i);
                    if (Starving(i)) Inherit(Die(i, Fate.Snake)); else p.bitten = S.day;
                }
            }
            S.haul = new Haul();
        }

        public void EndTurn() { S.traded = false; S.washed = Item.None; S.at++; }

        /// <summary>A hidden ration goes to the camp.</summary>
        public void Give(int i, Item ration)
        {
            P(i).Remove(ration);
            if (ration == Item.Food) { S.food++; P(i).gaveFood++; } else { S.water++; P(i).gaveWater++; }
        }

        public Effect Use(int i, Item k, int to = -1)
        {
            var p = P(i); var q = to >= 0 ? P(to) : null;
            var e = new Effect { item = k, target = to };
            if (k == Item.Gun) { Shoot(i, to, e); return e; }
            p.Remove(k);
            if (k == Item.Planks) { S.wood += Balance.PlankWood; p.gaveWood += Balance.PlankWood; }
            if (k == Item.Baro) e.days = S.storm - S.day;
            if (k == Item.Crab) { q.skip = 1; if (!S.today.crab.Contains(to)) S.today.crab.Add(to); Note(i, Deed.Crab, to); }
            if (k == Item.Spy) { e.bag = q.Bag(); Note(i, Deed.Looked, to); }
            if (k == Item.Hook)
            {
                var bag = q.Bag();
                if (bag.Count > 0) { e.loot = Pick(bag); q.Remove(e.loot); p.Add(e.loot); Note(i, Deed.StoleItem, to, e.loot); }
            }
            return e;
        }

        /// <summary>The shot lands at once and everyone hears it. A frying pan stops one bullet.</summary>
        void Shoot(int i, int to, Effect e)
        {
            var p = P(i); var q = P(to);
            p.Remove(Item.Bullet);
            Note(i, Deed.Shot, to);
            var shot = new Shot { by = i, to = to, pan = q.items.Contains(Item.Pan) };
            S.today.shots.Add(shot);
            if (shot.pan) { q.Remove(Item.Pan); return; }
            q.alive = false; q.fate = Fate.Jam;
            e.bag = q.Bag();
            foreach (var x in e.bag) p.Add(x);
            q.food = q.water = 0; q.items.Clear();
            if (S.today.steal.Remove(to)) Note(to, Deed.TriedRaft);
            S.today.watch.Remove(to);
            int turn = S.order.IndexOf(to);
            if (turn > S.at) S.order.RemoveAt(turn);
        }

        /// <summary>Two sealed boxes change hands. The screens never send an empty box, which is None.</summary>
        public void Trade(int a, int b, Item fromA, Item fromB)
        {
            if (fromA != Item.None) P(a).Remove(fromA);
            if (fromB != Item.None) P(b).Remove(fromB);
            P(a).Add(fromB); P(b).Add(fromA);
            NoteBox(a, b, fromA); NoteBox(b, a, fromB);
            P(a).trades++; P(b).trades++;
            S.traded = true;
        }

        void NoteBox(int from, int to, Item k)
        {
            if (k == Item.None) Note(from, Deed.EmptyBox, to);
            else if (Junk(k)) Note(from, Deed.JunkBox, to, k);
        }

        /// <summary>A bot says yes most of the time and likes to send rubbish. Without anything to send it says no. Returns false for no.</summary>
        public bool BotTrade(int bot, out Item box)
        {
            box = Item.None;
            if (Chance() < .2) return false;
            // A gun without a bullet, or a bullet without a gun, is worth nothing to its owner. A bot keeps the pair.
            bool armed = P(bot).Has(Item.Gun) && P(bot).Has(Item.Bullet);
            var bag = P(bot).Bag().Where(k => !armed || (k != Item.Gun && k != Item.Bullet)).ToList();
            if (bag.Count == 0) return false;
            var junk = bag.Where(Junk).ToList();
            box = junk.Count > 0 && Chance() < .6 + P(bot).greed * .4 ? Pick(junk) : Pick(bag);
            return true;
        }

        // ---- The night

        /// <summary>End of the lap: first the raft theft, then the camp banks the day. Thieves who get away are home. When they are more than half of the fruits, the game ends. Otherwise the others play on and can build again.</summary>
        public void EndLap()
        {
            var t = S.today; int n = Seats, living = Living.Count;
            if (t.steal.Count > 0)
            {
                foreach (int i in t.steal) Note(i, Deed.TriedRaft);
                t.needed = n;
                t.stolen = t.watch.Count == 0 && t.steal.Count == n; t.caught = !t.stolen;
                if (t.watch.Count > 0) Seize(t.steal);
                if (t.stolen) foreach (int i in t.steal) { P(i).gone = true; P(i).fate = Fate.Stole; }
                // The raft is away with its thieves. Too many thieves fight over it and break a seat.
                if (t.stolen) S.wood -= n * Balance.SeatWood;
                else if (t.watch.Count == 0 && t.steal.Count > n) S.wood = Math.Max(0, S.wood - Balance.SeatWood);
                if (t.stolen && t.steal.Count * 2 > living) { S.outcome = Outcome.Stolen; return; }
            }
            S.food += t.fish.got; S.water += t.water.got; S.wood += t.wood.got;
        }

        /// <summary>Somebody watched the raft and caught these thieves. All their hidden food and water goes to the camp.</summary>
        void Seize(List<int> thieves)
        {
            foreach (int i in thieves) { var p = P(i); S.today.seizedFood += p.food; S.today.seizedWater += p.water; p.food = p.water = 0; }
            S.food += S.today.seizedFood; S.water += S.today.seizedWater;
        }

        /// <summary>
        /// Dinner on a normal night, the raft on the last one. Returns true when the players have to share or betray.
        /// Otherwise the game is over, or the next day has begun.
        /// </summary>
        public bool Night()
        {
            if (Living.Count == 0) { S.outcome = S.players.Any(p => p.gone) ? Outcome.Storm : Outcome.Nobody; return false; }
            if (LastDay) return Board();
            while (S.meals.Count > 0)
            {
                // A fruit that ate its own ration needs nothing from the camp.
                var need = S.meals[0]; int n = S.vote.need == need ? Candidates.Count : Living.Count, have = need == Need.Food ? S.food : S.water;
                if (have < n) { if (S.vote.need != need) S.vote = new Ballot { need = need }; return true; }
                Take(need, n);
                S.vote = new Ballot();
                S.meals.RemoveAt(0);
            }
            var l = Living;
            if (l.Count > 0 && Seats >= l.Count && Fits(l)) { Sail(Outcome.All); return false; }
            BeginDay();
            return false;
        }

        void Take(Need need, int n) { if (need == Need.Food) S.food -= n; else S.water -= n; }
        void EndMeal() { if (S.meals[0] == Need.Food) S.food = 0; else S.water = 0; S.meals.RemoveAt(0); S.vote = new Ballot(); }

        /// <summary>A place on the raft costs 1 seat, 1 food and 1 water. Hidden rations count for their owner.</summary>
        bool Fits(List<int> l)
        {
            return l.Count(i => !P(i).items.Contains(Item.Jacket)) <= Seats && l.Count(i => P(i).food == 0) <= S.food && l.Count(i => P(i).water == 0) <= S.water;
        }

        void Sail(Outcome o)
        {
            foreach (int i in Living) { P(i).gone = true; P(i).fate = Fate.Sailed; }
            S.outcome = o;
        }

        void Leave(int i)
        {
            if (P(i).items.Contains(Item.Jacket)) { P(i).gone = true; P(i).fate = Fate.Floated; }
            else { P(i).alive = false; P(i).fate = Fate.Left; }
        }

        bool Board()
        {
            if (Seats == 0 || S.food == 0 || S.water == 0)
                foreach (int i in Living)
                    if (P(i).items.Contains(Item.Jacket) || Seats == 0 || (S.food == 0 && P(i).food == 0) || (S.water == 0 && P(i).water == 0)) Leave(i);
            var l = Living;
            if (l.Count == 0) { S.outcome = S.players.Any(p => p.gone) ? Outcome.Storm : Outcome.Nobody; return false; }
            if (Fits(l)) { Sail(Outcome.Storm); return false; }
            S.vote = new Ballot { need = Need.Raft };
            return true;
        }

        /// <summary>This fruit was betrayed. A hidden ration saves it, and then Night asks again while something is missing.</summary>
        Verdict Condemn(int i)
        {
            var p = P(i); var need = S.vote.need;
            var v = S.verdict = new Verdict { who = i, need = need };
            var ration = need == Need.Food ? Item.Food : Item.Water;
            if (p.Has(ration))
            {
                p.Remove(ration);
                S.vote.safe.Add(i);
                v.result = Result.Saved;
                if (Candidates.Count == 0) EndMeal();
                return v;
            }
            p.alive = false;
            p.fate = need == Need.Food ? Fate.Salad : Fate.Juice;
            v.result = need == Need.Food ? Result.Salad : Result.Juice;
            EndMeal();
            // The camp empties the bag. Rations and planks are useful, the rest is lost.
            v.bag = p.Bag();
            Inherit(v.bag);
            p.food = p.water = 0; p.items.Clear();
            return v;
        }

        // ---- Bots, for practice games and for the tests

        public void BotTurn()
        {
            Wash();
            int i = Current; var p = P(i); double wild = p.greed * Math.Min(1, S.day / 5.0);
            foreach (var k in p.items.ToList())
            {
                if (!p.items.Contains(k) || !CanUse(i, k) || Chance() < (k == Item.Gun ? 1 - wild * .6 : .5)) continue;
                Use(i, k, Aims(k) ? Pick(Living.Where(x => x != i).ToList()) : -1);
            }
            if (Suspicious(i) && Chance() < (Few ? .4 : .15)) { Start(Job.Watch); Finish(false); return; }
            if (CanSteal && Chance() < wild * .22) { Start(Job.Steal); Finish(false); return; }
            var t = S.today; int n = Living.Count;
            var w = new[]
            {
                .5 + Math.Max(0, n * 1.6 - S.food - t.fish.who * 1.67),
                S.rain * (.3 + Math.Max(0, n * 1.6 - S.water - t.water.who * S.rain)) / 1.6,
                2.2 + Math.Max(0, n - Seats) * .5,
                1.4 + wild * 2
            };
            double r = Chance() * w.Sum(); int job = 0;
            while (job < 3 && (r -= w[job]) > 0) job++;
            Start(Job.Fish + job);
            if (S.haul.job == Job.Water) Fill(2 + random.Next(2));
            if (S.haul.job == Job.Wood) for (int k = 1 + random.Next(2); k > 0 && CanCarryMore; k--) Deeper();
            Finish(Chance() < wild * .7);
        }
    }
}
