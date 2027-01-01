using System.Collections.Generic;
using AzureLight.Core;
using UnityEngine;

namespace AzureLight.Content
{
    [CreateAssetMenu(menuName = "Azure Light/Relic", fileName = "Relic")]
    public sealed class RelicDefinition : ScriptableObject, IRelic, ICatalogEntry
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

        public bool IsComplete => FindMissingFields().Count == 0;

        IAffinity IRelic.Affinity => _affinity;

        IWater IRelic.Water => _water;

        public IReadOnlyList<string> FindMissingFields()
        {
            var missing = new List<string>();
            if (string.IsNullOrEmpty(DisplayName))
            {
                missing.Add("name");
            }

            if (Icon == null)
            {
                missing.Add("icon");
            }

            if (_affinity == null)
            {
                missing.Add("affinity");
            }

            if (_water == null)
            {
                missing.Add("water");
            }

            for (var i = 0; i < _effects.Count; i++)
            {
                if (_effects[i] == null)
                {
                    missing.Add($"script of effect {i + 1}");
                }
                else if (_effects[i] is IConfigurableEffect { IsConfigured: false })
                {
                    missing.Add($"settings of {_effects[i].GetType().Name}");
                }
            }

            return missing;
        }
    }
}
