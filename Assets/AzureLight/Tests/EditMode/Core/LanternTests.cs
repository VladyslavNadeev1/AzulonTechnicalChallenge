using AzureLight.Core;
using NUnit.Framework;

namespace AzureLight.Tests
{
    public sealed class LanternTests
    {
        private readonly FakeRelic _bell = new();
        private readonly FakeRelic _shell = new();

        private Lantern _lantern;

        [SetUp]
        public void SetUp() => _lantern = new Lantern(3);

        [Test]
        public void PlacingIntoAnEmptySocketMovesTheRelic()
        {
            _lantern.Place(_bell, 0);

            _lantern.Place(_bell, 2);

            Assert.That(_lantern.RelicAt(0), Is.Null);
            Assert.That(_lantern.SocketOf(_bell), Is.EqualTo(2));
        }

        [Test]
        public void PlacingOntoAnotherLanternRelicSwapsThem()
        {
            _lantern.Place(_bell, 0);
            _lantern.Place(_shell, 1);

            _lantern.Place(_bell, 1);

            Assert.That(_lantern.RelicAt(0), Is.SameAs(_shell));
            Assert.That(_lantern.RelicAt(1), Is.SameAs(_bell));
        }

        [Test]
        public void PlacingFromTheSatchelReplacesTheOccupant()
        {
            _lantern.Place(_bell, 0);

            _lantern.Place(_shell, 0);

            Assert.That(_lantern.RelicAt(0), Is.SameAs(_shell));
            Assert.That(_lantern.SocketOf(_bell), Is.EqualTo(Lantern.NoSocket));
        }

        [Test]
        public void SocketsFormARing()
        {
            Assert.That(_lantern.NextSocket(2), Is.Zero);
            Assert.That(_lantern.PreviousSocket(0), Is.EqualTo(2));
        }

        [Test]
        public void ChangedIsRaisedOnlyForRealChanges()
        {
            var changes = 0;
            _lantern.Changed += () => changes++;

            _lantern.Place(_bell, 0);
            _lantern.Place(_bell, 0);
            _lantern.Clear(0);
            _lantern.Clear(0);

            Assert.That(changes, Is.EqualTo(2));
        }
    }
}
