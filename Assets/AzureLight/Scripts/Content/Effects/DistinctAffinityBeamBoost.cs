using System;
using AzureLight.Core;
using UnityEngine;

namespace AzureLight.Content
{
    [Serializable]
    public sealed class DistinctAffinityBeamBoost : IRelicEffect
    {
        [SerializeField, Min(1)] private int _percent = 5;

        public string Description => $"+{_percent}% beam for each different affinity in the lantern";

        public void Apply(BeamContext context) => context.AddBoost(_percent * context.CountDistinctAffinities());
    }
}
