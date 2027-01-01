using AzureLight.Core;
using NUnit.Framework;

namespace AzureLight.Tests
{
    public sealed class HorizonTests
    {
        private readonly FakeWater _shallows = new();
        private readonly FakeWater _reef = new() { RequiredReach = 20 };
        private readonly FakeWater _deep = new() { RequiredReach = 40 };

        private Horizon _horizon;

        [SetUp]
        public void SetUp() => _horizon = new Horizon(new IWater[] { _shallows, _reef, _deep });

        [Test]
        public void OneStrongBeamCanRevealSeveralWaters()
        {
            Assert.That(_horizon.Extend(45), Is.EqualTo(new IWater[] { _reef, _deep }));
        }

        [Test]
        public void WeakerBeamNeverHidesRevealedWater()
        {
            _horizon.Extend(25);

            var revealed = _horizon.Extend(5);

            Assert.That(revealed, Is.Empty);
            Assert.That(_horizon.Reach, Is.EqualTo(25));
            Assert.That(_horizon.IsRevealed(_reef), Is.True);
        }
    }
}
