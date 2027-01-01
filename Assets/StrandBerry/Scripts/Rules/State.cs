using System;
using System.Collections.Generic;

namespace StrandBerry
{
    /// <summary>Food and Water stand for one hidden ration. None is an empty box in a trade.</summary>
    public enum Item { None, Tin, Bottle, Planks, Crab, Spy, Hook, Baro, Jacket, Bat, Gun, Bullet, Pan, Keys, Ticket, Brush, Pants, Food, Water }
    public enum Job { None, Fish, Water, Wood, Wreck, Steal, Watch }
    public enum Need { None, Water, Food, Raft }
    public enum Outcome { None, All, Stolen, Storm, Nobody }
    public enum Fate { None, Juice, Salad, Jam, Left, Sailed, Floated, Stole, Starved, Snake }
    public enum Result { None, Juice, Salad, Saved }
    public enum Deed { HidFish, HidWater, Crab, Shot, Looked, StoleItem, TriedRaft, EmptyBox, JunkBox, Betrayed, Pushed }

    // Plain public fields, so Unity can save the whole game as JSON. Nothing in here is ever null.

    [Serializable]
    public class Player
    {
        public int fruit;
        public bool bot, alive = true, gone;
        public float greed;
        public int food, water, skip;
        /// <summary>The day of the last hungry night.</summary>
        public int hungry = -1;
        /// <summary>The day of the last snake bite.</summary>
        public int bitten = -1;
        // For the credits: what the camp got from this player, and how often the player did a thing.
        public int gaveFood, gaveWater, gaveWood, wrecks, trades, bites;
        public List<Item> items = new List<Item>();
        public Fate fate;

        /// <summary>Everything in the bag, rations included.</summary>
        public List<Item> Bag()
        {
            var b = new List<Item>();
            for (int k = 0; k < food; k++) b.Add(Item.Food);
            for (int k = 0; k < water; k++) b.Add(Item.Water);
            b.AddRange(items);
            return b;
        }

        public bool Has(Item k) { return k == Item.Food ? food > 0 : k == Item.Water ? water > 0 : items.Contains(k); }

        public void Add(Item k)
        {
            if (k == Item.Food) food++;
            else if (k == Item.Water) water++;
            else if (k != Item.None) items.Add(k);
        }

        public void Remove(Item k)
        {
            if (k == Item.Food) food--;
            else if (k == Item.Water) water--;
            else items.Remove(k);
        }
    }

    [Serializable] public class Shot { public int by, to; public bool pan; }
    [Serializable] public class Secret { public int who, target = -1, day; public Deed deed; public Item item; }
    [Serializable] public class Trip { public int who, got; }
    [Serializable] public class Haul { public Job job; public int n, risk; public bool bitten; public Item item; public List<Item> crates = new List<Item>(); }
    [Serializable] public class Ballot { public Need need; public List<int> safe = new List<int>(); }
    [Serializable] public class Verdict { public int who; public Result result; public Need need; public List<Item> bag = new List<Item>(); }

    [Serializable]
    public class Day
    {
        public Trip fish = new Trip(), water = new Trip(), wood = new Trip();
        public int wreck, needed, seizedFood, seizedWater;
        /// <summary>The thieves were caught, or they are away with the raft.</summary>
        public bool caught, stolen;
        public List<int> steal = new List<int>(), watch = new List<int>(), bitten = new List<int>(), crab = new List<int>();
        public List<Shot> shots = new List<Shot>();
    }

    [Serializable]
    public class State
    {
        public int day, storm, rain, food, water, wood, at;
        public List<Item> deck = new List<Item>();
        public List<Player> players = new List<Player>();
        public List<int> order = new List<int>();
        public List<Need> meals = new List<Need>();
        public List<Secret> secrets = new List<Secret>();
        public Day today = new Day();
        public Haul haul = new Haul();
        public Ballot vote = new Ballot();
        public Verdict verdict = new Verdict();
        public Outcome outcome;
        /// <summary>The current player already traded, and shots that were already announced.</summary>
        public bool traded;
        /// <summary>What the sea brought the current player this turn.</summary>
        public Item washed;
        public int heard;
        /// <summary>Who misses this day because of a crab. Empty again once everybody has seen it.</summary>
        public List<int> pinched = new List<int>();
    }
}
