using System.Collections.Generic;
using AzureLight.Core;
using UnityEngine;

namespace AzureLight.Content
{
    [CreateAssetMenu(menuName = "Azure Light/Ship", fileName = "Ship")]
    public sealed class ShipDefinition : ScriptableObject, IShip, ICatalogEntry
    {
        [SerializeField] private AffinityDefinition _wantedAffinity;
        [SerializeField] private WaterDefinition _homeWater;

        [field: SerializeField] public string DisplayName { get; private set; }

        [field: SerializeField, TextArea] public string Message { get; private set; }

        [field: SerializeField, Min(1)] public int WantedCount { get; private set; } = 1;

        [field: SerializeField, Min(0)] public int Reward { get; private set; } = 4;

        public AffinityDefinition WantedAffinity => _wantedAffinity;

        public bool IsComplete => FindMissingFields().Count == 0;

        IAffinity IShip.WantedAffinity => _wantedAffinity;

        IWater IShip.HomeWater => _homeWater;

        public IReadOnlyList<string> FindMissingFields()
        {
            var missing = new List<string>();
            if (string.IsNullOrEmpty(DisplayName))
            {
                missing.Add("name");
            }

            if (_wantedAffinity == null)
            {
                missing.Add("wanted affinity");
            }

            if (_homeWater == null)
            {
                missing.Add("home water");
            }

            return missing;
        }
    }
}
