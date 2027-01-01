using System;
using AzureLight.Core;
using UnityEngine;

namespace AzureLight.Content
{
    [Serializable]
    public sealed class NeighbourGlow : IRelicEffect
    {
        [SerializeField, Min(1)] private int _glow = 2;

        public string Description => $"Neighbours get +{_glow} glow";

        public void Apply(BeamContext context) => context.AddGlowToNeighbours(_glow);
    }
}
