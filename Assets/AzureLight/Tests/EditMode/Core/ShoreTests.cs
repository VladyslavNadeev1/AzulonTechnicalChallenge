using AzureLight.Core;
using NUnit.Framework;

namespace AzureLight.Tests
{
    public sealed class ShoreTests
    {
        private const int StartingEmbers = 10;

        private readonly FakeWater _shallows = new();
        private readonly FakeWater _abyss = new() { RequiredReach = 50 };

        private EmberPurse _purse;
        private Satchel _satchel;
        private Horizon _horizon;

        [SetUp]
        public void SetUp()
        {
            _purse = new EmberPurse(StartingEmbers);
            _satchel = new Satchel();
            _horizon = new Horizon(new IWater[] { _shallows, _abyss });
        }

        [Test]
        public void SalvagingMovesRelicToSatchelAndSpendsEmbers()
        {
            var relic = new FakeRelic { Price = 4, Water = _shallows };

            var status = ShoreWith(relic).Salvage(relic);

            Assert.That(status, Is.EqualTo(SalvageStatus.Available));
            Assert.That(_satchel.Contains(relic), Is.True);
            Assert.That(_purse.Amount, Is.EqualTo(StartingEmbers - 4));
        }

        [Test]
        public void OwnedRelicCannotBeSalvagedTwice()
        {
            var relic = new FakeRelic { Price = 4, Water = _shallows };
            var shore = ShoreWith(relic);
            shore.Salvage(relic);

            var status = shore.Salvage(relic);

            Assert.That(status, Is.EqualTo(SalvageStatus.AlreadyOwned));
            Assert.That(_purse.Amount, Is.EqualTo(StartingEmbers - 4));
        }

        [Test]
        public void ExpensiveRelicIsRefusedWithoutSideEffects()
        {
            var relic = new FakeRelic { Price = StartingEmbers + 1, Water = _shallows };

            var status = ShoreWith(relic).Salvage(relic);

            Assert.That(status, Is.EqualTo(SalvageStatus.NotEnoughEmbers));
            Assert.That(_satchel.Count, Is.Zero);
            Assert.That(_purse.Amount, Is.EqualTo(StartingEmbers));
        }

        [Test]
        public void RelicFromHiddenWaterBecomesAvailableOnceRevealed()
        {
            var relic = new FakeRelic { Price = 1, Water = _abyss };
            var shore = ShoreWith(relic);

            Assert.That(shore.Salvage(relic), Is.EqualTo(SalvageStatus.WaterHidden));

            _horizon.Extend(_abyss.RequiredReach);

            Assert.That(shore.Salvage(relic), Is.EqualTo(SalvageStatus.Available));
        }

        private Shore ShoreWith(params IRelic[] relics) => new(relics, _satchel, _purse, _horizon);
    }
}
