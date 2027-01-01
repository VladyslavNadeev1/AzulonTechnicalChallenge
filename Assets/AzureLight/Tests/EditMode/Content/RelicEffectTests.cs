using AzureLight.Content;
using AzureLight.Core;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AzureLight.Tests
{
    public sealed class RelicEffectTests
    {
        private const int Glow = 3;

        private AffinityDefinition _flame;
        private AffinityDefinition _tide;
        private RelicDefinition _relic;
        private Lantern _lantern;
        private Satchel _satchel;
        private Beam _beam;

        [SetUp]
        public void SetUp()
        {
            _flame = ScriptableObject.CreateInstance<AffinityDefinition>();
            _tide = ScriptableObject.CreateInstance<AffinityDefinition>();
            _relic = ScriptableObject.CreateInstance<RelicDefinition>();
            _lantern = new Lantern(5);
            _satchel = new Satchel();
            _beam = new Beam(_lantern, _satchel);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_relic);
            Object.DestroyImmediate(_tide);
            Object.DestroyImmediate(_flame);
        }

        [Test]
        public void NeighbourAffinityGlowCountsOnlyMatchingNeighbours()
        {
            Place<NeighbourAffinityGlow>();
            PlaceNeighbours(_flame, _tide);

            Assert.That(BonusGlow(), Is.EqualTo(Glow));
        }

        [Test]
        public void LanternAffinityGlowCountsTheRelicItself()
        {
            Place<LanternAffinityGlow>();
            PlaceNeighbours(_flame, _tide);

            Assert.That(BonusGlow(), Is.EqualTo(Glow * 2));
        }

        [Test]
        public void DistinctAffinityGlowIgnoresRepeatedAffinities()
        {
            Place<DistinctAffinityGlow>();
            PlaceNeighbours(_flame, _tide);

            Assert.That(BonusGlow(), Is.EqualTo(Glow * 2));
        }

        [Test]
        public void EmptySocketGlowFadesAsTheLanternFills()
        {
            Place<EmptySocketGlow>();
            PlaceNeighbours(_tide, _tide);

            Assert.That(BonusGlow(), Is.EqualTo(Glow * 2));
        }

        [Test]
        public void SoloAffinityGlowIsLostWhenTheAffinityIsShared()
        {
            Place<SoloAffinityGlow>();
            Assert.That(BonusGlow(), Is.EqualTo(Glow));

            PlaceNeighbours(_flame, _tide);
            Assert.That(BonusGlow(), Is.Zero);
        }

        [Test]
        public void CollectionGlowGrowsWithTheSatchel()
        {
            Place<CollectionGlow>();
            _satchel.Add(new FakeRelic());
            _satchel.Add(new FakeRelic());

            Assert.That(BonusGlow(), Is.EqualTo(Glow * 2));
        }

        private void Place<T>() where T : IRelicEffect, new()
        {
            var serializedRelic = new SerializedObject(_relic);
            serializedRelic.FindProperty("_affinity").objectReferenceValue = _flame;
            var effects = serializedRelic.FindProperty("_effects");
            effects.arraySize = 1;
            var effect = effects.GetArrayElementAtIndex(0);
            effect.managedReferenceValue = new T();
            effect.FindPropertyRelative("_glow").intValue = Glow;
            var affinity = effect.FindPropertyRelative("_affinity");
            if (affinity != null)
            {
                affinity.objectReferenceValue = _flame;
            }

            serializedRelic.ApplyModifiedPropertiesWithoutUndo();
            _lantern.Place(_relic, 0);
        }

        private void PlaceNeighbours(IAffinity previous, IAffinity next)
        {
            _lantern.Place(new FakeRelic { Affinity = previous }, _lantern.PreviousSocket(0));
            _lantern.Place(new FakeRelic { Affinity = next }, _lantern.NextSocket(0));
        }

        private int BonusGlow()
        {
            _beam.Recalculate();
            return _beam.BonusGlowAt(0);
        }
    }
}
