using System;
using AzureLight.Core;
using UnityEngine;

namespace AzureLight.Content
{
    [Serializable]
    public sealed class DistinctAffinityGlow : IRelicEffect
    {
        [SerializeField, Min(1)] private int _glow = 2;

        public string Description => $"+{_glow} glow for each different affinity in the lantern";

        public void Apply(BeamContext context) => context.AddGlow(_glow * context.CountDistinctAffinities());
    }
}
