using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace StrandBerry
{
    public sealed class RulesTests
    {
        static Match New(int players = 5, int seed = 1) { return Match.New(Enumerable.Range(0, players).ToList(), false, new Random(seed)); }

        /// <summary>The vote or the pact, with random choices.</summary>
        static void Decide(Match m, Random r)
        {
            var c = m.S.vote.need == Need.Raft ? m.Living : m.Candidates;
            if (!m.Pact) { m.Condemn(c[r.Next(c.Count)]); return; }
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
            m.Start(Job.Fish); m.Catch(-1); Assert.AreEqual(0, m.S.haul.n); m.Catch(2, true); Assert.AreEqual(1, m.S.haul.n); m.Catch(1); Assert.AreEqual(2, m.S.haul.n);
            var big = new HashSet<int>();
            for (int k = 0; k < 60; k++) { m.Catch(2); big.Add(m.S.haul.n); }
            CollectionAssert.AreEquivalent(new[] { 3, 4 }, big);
            m.Start(Job.Water);
            int[][] marks = { new[] { 0, 0, 1, 2 }, new[] { 0, 1, 2, 3 }, new[] { 1, 2, 3, 4 }, new[] { 2, 3, 4, 5 } };
            for (int rain = 0; rain < 4; rain++)
            {
                m.S.rain = rain;
                for (int k = 1; k <= 4; k++) { m.Fill(k); Assert.AreEqual(marks[rain][k - 1], m.S.haul.n); }
                m.Fill(0); Assert.AreEqual(marks[rain][0], m.S.haul.n, "a spill is worth the lowest mark");
            }
            for (int k = 1; k < 4; k++) Assert.Less(Balance.Mark(4) - Balance.Mark(3), Balance.Mark(k) - Balance.Mark(k - 1), "the top mark is the hardest");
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

        [TestCase(2, Outcome.None)]
        [TestCase(3, Outcome.Stolen)]
        [TestCase(4, Outcome.None)]
        public void ThievesMustMatchTheSeats(int thieves, Outcome expected)
        {
            var m = New(); m.S.wood = 21;
            Assert.IsFalse(m.CanSteal, "not before day 3");
            m.S.day = 3;
            Assert.IsTrue(m.CanSteal);
            for (int k = 0; k < 5; k++) { m.Start(k < thieves ? Job.Steal : Job.Wreck); m.Finish(false); }
            m.EndLap();
            Assert.AreEqual(expected, m.S.outcome);
            Assert.AreEqual(expected == Outcome.None, m.S.today.caught);
            Assert.AreEqual(thieves == 4 ? 14 : 21, m.S.wood);
        }

        [Test]
        public void HiddenFoodSavesItsOwner()
        {
            var m = New(); Empty(m);
            m.S.storm = 7; m.S.food = 0; m.S.water = 20; m.P(2).food = 1;
            Assert.IsTrue(m.Night());
            Assert.AreEqual(Need.Food, m.S.vote.need);
            Assert.AreEqual(Result.Saved, m.Condemn(2).result);
            Assert.IsFalse(m.Candidates.Contains(2));
            Assert.IsTrue(m.Night(), "the vote goes on");
            Assert.IsFalse(m.Candidates.Contains(2), "and the saved fruit stays safe");
            Assert.AreEqual(Result.Salad, m.Condemn(0).result);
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
            Assert.AreEqual(Result.Left, m.Condemn(0).result);
            Assert.IsFalse(m.Night());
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
            int a = m.Current; m.P(a).food = m.P(a).water = 1;
            Assert.IsTrue(m.CanSteal);
            m.Start(Job.Steal); m.Finish(false); m.Start(Job.Fish); m.Finish(false); m.EndLap();
            Assert.AreEqual(Outcome.Stolen, m.S.outcome);
            Assert.IsTrue(m.P(a).gone && !m.P(1 - a).gone);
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
            Assert.AreEqual(4, ends.Count, "every ending is possible");
        }
    }
}
