using System;
using System.Linq;
using AzureLight.Content;
using AzureLight.Core;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AzureLight.Tests
{
    public sealed class RelicDefinitionTests
    {
        private RelicDefinition _relic;

        [SetUp]
        public void CopyCompleteRelic()
        {
            var guid = AssetDatabase.FindAssets($"t:{nameof(GameCatalog)}").Single();
            var catalog = AssetDatabase.LoadAssetAtPath<GameCatalog>(AssetDatabase.GUIDToAssetPath(guid));
            _relic = Object.Instantiate(catalog.Relics[0]);
        }

        [TearDown]
        public void DestroyCopy() => Object.DestroyImmediate(_relic);

        [Test]
        public void RelicIsIncompleteUntilItsEffectIsConfigured()
        {
            Assert.That(_relic.IsComplete, Is.True);

            SetOnlyEffect(new AffinityBeamBoost());
            Assert.That(_relic.IsComplete, Is.False);
            Assert.That(_relic.FindMissingFields(), Is.EqualTo(new[] { $"settings of {nameof(AffinityBeamBoost)}" }));

            FillEffectAffinity();
            Assert.That(_relic.IsComplete, Is.True);
        }

        [Test]
        public void RelicWithMissingEffectIsIncomplete()
        {
            SetOnlyEffect(null);

            Assert.That(_relic.IsComplete, Is.False);
        }

        [Test]
        public void EmptyAssetsNameEveryMissingField()
        {
            var relic = ScriptableObject.CreateInstance<RelicDefinition>();
            var ship = ScriptableObject.CreateInstance<ShipDefinition>();

            Assert.That(relic.FindMissingFields(), Is.EqualTo(new[] { "name", "icon", "affinity", "water" }));
            Assert.That(ship.FindMissingFields(), Is.EqualTo(new[] { "name", "wanted affinity", "home water" }));

            Object.DestroyImmediate(relic);
            Object.DestroyImmediate(ship);
        }

        [Test]
        public void EveryNewEffectDescribesItselfOrKeepsTheRelicIncomplete()
        {
            foreach (var type in TypeCache.GetTypesDerivedFrom<IRelicEffect>())
            {
                if (type.IsAbstract || !type.IsSerializable)
                {
                    continue;
                }

                SetOnlyEffect((IRelicEffect)Activator.CreateInstance(type));
                if (_relic.IsComplete)
                {
                    Assert.That(() => _relic.Effects[0].Description, Throws.Nothing, type.Name);
                }
            }
        }

        private void SetOnlyEffect(IRelicEffect effect)
        {
            var serializedRelic = new SerializedObject(_relic);
            var effects = serializedRelic.FindProperty("_effects");
            effects.arraySize = 1;
            effects.GetArrayElementAtIndex(0).managedReferenceValue = effect;
            serializedRelic.ApplyModifiedPropertiesWithoutUndo();
        }

        private void FillEffectAffinity()
        {
            var serializedRelic = new SerializedObject(_relic);
            var effect = serializedRelic.FindProperty("_effects").GetArrayElementAtIndex(0);
            effect.FindPropertyRelative("_affinity").objectReferenceValue = _relic.Affinity;
            serializedRelic.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
