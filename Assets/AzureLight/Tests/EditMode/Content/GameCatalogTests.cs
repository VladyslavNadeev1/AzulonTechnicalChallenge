using System.Linq;
using AzureLight.Content;
using NUnit.Framework;
using UnityEditor;

namespace AzureLight.Tests
{
    public sealed class GameCatalogTests
    {
        private GameCatalog _catalog;

        [OneTimeSetUp]
        public void LoadCatalog()
        {
            var guid = AssetDatabase.FindAssets($"t:{nameof(GameCatalog)}").Single();
            _catalog = AssetDatabase.LoadAssetAtPath<GameCatalog>(AssetDatabase.GUIDToAssetPath(guid));
        }

        [Test]
        public void EveryRelicAssetIsCompleteAndInTheCatalog()
        {
            var relics = AssetDatabase.FindAssets($"t:{nameof(RelicDefinition)}")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<RelicDefinition>)
                .ToList();

            Assert.That(relics.Where(relic => !relic.IsComplete).Select(relic => relic.name), Is.Empty);
            Assert.That(_catalog.Relics, Is.EquivalentTo(relics));
        }

        [Test]
        public void RelicNamesAreUnique()
        {
            Assert.That(_catalog.Relics.Select(relic => relic.DisplayName), Is.Unique);
        }

        [Test]
        public void EveryEffectDescribesItself()
        {
            foreach (var effect in _catalog.Relics.SelectMany(relic => relic.Effects))
            {
                Assert.That(effect.Description, Is.Not.Empty);
            }
        }

        [Test]
        public void FirstNightOffersAChoice()
        {
            var affordable = _catalog.Relics.Count(
                relic => relic.Water.RequiredReach == 0 && relic.Price <= _catalog.StartingEmbers);

            Assert.That(affordable, Is.GreaterThanOrEqualTo(2));
        }

        [Test]
        public void EveryShipRequestFitsTheLanternAndTheCollection()
        {
            foreach (var ship in _catalog.Ships)
            {
                var matchingRelics = _catalog.Relics.Count(relic => relic.Affinity == ship.WantedAffinity);

                Assert.That(ship.WantedCount, Is.LessThanOrEqualTo(matchingRelics), ship.DisplayName);
                Assert.That(ship.WantedCount, Is.LessThanOrEqualTo(_catalog.SocketCount), ship.DisplayName);
            }
        }
    }
}
