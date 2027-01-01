using AzureLight.Core;
using NUnit.Framework;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace AzureLight.Tests
{
    public sealed class BeamTests
    {
        private Lantern _lantern;
        private Satchel _satchel;
        private Beam _beam;

        [SetUp]
        public void SetUp()
        {
            _lantern = new Lantern(5);
            _satchel = new Satchel();
            _beam = new Beam(_lantern, _satchel);
        }

        [Test]
        public void EmptyLanternHasNoRadiance()
        {
            _beam.Recalculate();

            Assert.That(_beam.Radiance, Is.Zero);
        }

        [Test]
        public void RadianceIsBoostedSumOfGlow()
        {
            _lantern.Place(new FakeRelic { Glow = 10 }, 0);
            _lantern.Place(new FakeRelic { Glow = 10, Effects = new[] { Boost(25) } }, 2);

            _beam.Recalculate();

            Assert.That(_beam.TotalGlow, Is.EqualTo(20));
            Assert.That(_beam.Radiance, Is.EqualTo(25));
        }

        [Test]
        public void NeighbourGlowReachesAcrossTheRingButSkipsEmptySockets()
        {
            _lantern.Place(new FakeRelic { Glow = 1, Effects = new[] { ShareGlow(3) } }, 0);
            _lantern.Place(new FakeRelic { Glow = 1 }, 4);

            _beam.Recalculate();

            Assert.That(_beam.GlowAt(4), Is.EqualTo(4));
            Assert.That(_beam.GlowAt(1), Is.Zero);
            Assert.That(_beam.TotalGlow, Is.EqualTo(5));
        }

        [Test]
        public void PlacementDirectionDoesNotChangeRadiance()
        {
            var sharer = new FakeRelic { Glow = 2, Effects = new[] { ShareGlow(3), Boost(10) } };
            var booster = new FakeRelic { Glow = 7, Effects = new[] { Boost(20) } };
            _lantern.Place(sharer, 0);
            _lantern.Place(booster, 1);
            _beam.Recalculate();
            var radiance = _beam.Radiance;

            _lantern.Place(sharer, 1);
            _beam.Recalculate();

            Assert.That(_beam.Radiance, Is.EqualTo(radiance));
        }

        [Test]
        public void RecalculatingTwiceDoesNotStackBonuses()
        {
            _lantern.Place(new FakeRelic { Glow = 5, Effects = new[] { Boost(20), ShareGlow(1) } }, 0);

            _beam.Recalculate();
            _beam.Recalculate();

            Assert.That(_beam.Radiance, Is.EqualTo(6));
        }

        [Test]
        public void RecalculationDoesNotAllocate()
        {
            _lantern.Place(new FakeRelic { Effects = new[] { ShareGlow(1) } }, 0);
            _beam.Recalculate();

            Assert.That(() => _beam.Recalculate(), Is.Not.AllocatingGCMemory());
        }

        private static IRelicEffect Boost(int percent) => new FakeEffect(context => context.AddBoost(percent));

        private static IRelicEffect ShareGlow(int glow) => new FakeEffect(context => context.AddGlowToNeighbours(glow));
    }
}
