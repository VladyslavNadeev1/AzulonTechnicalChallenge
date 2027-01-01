using System;
using AzureLight.Core;
using UnityEngine;

namespace AzureLight.Content
{
    [Serializable]
    public sealed class NightlyEmbers : IRelicEffect
    {
        [SerializeField, Min(1)] private int _embers = 3;

        public string Description => $"Brings {_embers} extra embers every night";

        public void Apply(BeamContext context) => context.AddEmbers(_embers);
    }
}
