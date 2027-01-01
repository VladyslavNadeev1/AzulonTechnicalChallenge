using System.Collections.Generic;
using AzureLight.Core;
using UnityEngine;

namespace AzureLight.Content
{
    [CreateAssetMenu(menuName = "Azure Light/Relic", fileName = "Relic")]
    public sealed class RelicDefinition : ScriptableObject, IRelic
    {
        [SerializeField] private AffinityDefinition _affinity;
        [SerializeField] private WaterDefinition _water;
        [SerializeReference] private List<IRelicEffect> _effects = new();

        [field: SerializeField] public string DisplayName { get; private set; }

        [field: SerializeField, TextArea] public string Description { get; private set; }

        [field: SerializeField] public Sprite Icon { get; private set; }

        [field: SerializeField, Min(0)] public int Glow { get; private set; } = 3;

        [field: SerializeField, Min(0)] public int Price { get; private set; } = 5;

        public AffinityDefinition Affinity => _affinity;

        public WaterDefinition Water => _water;

        public IReadOnlyList<IRelicEffect> Effects => _effects;

        public bool IsComplete =>
            _affinity != null
            && _water != null
            && Icon != null
            && !string.IsNullOrEmpty(DisplayName)
            && AreEffectsConfigured;

        private bool AreEffectsConfigured
        {
            get
            {
                for (var i = 0; i < _effects.Count; i++)
                {
                    if (_effects[i] is null or IConfigurableEffect { IsConfigured: false })
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        IAffinity IRelic.Affinity => _affinity;

        IWater IRelic.Water => _water;
    }
}
