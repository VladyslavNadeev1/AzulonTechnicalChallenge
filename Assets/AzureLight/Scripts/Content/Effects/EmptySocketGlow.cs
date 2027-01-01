using System;
using AzureLight.Core;
using UnityEngine;

namespace AzureLight.Content
{
    [Serializable]
    public sealed class EmptySocketGlow : IRelicEffect
    {
        [SerializeField, Min(1)] private int _glow = 1;

        public string Description => $"+{_glow} glow for each empty socket";

        public void Apply(BeamContext context) => context.AddGlow(_glow * context.CountEmptySockets());
    }
}
