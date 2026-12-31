namespace StrandBerry
{
    /// <summary>Every tuning number of the game.</summary>
    public static class Balance
    {
        public const int Fruits = 8, MinPlayers = 2, PracticePlayers = 4;
        /// <summary>With this many fruits left or fewer, one seat is enough to steal the raft, and any tie in the pact is a fight.</summary>
        public const int FewPlayers = 3;
        public const int SeatWood = 7, PlankWood = 3, TinFood = 2, BottleWater = 2;
        /// <summary>Food in the camp at the start, and the same for water, by the number of players from 2 to 8. Simulated games gave every size about the same chance to get home.</summary>
        static readonly int[] start = { 4, 6, 8, 10, 12, 13, 15 };
        public static int Start(int players) { return start[players - MinPlayers]; }
        /// <summary>The raft cannot be stolen before this day.</summary>
        public const int StealFromDay = 3;
        /// <summary>Hidden food, and as much hidden water, that each thief needs when few fruits are left.</summary>
        public const int Pack = 2;
        public const int StormMin = 5, StormMax = 7;
        /// <summary>Seconds for one turn. The first day has no timer.</summary>
        public const int TurnSeconds = 15, TimerFromDay = 2;
        /// <summary>One entry is picked at random: food from a fishing trip, and the rain of the day from 0 (dry) to 3 (heavy).</summary>
        public static readonly int[] Fish = { 1, 2, 3, 3, 3, 4 }, Rain = { 0, 1, 1, 2, 2, 3 };
        /// <summary>The first extra log has a chance of 1 in 6 for a snake, the next one 1 in 5, and so on. Nobody can carry more than MostLogs.</summary>
        public const int SnakeOdds = 6, MostLogs = 5;
        /// <summary>Food for the small, middle and big fish in the fishing game. A touch at the edge or a miss brings a tiny one.</summary>
        public static readonly int[] FishSizes = { 2, 3, 4 };
        public const int TinyFish = 1;
        /// <summary>The bucket has 4 marks. The rain of the day sets their water: 0 0 1 2 when dry, 0 1 2 3, 1 2 3 4, and 2 3 4 5 in heavy rain.</summary>
        public const int Marks = 4;
        public static int Water(int mark, int rain) { return System.Math.Max(0, mark - 2 + rain); }
        /// <summary>Height of the top mark as a part of the bucket. The marks below share the rest.</summary>
        const float TopMark = .08f;
        /// <summary>Upper edge of a mark, from 0 to 1.</summary>
        public static float Mark(int k) { return k >= Marks ? 1 : (1 - TopMark) * k / (Marks - 1); }
        /// <summary>Crates to choose from at the wreck. The ones that stay closed go back.</summary>
        public const int Crates = 3;

        /// <summary>What the sea washes up for a fruit at the start of its turn, and how often. No weapons, and life jackets are rare.</summary>
        public static readonly (Item item, int count)[] Beach =
        {
            (Item.Tin, 3), (Item.Bottle, 3), (Item.Planks, 2), (Item.Crab, 3), (Item.Spy, 3), (Item.Hook, 3), (Item.Baro, 2), (Item.Jacket, 1),
            (Item.Pan, 2), (Item.Keys, 2), (Item.Ticket, 2), (Item.Brush, 2), (Item.Pants, 2)
        };

        /// <summary>How often each item is in the wreck. Guns, bullets and bats come only from here.</summary>
        public static readonly (Item item, int count)[] Deck =
        {
            (Item.Tin, 3), (Item.Bottle, 3), (Item.Planks, 3), (Item.Crab, 3), (Item.Spy, 3), (Item.Hook, 3), (Item.Baro, 2), (Item.Jacket, 2),
            (Item.Bat, 5), (Item.Gun, 7), (Item.Bullet, 9), (Item.Pan, 4), (Item.Keys, 2), (Item.Ticket, 2), (Item.Brush, 2), (Item.Pants, 2)
        };
    }
}
