using System;
using AzureLight.Core;
using UnityEngine;

namespace AzureLight.Content
{
    [Serializable]
    public sealed class AffinityBeamBoost : IConfigurableEffect
    {
        [SerializeField] private AffinityDefinition _affinity;
        [SerializeField, Min(1)] private int _percent = 5;

        public bool IsConfigured => _affinity != null;

        public string Description => $"+{_percent}% beam for each {_affinity.DisplayName} relic in the lantern";

        public void Apply(BeamContext context) => context.AddBoost(_percent * context.CountOf(_affinity));
    }
}
