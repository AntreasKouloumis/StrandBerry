namespace StrandBerry
{
    /// <summary>Every tuning number of the game.</summary>
    public static class Balance
    {
        public const int Fruits = 8, MinPlayers = 4;
        public const int SeatWood = 6, PlankWood = 3, TinFood = 2, BottleWater = 2;
        /// <summary>Food and water in the camp at the start, for each player.</summary>
        public const int StartFood = 2, StartWater = 2;
        public const int StormMin = 5, StormMax = 7;
        public const int StartItems = 2;
        /// <summary>Seconds for one turn. The first day has no timer.</summary>
        public const int TurnSeconds = 15, TimerFromDay = 2;
        /// <summary>One entry is picked at random: food from a fishing trip, and water per trip today.</summary>
        public static readonly int[] Fish = { 1, 2, 2, 2, 3, 4 }, Rain = { 1, 1, 2, 2, 3, 3 };
        /// <summary>The first extra log has a chance of 1 in 6 for a snake, the next one 1 in 5, and so on.</summary>
        public const int SnakeOdds = 6;

        /// <summary>How often each item is in the wreck.</summary>
        public static readonly (Item item, int count)[] Deck =
        {
            (Item.Tin, 4), (Item.Bottle, 4), (Item.Planks, 4), (Item.Crab, 4), (Item.Spy, 3), (Item.Hook, 3), (Item.Baro, 2), (Item.Jacket, 2),
            (Item.Bat, 2), (Item.Gun, 2), (Item.Bullet, 2), (Item.Pan, 2), (Item.Keys, 1), (Item.Ticket, 1), (Item.Brush, 1), (Item.Pants, 1)
        };
    }
}
