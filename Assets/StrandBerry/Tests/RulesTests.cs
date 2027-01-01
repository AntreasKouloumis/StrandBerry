using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace StrandBerry
{
    public sealed class RulesTests
    {
        static Match New(int players = 5, int seed = 1) { return Match.New(Enumerable.Range(0, players).ToList(), false, new Random(seed)); }

        /// <summary>Share, betray, wait or push, with random choices.</summary>
        static void Decide(Match m, Random r)
        {
            var c = m.S.vote.need == Need.Raft ? m.Living : m.Candidates;
            m.Settle(c, c.Select(i => { int x = c[r.Next(c.Count)]; return x == i && m.S.vote.need != Need.Raft ? Match.Share : x; }).ToList());
        }

        /// <summary>A small camp in the evening, with bags and stores empty but for the numbers here.</summary>
        static Match Evening(int players, int food, int water)
        {
            var m = New(players); Empty(m);
            m.S.storm = 7; m.S.food = food; m.S.water = water;
            return m;
        }

        static void Empty(Match m) { foreach (var p in m.S.players) { p.items.Clear(); p.food = p.water = 0; } }

        /// <summary>One fruit betrays another, everybody else shares.</summary>
        static PactResult Betray(Match m, int by, int whom) { var c = m.Candidates; return m.Settle(c, c.Select(i => i == by ? whom : Match.Share).ToList()); }
        static PactResult AllShare(Match m) { var c = m.S.vote.need == Need.Raft ? m.Living : m.Candidates; return m.Settle(c, c.Select(i => Match.Share).ToList()); }

        [Test]
        public void EveryTurnBringsOneThingToAnEmptyBag()
        {
            for (int seed = 0; seed < 300; seed++)
            {
                var m = New(2 + seed % 7, seed);
                Assert.IsTrue(m.S.players.All(p => p.Bag().Count == 0), "nobody starts with anything");
                int a = m.Current; var k = m.Wash();
                Assert.IsFalse(Match.Weapon(k));
                int size = m.P(a).Bag().Count;
                Assert.AreEqual(1, size);
                Assert.AreEqual(k, m.Wash()); Assert.AreEqual(size, m.P(a).Bag().Count, "only once in a turn");
                m.Start(Job.Fish); m.Bank(false); m.EndTurn();
                Assert.AreEqual(Item.None, m.S.washed, "the next fruit gets its own");
            }
        }

        [Test]
        public void FiveLogsAreTheMost()
        {
            int full = 0;
            for (int seed = 0; seed < 300; seed++)
            {
                var m = New(4, seed); m.Start(Job.Wood);
                while (m.CanCarryMore) m.Deeper();
                Assert.LessOrEqual(m.S.haul.n, 5);
                if (!m.S.haul.bitten) { Assert.AreEqual(5, m.S.haul.n); full++; }
            }
            Assert.Greater(full, 0);
        }

        static void Bite(Match m) { m.Start(Job.Wood); m.S.haul.n = 1; m.S.haul.bitten = true; m.Finish(false); }

        [Test]
        public void ASnakeBiteKillsAHungryFruitAtOnce()
        {
            var m = Evening(4, 9, 9); int a = m.Current;
            m.P(a).hungry = m.S.day - 1; m.P(a).food = 2;
            Bite(m);
            Assert.IsFalse(m.P(a).alive);
            Assert.AreEqual(Fate.Snake, m.P(a).fate);
            Assert.AreEqual(11, m.S.food, "the camp gets the bag");
            Assert.AreNotEqual(a, m.Current, "the next turn begins");
        }

        [TestCase(0, false)]
        [TestCase(1, false)]
        [TestCase(2, true)]
        public void AHungryNightKillsABittenFruit(int daysLater, bool lives)
        {
            var m = Evening(4, 99, 99); int a = m.Current;
            Bite(m);
            Assert.IsTrue(m.P(a).alive && m.Sick(a));
            for (int d = 0; d < daysLater; d++) Assert.IsFalse(m.Night());
            m.S.water = 1;
            Assert.IsTrue(m.Night());
            var r = AllShare(m);
            Assert.AreEqual(lives, m.P(a).alive);
            Assert.AreEqual(!lives, r.starved.Contains(a));
            if (!lives) Assert.AreEqual(Fate.Snake, m.P(a).fate);
        }

        [TestCase(2)]
        [TestCase(5)]
        [TestCase(8)]
        public void OneGoodTripNeverFeedsTheCampForTheWholeGame(int players)
        {
            var m = New(players); m.S.storm = 99;
            Assert.AreEqual(0, m.Seats, "the first logs are not a seat yet");
            // Dinners up to the earliest storm, and one ration each for the raft.
            int needed = players * Balance.StormMin, best = 0;
            for (int day = 0; day < 40; day++) { m.BeginDay(); best = Math.Max(best, m.Water(Balance.Marks)); }
            Assert.AreEqual(players <= Balance.SmallCamp ? 3 : 4, best);
            Assert.AreEqual(best, m.Fishes.Max());
            Assert.Less(Balance.Start(players) + best + Balance.BottleWater, needed);
            Assert.Less(Balance.Start(players) + m.Fishes.Max() + Balance.TinFood, needed);
        }

        [TestCase(2, 1)]
        [TestCase(5, 1)]
        [TestCase(6, 2)]
        [TestCase(8, 2)]
        public void MostFruitsNeedTheRaftBecauseLifeJacketsAreFew(int players, int most)
        {
            int seen = 0;
            for (int seed = 0; seed < 60; seed++)
            {
                var m = New(players, seed); m.S.storm = 99;
                for (int turn = 0; turn < 100; turn++)
                {
                    if (m.LapDone) m.BeginDay();
                    m.Wash(); m.Start(Job.Wreck);
                    int held = m.S.players.Sum(p => p.items.Count(k => k == Item.Jacket));
                    Assert.LessOrEqual(held + m.S.haul.crates.Count(k => k == Item.Jacket), most);
                    m.OpenCrate(turn % Balance.Crates); m.Finish(false);
                    seen = Math.Max(seen, held);
                }
            }
            Assert.AreEqual(most, seen);
        }

        [Test]
        public void ATinAndABottleAreOneRationEach()
        {
            var m = Evening(3, 9, 9); int i = m.Current;
            m.Start(Job.Wreck); m.S.haul.crates[0] = Item.Bottle; m.OpenCrate(0); m.Finish(false);
            Assert.AreEqual(1, m.P(i).water);
            i = m.Current;
            m.Start(Job.Wreck); m.S.haul.crates[0] = Item.Tin; m.OpenCrate(0); m.Finish(false);
            Assert.AreEqual(1, m.P(i).food);
        }

        [Test]
        public void ACrabTakesOneDayAndTheMorningTellsWho()
        {
            var m = Evening(4, 99, 99); int by = m.Current, to = (by + 1) % 4;
            Assert.IsEmpty(m.S.pinched);
            m.P(by).items.Add(Item.Crab);
            m.Use(by, Item.Crab, to);
            Assert.IsFalse(m.P(by).items.Contains(Item.Crab));
            Assert.IsFalse(m.Night());
            CollectionAssert.AreEqual(new[] { to }, m.S.pinched);
            CollectionAssert.DoesNotContain(m.S.order, to);
            Assert.IsFalse(m.Night());
            Assert.IsEmpty(m.S.pinched);
            CollectionAssert.Contains(m.S.order, to);
        }

        [TestCase(1, PactEnd.Betrayed)]
        [TestCase(2, PactEnd.Betrayed)]
        [TestCase(3, PactEnd.Fight)]
        [TestCase(5, PactEnd.Fight)]
        [TestCase(0, PactEnd.Shared)]
        public void MoreThanHalfOfABigCampIsAFight(int traitors, PactEnd end)
        {
            var m = Evening(5, 9, 4);
            Assert.IsTrue(m.Night());
            var r = m.Settle(m.Candidates, Enumerable.Range(0, 5).Select(i => i < traitors ? (i + 1) % 5 : Match.Share).ToList());
            Assert.AreEqual(end, r.end);
            Assert.AreEqual(end == PactEnd.Betrayed ? 4 : 5, m.Living.Count);
            Assert.AreEqual(end == PactEnd.Fight ? 0 : 9, m.S.food);
            Assert.AreEqual(end == PactEnd.Betrayed ? 0 : 5, r.hungry.Count);
        }

        [Test]
        public void WeaponsComeOnlyFromTheWreck()
        {
            for (int seed = 0; seed < 300; seed++)
            {
                var m = New(4 + seed % 5, seed);
                Assert.IsFalse(m.S.players.Any(p => p.items.Any(Match.Weapon)), "nobody starts armed");
                foreach (var d in Balance.Deck.Where(d => Match.Weapon(d.item))) Assert.AreEqual(d.count, m.S.deck.Count(k => k == d.item));
            }
        }

        [Test]
        public void AFoundGunIsEmptyAndABulletMakesItWork()
        {
            var m = New(); Empty(m);
            int a = m.Current, b = m.S.order[1];
            m.Start(Job.Wreck); m.S.haul.crates[1] = Item.Gun; m.OpenCrate(1); m.Finish(false);
            Assert.IsTrue(m.P(a).Has(Item.Gun));
            Assert.IsFalse(m.P(a).Has(Item.Bullet));
            Assert.IsFalse(m.CanUse(a, Item.Gun), "no shot without a bullet");
            m.P(b).items.Add(Item.Bullet);
            m.Trade(b, a, Item.Bullet, Item.None);
            Assert.IsTrue(m.CanUse(a, Item.Gun), "the bullet came through a trade");
        }

        [Test]
        public void EveryItemCanBeFoundInTheWreckAndClosedCratesGoBack()
        {
            var found = new HashSet<Item>();
            for (int seed = 0; seed < 300; seed++)
            {
                var m = New(5, seed); int before = m.S.deck.Count;
                m.Start(Job.Wreck);
                Assert.AreEqual(Balance.Crates, m.S.haul.crates.Count);
                Assert.AreEqual(Balance.Crates - 1, m.OpenCrate(seed % Balance.Crates).Count);
                found.Add(m.S.haul.item);
                m.Finish(false);
                Assert.AreEqual(before - 1, m.S.deck.Count);
            }
            CollectionAssert.AreEquivalent(Balance.Deck.Select(d => d.item), found);
        }

        [Test]
        public void ABotNeverSendsAnEmptyBox()
        {
            for (int seed = 0; seed < 300; seed++)
            {
                var m = New(5, seed); m.P(1).greed = seed % 10 / 10f;
                if (m.BotTrade(1, out var box)) Assert.IsTrue(box != Item.None && m.P(1).Has(box));
                m.P(1).items.Clear(); m.P(1).food = m.P(1).water = 0;
                Assert.IsFalse(m.BotTrade(1, out box), "nothing to send");
            }
        }

        [Test]
        public void AFindCanBeTradedInTheSameTurn()
        {
            var m = New(); Empty(m);
            int a = m.Current, b = m.S.order[1];
            m.Start(Job.Wreck); m.S.haul.crates[0] = Item.Keys; m.OpenCrate(0); m.Bank(false);
            Assert.AreEqual(a, m.Current, "the turn goes on");
            m.Trade(a, b, Item.Keys, Item.None);
            Assert.IsTrue(m.P(b).Has(Item.Keys));
            m.EndTurn();
            Assert.AreEqual(b, m.Current);
            Assert.IsFalse(m.S.traded);
        }

        [Test]
        public void TheSmallGamesSetTheHaul()
        {
            var m = New(); m.S.rain = 2;
            m.Start(Job.Fish); m.Catch(-1); Assert.AreEqual(1, m.S.haul.n, "a miss still brings a tiny fish"); m.Catch(2, true); Assert.AreEqual(1, m.S.haul.n);
            for (int k = 0; k < 3; k++) { m.Catch(k); Assert.AreEqual(2 + k, m.S.haul.n, "small 2, middle 3, big 4"); }
            m.Start(Job.Water);
            int[][] marks = { new[] { 0, 0, 1, 2 }, new[] { 0, 1, 2, 3 }, new[] { 1, 2, 3, 4 }, new[] { 2, 3, 3, 4 } };
            for (int rain = 0; rain < 4; rain++)
            {
                m.S.rain = rain;
                for (int k = 1; k <= 4; k++) { m.Fill(k); Assert.AreEqual(marks[rain][k - 1], m.S.haul.n); }
                m.Fill(0); Assert.AreEqual(marks[rain][0], m.S.haul.n, "a spill is worth the lowest mark");
            }
            for (int k = 1; k < 4; k++) Assert.Less(Balance.Mark(4) - Balance.Mark(3), Balance.Mark(k) - Balance.Mark(k - 1), "the top mark is the hardest");
            m = New(3); m.Start(Job.Fish);
            for (int k = 0; k < 3; k++) { m.Catch(k); Assert.AreEqual(1 + k, m.S.haul.n, "1 less in a small camp"); }
            for (int rain = 0; rain < 4; rain++) { m.S.rain = rain; Assert.Less(m.Water(3), m.Water(4), "the top mark is worth the risk"); Assert.LessOrEqual(m.Water(4), 3); }
        }

        [Test]
        public void EveryPlayerGetsOneAwardAndTheWinnerGotHome()
        {
            for (int seed = 0; seed < 300; seed++)
            {
                var r = new Random(seed); var m = New(2 + seed % 7, seed);
                while (m.S.outcome == Outcome.None)
                {
                    while (!m.LapDone) m.BotTurn();
                    if (m.S.meals.Count == 2 && m.S.vote.need == Need.None) m.EndLap();
                    while (m.S.outcome == Outcome.None && m.Night()) Decide(m, r);
                }
                var a = Awards.For(m.S).Select(x => x.award).Where(x => x != Award.Company).ToList();
                Assert.AreEqual(m.S.players.Count, Awards.For(m.S).Count);
                Assert.AreEqual(a.Count, a.Distinct().Count(), "no award twice");
                int w = Awards.Winner(m.S);
                Assert.AreEqual(m.S.players.Any(p => p.gone), w >= 0);
                if (w >= 0) Assert.IsTrue(m.P(w).gone);
            }
        }

        [Test]
        public void AShotLandsAtOnceAndHandsOverTheBag()
        {
            var m = New(); Empty(m);
            int a = m.Current, b = m.S.order[1];
            m.P(a).items.AddRange(new[] { Item.Gun, Item.Bullet }); m.P(b).food = 2; m.P(b).items.Add(Item.Planks);
            Assert.IsTrue(m.CanUse(a, Item.Gun), "the gun works on day 1");
            m.Use(a, Item.Gun, b);
            Assert.IsFalse(m.P(b).alive);
            Assert.AreEqual(2, m.P(a).food);
            Assert.IsTrue(m.P(a).Has(Item.Planks));
            Assert.IsFalse(m.S.order.Contains(b), "a dead fruit has no turn");
            Assert.IsFalse(m.CanUse(a, Item.Gun), "no bullet left");
        }

        [Test]
        public void AFryingPanStopsOneBullet()
        {
            var m = New(); Empty(m);
            int a = m.Current, b = m.S.order[1];
            m.P(a).items.AddRange(new[] { Item.Gun, Item.Bullet }); m.P(b).items.Add(Item.Pan);
            m.Use(a, Item.Gun, b);
            Assert.IsTrue(m.P(b).alive && m.S.today.shots[0].pan);
            Assert.IsFalse(m.P(b).Has(Item.Pan));
        }

        [Test]
        public void ATradeSwapsTheBoxes()
        {
            var m = New(); Empty(m);
            m.P(0).food = 1; m.P(1).items.Add(Item.Brush);
            m.Trade(0, 1, Item.Food, Item.Brush);
            Assert.IsTrue(m.P(0).Has(Item.Brush) && m.P(1).Has(Item.Food) && m.S.traded);
            Assert.AreEqual(0, m.P(0).food);
            m.Trade(0, 1, Item.None, Item.Food);
            Assert.AreEqual(1, m.P(0).food);
        }

        // Players, seats, thieves, whether they get away, and whether the game ends.
        [TestCase(5, 3, 2, false, false)]
        [TestCase(5, 3, 4, false, false)]
        [TestCase(5, 3, 3, true, true)]
        [TestCase(5, 1, 1, true, false)]
        [TestCase(5, 2, 2, true, false)]
        [TestCase(4, 2, 2, true, false)]
        [TestCase(3, 2, 2, true, true)]
        [TestCase(8, 5, 5, true, true)]
        public void OnlyAMajorityOfThievesEndsTheGame(int players, int seats, int thieves, bool away, bool ends)
        {
            var m = New(players); Empty(m); int wood = m.S.wood = seats * Balance.SeatWood + 2; m.S.storm = 7;
            foreach (var p in m.S.players) p.food = p.water = Balance.Pack;
            Assert.IsFalse(m.CanSteal, "not before day 3");
            m.S.day = 3;
            var who = m.S.order.Take(thieves).ToList();
            for (int k = 0; k < players; k++) { Assert.IsTrue(m.CanSteal); m.Start(k < thieves ? Job.Steal : Job.Wood); m.S.haul.n = k < thieves ? 0 : 1; m.Finish(false); }
            m.EndLap();
            Assert.AreEqual(ends ? Outcome.Stolen : Outcome.None, m.S.outcome);
            Assert.AreEqual(away, m.S.today.stolen); Assert.AreEqual(!away, m.S.today.caught);
            Assert.AreEqual(away, who.All(i => m.P(i).gone && m.P(i).fate == Fate.Stole));
            Assert.AreEqual(away ? players - thieves : players, m.Living.Count);
            if (ends) return;
            Assert.AreEqual((away ? 2 : thieves > seats ? wood - Balance.SeatWood : wood) + players - thieves, m.S.wood, "the thieves take the seats, and the spare logs stay");
        }

        [Test]
        public void HiddenFoodSavesItsOwner()
        {
            var m = New(); Empty(m);
            m.S.storm = 7; m.S.food = 0; m.S.water = 20; m.P(2).food = 1;
            Assert.IsTrue(m.Night());
            Assert.AreEqual(Need.Food, m.S.vote.need);
            Assert.AreEqual(Result.Saved, Betray(m, 0, 2).verdict.result);
            Assert.IsFalse(m.Candidates.Contains(2));
            Assert.IsTrue(m.Night(), "the others choose again");
            Assert.IsFalse(m.Candidates.Contains(2), "and the saved fruit stays safe");
            Assert.AreEqual(Result.Salad, Betray(m, 1, 0).verdict.result);
            Assert.IsFalse(m.Night());
            Assert.AreEqual(2, m.S.day);
        }

        [Test]
        public void EveryoneSailsWithSeatsFoodAndWater()
        {
            var m = New(); Empty(m);
            m.S.storm = 7; m.S.wood = 35; m.S.food = m.S.water = 10;
            Assert.IsFalse(m.Night());
            Assert.AreEqual(Outcome.All, m.S.outcome);
        }

        [Test]
        public void TheStormTakesWhoDoesNotFit()
        {
            var m = New(); Empty(m);
            m.S.day = m.S.storm; m.S.wood = 21; m.S.food = m.S.water = 10; m.P(4).items.Add(Item.Jacket);
            Assert.IsTrue(m.Night());
            var r = AllShare(m);
            Assert.AreEqual(1, r.left.Count);
            Assert.AreEqual(Outcome.Storm, m.S.outcome);
            Assert.AreEqual(4, m.S.players.Count(p => p.gone));
        }

        [Test]
        public void SharingMeansHungerAndTheSecondNightKills()
        {
            var m = Evening(2, 9, 1);
            Assert.IsTrue(m.Night());
            var r = m.Settle(new[] { 0, 1 }, new[] { Match.Share, Match.Share });
            Assert.AreEqual(PactEnd.Shared, r.end);
            CollectionAssert.AreEqual(new[] { 0, 1 }, r.hungry);
            Assert.IsFalse(m.Night());
            Assert.AreEqual(2, m.S.day);
            Assert.AreEqual(2, m.Living.Count);
            m.S.water = 1; m.P(1).water = 1;
            Assert.IsTrue(m.Night());
            r = m.Settle(new[] { 0, 1 }, new[] { Match.Share, Match.Share });
            CollectionAssert.AreEqual(new[] { 0 }, r.starved);
            CollectionAssert.AreEqual(new[] { 1 }, r.ate, "a hidden ration saves");
            Assert.AreEqual(Fate.Starved, m.P(0).fate);
        }

        [Test]
        public void AFullNightEndsTheHunger()
        {
            var m = Evening(2, 9, 1);
            m.Night(); m.Settle(new[] { 0, 1 }, new[] { Match.Share, Match.Share }); m.Night();
            m.S.water = 2; Assert.IsFalse(m.Night());
            Assert.AreEqual(3, m.S.day);
            Assert.IsFalse(m.Starving(0));
        }

        [Test]
        public void OneBetrayalMakesDinner()
        {
            var m = Evening(2, 9, 1);
            m.Night();
            var r = m.Settle(new[] { 0, 1 }, new[] { Match.Share, 0 });
            Assert.AreEqual(PactEnd.Betrayed, r.end);
            Assert.AreEqual(Result.Juice, r.verdict.result);
            CollectionAssert.AreEqual(new[] { 1 }, m.Living);
            Assert.IsFalse(m.Night());
            Assert.AreEqual(2, m.S.day);
        }

        [TestCase(1, 0)]
        [TestCase(0, 1)]
        public void AHiddenRationBeatsTheBetrayal(int water, int hungry)
        {
            var m = Evening(2, 9, water); m.P(0).water = 1;
            m.Night();
            Assert.AreEqual(Result.Saved, m.Settle(new[] { 0, 1 }, new[] { Match.Share, 0 }).verdict.result);
            Assert.AreEqual(hungry == 1, m.Night(), "the traitor drinks what is left");
            if (hungry == 1) CollectionAssert.AreEqual(new[] { 1 }, m.Settle(m.Candidates, new[] { Match.Share }).hungry);
            m.Night();
            Assert.AreEqual(2, m.S.day);
            Assert.AreEqual(2, m.Living.Count);
        }

        [Test]
        public void AFightSpillsEverythingUnlessOneHasABat()
        {
            var m = Evening(2, 9, 1);
            m.Night();
            Assert.AreEqual(PactEnd.Fight, m.Settle(new[] { 0, 1 }, new[] { 1, 0 }).end);
            Assert.AreEqual(0, m.S.food + m.S.water);
            Assert.IsFalse(m.Night(), "there is no second meal to argue about");
            Assert.AreEqual(2, m.S.day);

            m = Evening(2, 9, 1); m.P(1).items.Add(Item.Bat);
            m.Night();
            Assert.AreEqual(0, m.Settle(new[] { 0, 1 }, new[] { 1, 0 }).target);
        }

        [Test]
        public void TwoOfThreeDecide()
        {
            var m = Evening(3, 9, 1);
            m.Night();
            Assert.AreEqual(2, m.Settle(new[] { 0, 1, 2 }, new[] { 2, 2, 0 }).target);
            Assert.AreEqual(2, m.Living.Count);
        }

        [TestCase(false, false, 1, 0)]
        [TestCase(true, false, 1, 0)]
        [TestCase(true, true, 0, 2)]
        public void OnlyOnePushGetsTheSeat(bool a, bool b, int home, int fell)
        {
            var m = Evening(2, 9, 9); m.S.day = m.S.storm; m.S.wood = Balance.SeatWood;
            Assert.IsTrue(m.Night());
            var r = m.Settle(new[] { 0, 1 }, new[] { a ? 0 : Match.Share, b ? 1 : Match.Share });
            Assert.AreEqual(home, r.sailed.Count);
            Assert.AreEqual(fell, r.fell.Count);
            if (a && !b) Assert.IsTrue(m.P(0).gone);
            Assert.AreEqual(home > 0 ? Outcome.Storm : Outcome.Nobody, m.S.outcome);
        }

        [Test]
        public void OneOfTwoCanSailOffWithRations()
        {
            var m = New(2); Empty(m);
            m.S.day = 3; m.S.wood = Balance.SeatWood;
            Assert.IsTrue(m.RaftTempts);
            Assert.IsFalse(m.CanSteal, "no rations for the trip");
            int a = m.Current; m.P(a).food = 2; m.P(a).water = 1;
            Assert.IsFalse(m.CanSteal, "1 water is not enough");
            Assert.IsFalse(m.Suspicious(1 - a));
            m.P(a).water = 2;
            Assert.IsTrue(m.CanSteal);
            Assert.IsTrue(m.Suspicious(1 - a), "the other one is warned");
            Assert.IsFalse(m.Suspicious(a), "nobody is warned about their own bag");
            m.S.storm = 7; m.S.food = m.S.water = 9;
            m.Start(Job.Steal); m.Finish(false); m.Start(Job.Fish); m.Finish(false); m.EndLap();
            Assert.IsTrue(m.P(a).gone && m.S.today.stolen && m.S.wood == 0);
            // The other one plays on alone, builds a new raft and gets home too.
            Assert.IsFalse(m.Night());
            Assert.AreEqual(Outcome.None, m.S.outcome); Assert.AreEqual(4, m.S.day); Assert.AreEqual(1, m.S.order.Count);
            m.Start(Job.Wood); m.S.haul.n = 5; m.Finish(false); m.S.wood += 2; m.EndLap();
            Assert.IsFalse(m.RaftTempts, "nobody is left to steal from");
            Assert.IsFalse(m.Night());
            Assert.AreEqual(Outcome.All, m.S.outcome);
            Assert.AreEqual(Fate.Sailed, m.P(1 - a).fate); Assert.AreEqual(Fate.Stole, m.P(a).fate);
            m.P(a).gaveWood = 99; Assert.AreEqual(1 - a, Awards.Winner(m.S), "a thief never beats an honest fruit to the crown");
        }

        [TestCase(1, 0)]
        [TestCase(2, 1)]
        public void ASmallHaulCannotBeHidden(int haul, int hidden)
        {
            var m = New(2); Empty(m); int a = m.Current;
            m.Start(Job.Fish); m.S.haul.n = haul;
            Assert.AreEqual(hidden == 1, m.CanHide);
            m.Finish(true);
            Assert.AreEqual(hidden, m.P(a).food);
            Assert.AreEqual(haul - hidden, m.S.today.fish.got);
        }

        [TestCase(2, true)]
        [TestCase(3, true)]
        [TestCase(3, false)]
        [TestCase(5, true)]
        [TestCase(8, false)]
        public void OneWatcherStopsTheThieves(int players, bool thievesFirst)
        {
            var m = New(players); Empty(m);
            int seats = (players + 1) / 2 - (players == 3 ? 1 : 0);
            m.S.storm = 7; m.S.day = 3; m.S.wood = seats * Balance.SeatWood; m.S.food = m.S.water = 9;
            var thieves = thievesFirst ? m.S.order.Take(seats).ToList() : m.S.order.Skip(players - seats).ToList();
            foreach (int i in thieves) { m.P(i).food = 3; m.P(i).water = 2; }
            bool watched = false;
            while (!m.LapDone)
            {
                bool thief = thieves.Contains(m.Current), watch = !thief && !watched;
                Assert.IsTrue(m.Suspicious(m.Current) || seats == 1 && thief);
                m.Start(thief ? Job.Steal : watch ? Job.Watch : Job.Fish); m.S.haul.n = thief || watch ? 0 : 1; m.Finish(false);
                watched |= watch;
            }
            m.EndLap();
            Assert.AreEqual(Outcome.None, m.S.outcome);
            Assert.IsTrue(m.S.today.caught && thieves.All(i => m.P(i).alive && !m.P(i).gone && m.P(i).food + m.P(i).water == 0));
            Assert.AreEqual(9 + 3 * seats + players - seats - 1, m.S.food);
            Assert.AreEqual(9 + 2 * seats, m.S.water);
            Assert.AreEqual(seats * Balance.SeatWood, m.S.wood, "the raft stays whole");
        }

        [Test]
        public void TheWarningNeedsEnoughPackedFruits()
        {
            var m = New(6); Empty(m); m.S.day = 3; m.S.wood = 2 * Balance.SeatWood;
            m.P(1).food = m.P(1).water = 2; Assert.IsFalse(m.Suspicious(0), "one thief cannot sail two seats");
            m.P(2).food = m.P(2).water = 2; Assert.IsTrue(m.Suspicious(0));
            m.S.wood = 6 * Balance.SeatWood; Assert.IsFalse(m.RaftTempts, "everybody fits");
            m.S.wood = 7; m.S.day = 2; Assert.IsFalse(m.RaftTempts, "not before day 3");
            m.S.day = 3; m.Start(Job.Watch); m.Cancel(); Assert.AreEqual(Job.None, m.S.haul.job);
        }

        [Test]
        public void RandomGamesAlwaysEnd()
        {
            var ends = new Dictionary<Outcome, int>();
            for (int seed = 0; seed < 4000; seed++)
            {
                var r = new Random(seed);
                var m = Match.New(Enumerable.Range(0, 2 + seed % 7).ToList(), false, r);
                int steps = 0;
                while (m.S.outcome == Outcome.None)
                {
                    Assert.Less(++steps, 500, "seed " + seed);
                    if (!m.LapDone)
                    {
                        int a = m.Current; var l = m.Living.Where(x => x != a).ToList();
                        if (l.Count > 0 && r.Next(3) == 0)
                        {
                            int b = l[r.Next(l.Count)]; Item box; var bag = m.P(a).Bag();
                            if (m.BotTrade(b, out box)) m.Trade(a, b, bag.Count > 0 ? bag[r.Next(bag.Count)] : Item.None, box);
                        }
                        m.BotTurn();
                        if (!m.LapDone) continue;
                    }
                    if (m.S.meals.Count == 2 && m.S.vote.need == Need.None) m.EndLap();
                    while (m.S.outcome == Outcome.None && m.Night()) Decide(m, r);
                    Assert.IsTrue(m.S.food >= 0 && m.S.water >= 0 && m.S.wood >= 0, "seed " + seed);
                    Assert.IsTrue(m.S.players.All(p => p.food >= 0 && p.water >= 0), "seed " + seed);
                    if (m.S.outcome == Outcome.None) Assert.Greater(m.S.order.Count + m.Living.Count, 0);
                }
                ends[m.S.outcome] = ends.TryGetValue(m.S.outcome, out int n) ? n + 1 : 1;
            }
            TestContext.WriteLine(string.Join(", ", ends.Select(e => e.Key + " " + e.Value)));
            // Bots do not plan a theft by the majority together. OnlyAMajorityOfThievesEndsTheGame covers that ending.
            foreach (var o in new[] { Outcome.All, Outcome.Storm, Outcome.Nobody }) Assert.IsTrue(ends.ContainsKey(o), o + " is possible");
        }
    }
}
