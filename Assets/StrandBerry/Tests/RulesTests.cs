using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace StrandBerry
{
    public sealed class RulesTests
    {
        static Match New(int players = 5, int seed = 1) { return Match.New(Enumerable.Range(0, players).ToList(), false, new Random(seed)); }

        static void Empty(Match m) { foreach (var p in m.S.players) { p.items.Clear(); p.food = p.water = 0; } }

        [Test]
        public void ExactlyOnePlayerStartsWithALoadedGun()
        {
            for (int seed = 0; seed < 300; seed++)
            {
                var m = New(4 + seed % 5, seed);
                Assert.AreEqual(1, m.S.players.Sum(p => p.items.Count(k => k == Item.Gun)));
                Assert.IsTrue(m.S.players.Single(p => p.Has(Item.Gun)).Has(Item.Bullet));
                Assert.AreEqual(1, m.S.deck.Count(k => k == Item.Gun));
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
            var m = New(); m.S.wood = 18;
            Assert.IsTrue(m.CanSteal);
            for (int k = 0; k < 5; k++) { m.Start(k < thieves ? Job.Steal : Job.Wreck); m.Finish(false); }
            m.EndLap();
            Assert.AreEqual(expected, m.S.outcome);
            Assert.AreEqual(expected == Outcome.None, m.S.today.caught);
            Assert.AreEqual(thieves == 4 ? 12 : 18, m.S.wood);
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
            m.S.storm = 7; m.S.wood = 30; m.S.food = m.S.water = 10;
            Assert.IsFalse(m.Night());
            Assert.AreEqual(Outcome.All, m.S.outcome);
        }

        [Test]
        public void TheStormTakesWhoDoesNotFit()
        {
            var m = New(); Empty(m);
            m.S.day = m.S.storm; m.S.wood = 18; m.S.food = m.S.water = 10; m.P(4).items.Add(Item.Jacket);
            Assert.IsTrue(m.Night());
            Assert.AreEqual(Result.Left, m.Condemn(0).result);
            Assert.IsFalse(m.Night());
            Assert.AreEqual(Outcome.Storm, m.S.outcome);
            Assert.AreEqual(4, m.S.players.Count(p => p.gone));
        }

        [Test]
        public void RandomGamesAlwaysEnd()
        {
            var ends = new Dictionary<Outcome, int>();
            for (int seed = 0; seed < 4000; seed++)
            {
                var r = new Random(seed);
                var m = Match.New(Enumerable.Range(0, 4 + seed % 5).ToList(), false, r);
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
                    while (m.S.outcome == Outcome.None && m.Night()) { var c = m.Candidates; m.Condemn(c[r.Next(c.Count)]); }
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
