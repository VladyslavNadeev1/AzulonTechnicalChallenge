using AzureLight.Core;
using UnityEngine;

namespace AzureLight.Content
{
    [CreateAssetMenu(menuName = "Azure Light/Water", fileName = "Water")]
    public sealed class WaterDefinition : ScriptableObject, IWater
    {
        [field: SerializeField] public string DisplayName { get; private set; }

        [field: SerializeField, Min(0)] public int RequiredReach { get; private set; }
    }
}
