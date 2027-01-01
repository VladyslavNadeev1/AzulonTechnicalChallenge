using UnityEngine;

namespace AzureLight.Presentation
{
    public sealed class SoundPlayer : MonoBehaviour
    {
        [SerializeField] private AudioSource _effects;
        [SerializeField] private AudioSource _ambience;

        [field: SerializeField] public SoundBank Bank { get; private set; }

        public bool IsMuted => _effects.mute;

        public void Play(AudioClip clip) => _effects.PlayOneShot(clip);

        public void ToggleMute()
        {
            _effects.mute = !_effects.mute;
            _ambience.mute = _effects.mute;
        }
    }
}
