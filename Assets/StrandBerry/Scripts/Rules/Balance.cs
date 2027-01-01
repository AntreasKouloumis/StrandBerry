namespace StrandBerry
{
    /// <summary>Every tuning number of the game.</summary>
    public static class Balance
    {
        public const int Fruits = 8, MinPlayers = 2, PracticePlayers = 4;
        /// <summary>With this many fruits left or fewer, one seat is enough to steal the raft, and any tie in the pact is a fight.</summary>
        public const int FewPlayers = 3;
        public const int SeatWood = 7, PlankWood = 3, TinFood = 1, BottleWater = 1;
        /// <summary>Food in the camp at the start, and the same for water, by the number of players from 2 to 8. It lasts for about 2 days, so nobody has to die before the game has begun. Simulated games gave every size about the same chance to get home.</summary>
        static readonly int[] start = { 4, 6, 8, 9, 10, 12, 13 };
        public static int Start(int players) { return start[players - MinPlayers]; }
        /// <summary>Logs that lie at the raft from the start. A small camp catches less and has fewer turns to make up for a bad one, so it gets a head start.</summary>
        public static int StartWood(int players) { return players <= SmallCamp ? 4 : 0; }
        /// <summary>The raft cannot be stolen before this day.</summary>
        public const int StealFromDay = 3;
        /// <summary>Hidden food, and as much hidden water, that each raft thief needs for the trip.</summary>
        public const int Pack = 2;
        public const int StormMin = 5, StormMax = 7;
        /// <summary>Seconds for one turn. The first day has no timer.</summary>
        public const int TurnSeconds = 15, TimerFromDay = 2;
        /// <summary>One entry is picked at random: food from a fishing trip, and the rain of a normal day from 0 (dry) to 2.</summary>
        public static readonly int[] Fish = { 1, 2, 3, 3, 3, 4 }, Rain = { 0, 0, 1, 1, 1, 2 };
        /// <summary>The heaviest rain, on the day of the storm only.</summary>
        public const int StormRain = 3;
        /// <summary>The most life jackets that the players can hold at the same time, so most of them always need the raft.</summary>
        public static int Jackets(int players) { return players < 6 ? 1 : 2; }
        /// <summary>The first extra log has a chance of 1 in 6 for a snake, the next one 1 in 5, and so on. Nobody can carry more than MostLogs.</summary>
        public const int SnakeOdds = 6, MostLogs = 5;
        /// <summary>In a game that began with this many players or fewer, a trip brings 1 less, because each catch feeds fewer mouths.</summary>
        public const int SmallCamp = 3;
        static readonly int[] fishSizes = { 2, 3, 4 }, smallFishSizes = { 1, 2, 3 };
        /// <summary>Food for the small, middle and big fish in the fishing game. A touch at the edge or a miss brings a tiny one.</summary>
        public static int[] FishSizes(int players) { return players <= SmallCamp ? smallFishSizes : fishSizes; }
        public const int TinyFish = 1;
        /// <summary>The bucket has 4 marks, and the rain of the day sets the water of each. Only the top mark brings the most, because it is the hardest to hit.</summary>
        public const int Marks = 4;
        static readonly int[][] water = { new[] { 0, 0, 1, 2 }, new[] { 0, 1, 2, 3 }, new[] { 1, 2, 3, 4 }, new[] { 2, 3, 3, 4 } }, smallWater = { new[] { 0, 0, 1, 2 }, new[] { 0, 1, 2, 3 }, new[] { 1, 2, 2, 3 }, new[] { 2, 2, 2, 3 } };
        public static int Water(int mark, int rain, int players) { return (players <= SmallCamp ? smallWater : water)[rain][mark - 1]; }
        /// <summary>Only a haul of this size or more leaves something to hide.</summary>
        public const int HideFrom = 2;
        /// <summary>Height of the top mark as a part of the bucket. The marks below share the rest.</summary>
        const float TopMark = .08f;
        /// <summary>Upper edge of a mark, from 0 to 1.</summary>
        public static float Mark(int k) { return k >= Marks ? 1 : (1 - TopMark) * k / (Marks - 1); }
        /// <summary>Crates to choose from at the wreck. The ones that stay closed go back.</summary>
        public const int Crates = 3;

        /// <summary>What the sea washes up for a fruit at the start of its turn, and how often. No weapons, and life jackets are rare.</summary>
        public static readonly (Item item, int count)[] Beach =
        {
            (Item.Tin, 6), (Item.Bottle, 6), (Item.Planks, 4), (Item.Crab, 6), (Item.Spy, 6), (Item.Hook, 6), (Item.Baro, 4), (Item.Jacket, 1),
            (Item.Pan, 4), (Item.Keys, 4), (Item.Ticket, 4), (Item.Brush, 4), (Item.Pants, 4)
        };

        /// <summary>How often each item is in the wreck. Guns, bullets and bats come only from here.</summary>
        public static readonly (Item item, int count)[] Deck =
        {
            (Item.Tin, 3), (Item.Bottle, 3), (Item.Planks, 3), (Item.Crab, 3), (Item.Spy, 3), (Item.Hook, 3), (Item.Baro, 2), (Item.Jacket, 2),
            (Item.Bat, 5), (Item.Gun, 7), (Item.Bullet, 9), (Item.Pan, 4), (Item.Keys, 2), (Item.Ticket, 2), (Item.Brush, 2), (Item.Pants, 2)
        };
    }
}
