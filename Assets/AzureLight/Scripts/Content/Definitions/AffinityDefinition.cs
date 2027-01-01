using AzureLight.Core;
using UnityEngine;

namespace AzureLight.Content
{
    [CreateAssetMenu(menuName = "Azure Light/Affinity", fileName = "Affinity")]
    public sealed class AffinityDefinition : ScriptableObject, IAffinity
    {
        [field: SerializeField] public string DisplayName { get; private set; }

        [field: SerializeField] public Color Color { get; private set; } = Color.white;

        [field: SerializeField] public Texture2D Icon { get; private set; }
    }
}
