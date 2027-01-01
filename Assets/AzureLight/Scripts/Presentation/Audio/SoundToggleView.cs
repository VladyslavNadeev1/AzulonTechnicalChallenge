using UnityEngine;
using UnityEngine.UI;

namespace AzureLight.Presentation
{
    public sealed class SoundToggleView : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private Image _icon;
        [SerializeField] private Sprite _soundOn;
        [SerializeField] private Sprite _soundOff;

        private SoundPlayer _player;

        public void Initialize(SoundPlayer player)
        {
            _player = player;
            _button.onClick.AddListener(OnClicked);
            Refresh();
        }

        private void OnClicked()
        {
            _player.ToggleMute();
            Refresh();
        }

        private void Refresh() => _icon.sprite = _player.IsMuted ? _soundOff : _soundOn;
    }
}
