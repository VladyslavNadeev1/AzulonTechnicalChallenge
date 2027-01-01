using System;
using AzureLight.Core;
using UnityEngine;

namespace AzureLight.Content
{
    [Serializable]
    public sealed class SoloAffinityGlow : IRelicEffect
    {
        [SerializeField, Min(1)] private int _glow = 4;

        public string Description => $"+{_glow} glow if no other relic shares its affinity";

        public void Apply(BeamContext context)
        {
            if (context.CountOf(context.Relic.Affinity) == 1)
            {
                context.AddGlow(_glow);
            }
        }
    }
}
