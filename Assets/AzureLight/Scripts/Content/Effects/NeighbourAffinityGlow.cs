using System;
using AzureLight.Core;
using UnityEngine;

namespace AzureLight.Content
{
    [Serializable]
    public sealed class NeighbourAffinityGlow : IConfigurableEffect
    {
        [SerializeField] private AffinityDefinition _affinity;
        [SerializeField, Min(1)] private int _glow = 2;

        public bool IsConfigured => _affinity != null;

        public string Description => $"+{_glow} glow for each {_affinity.DisplayName} neighbour";

        public void Apply(BeamContext context)
        {
            if (Matches(context.PreviousNeighbour))
            {
                context.AddGlow(_glow);
            }

            if (Matches(context.NextNeighbour))
            {
                context.AddGlow(_glow);
            }
        }

        private bool Matches(IRelic neighbour) => neighbour != null && neighbour.Affinity == (IAffinity)_affinity;
    }
}
