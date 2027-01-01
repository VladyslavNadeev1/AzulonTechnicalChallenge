using System;
using AzureLight.Core;
using UnityEngine;

namespace AzureLight.Content
{
    [Serializable]
    public sealed class LanternAffinityGlow : IConfigurableEffect
    {
        [SerializeField] private AffinityDefinition _affinity;
        [SerializeField, Min(1)] private int _glow = 2;

        public bool IsConfigured => _affinity != null;

        public string Description => $"+{_glow} glow for each {_affinity.DisplayName} relic in the lantern";

        public void Apply(BeamContext context) => context.AddGlow(_glow * context.CountOf(_affinity));
    }
}
