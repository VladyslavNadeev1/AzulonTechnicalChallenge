using UnityEngine;

namespace AzureLight.Presentation
{
    [CreateAssetMenu(menuName = "Azure Light/Sound Bank", fileName = "SoundBank")]
    public sealed class SoundBank : ScriptableObject
    {
        [field: SerializeField] public AudioClip Salvage { get; private set; }

        [field: SerializeField] public AudioClip Refusal { get; private set; }

        [field: SerializeField] public AudioClip PlaceRelic { get; private set; }

        [field: SerializeField] public AudioClip RemoveRelic { get; private set; }

        [field: SerializeField] public AudioClip BeamSweep { get; private set; }

        [field: SerializeField] public AudioClip ShipGuided { get; private set; }

        [field: SerializeField] public AudioClip WatersRevealed { get; private set; }

        [field: SerializeField] public AudioClip Dawn { get; private set; }
    }
}
