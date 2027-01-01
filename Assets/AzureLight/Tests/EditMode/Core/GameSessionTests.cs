using System;
using AzureLight.Core;
using NUnit.Framework;

namespace AzureLight.Tests
{
    public sealed class GameSessionTests
    {
        private readonly FakeAffinity _flame = new();
        private readonly FakeWater _shallows = new();
        private readonly FakeWater _reef = new() { RequiredReach = 8 };

        private FakeRelic _ember;
        private FakeShip _ship;
        private FakeRules _rules;

        [SetUp]
        public void SetUp()
        {
            _ember = new FakeRelic { Glow = 8, Price = 4, Affinity = _flame, Water = _shallows };
            _ship = new FakeShip { WantedAffinity = _flame, Reward = 5, HomeWater = _shallows };
            _rules = new FakeRules
            {
                Relics = new IRelic[] { _ember },
                Waters = new IWater[] { _shallows, _reef },
                Ships = new IShip[] { _ship }
            };
        }

        [Test]
        public void LightingTheBeamPaysRadianceAndShipReward()
        {
            var session = SessionWithLitEmber();
            var embersBefore = session.Purse.Amount;

            var report = session.LightBeam();

            Assert.That(report.ShipGuided, Is.True);
            Assert.That(report.TotalEmbers, Is.EqualTo(13));
            Assert.That(session.Purse.Amount, Is.EqualTo(embersBefore + 13));
            Assert.That(session.Night, Is.EqualTo(2));
        }

        [Test]
        public void ShipWithUnmetRequestPaysNothing()
        {
            _ship.WantedCount = 2;

            var report = SessionWithLitEmber().LightBeam();

            Assert.That(report.ShipGuided, Is.False);
            Assert.That(report.TotalEmbers, Is.EqualTo(8));
        }

        [Test]
        public void StrongBeamRevealsNewWater()
        {
            var session = SessionWithLitEmber();

            var report = session.LightBeam();

            Assert.That(report.RevealedWaters, Is.EqualTo(new IWater[] { _reef }));
            Assert.That(session.Horizon.IsRevealed(_reef), Is.True);
        }

        [Test]
        public void DawnEndsTheGame()
        {
            _rules.DawnRadiance = 8;
            var session = SessionWithLitEmber();

            var report = session.LightBeam();

            Assert.That(report.DawnBroke, Is.True);
            Assert.That(session.CanLightBeam, Is.False);
            Assert.Throws<InvalidOperationException>(() => session.LightBeam());
        }

        [Test]
        public void EmptyLanternCannotBeLit()
        {
            var session = new GameSession(_rules, new FirstChoice());

            Assert.That(session.CanLightBeam, Is.False);
            Assert.Throws<InvalidOperationException>(() => session.LightBeam());
        }

        [Test]
        public void OnlyOwnedRelicsCanBePlaced()
        {
            var session = new GameSession(_rules, new FirstChoice());

            Assert.Throws<InvalidOperationException>(() => session.PlaceRelic(_ember, 0));
        }

        [Test]
        public void ShipsFromHiddenWatersStayAway()
        {
            _ship.HomeWater = new FakeWater { RequiredReach = 99 };
            var session = new GameSession(_rules, new FirstChoice());

            Assert.That(session.ShipLane.Current, Is.Null);
        }

        private GameSession SessionWithLitEmber()
        {
            var session = new GameSession(_rules, new FirstChoice());
            session.Shore.Salvage(_ember);
            session.PlaceRelic(_ember, 0);
            return session;
        }
    }
}
