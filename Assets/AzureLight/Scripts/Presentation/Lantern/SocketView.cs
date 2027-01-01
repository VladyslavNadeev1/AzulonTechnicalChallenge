using System;
using AzureLight.Content;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AzureLight.Presentation
{
    public sealed class SocketView : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
    {
        public event Action<RelicDefinition> Hovered;

        public event Action<RelicDefinition> Clicked;

        [SerializeField] private RelicHandle _handle;
        [SerializeField] private Image _plate;
        [SerializeField] private Image _frame;
        [SerializeField] private Image _icon;
        [SerializeField] private Pulse _iconPulse;
        [SerializeField] private GameObject _emptyHint;
        [SerializeField] private GameObject _glowPlate;
        [SerializeField] private TMP_Text _glowTotal;
        [SerializeField] private TMP_Text _glowBonus;
        [SerializeField] private Color _plateColor = Color.black;
        [SerializeField] private Color _targetedPlateColor = Color.yellow;
        [SerializeField] private Color _emptyFrameColor = Color.gray;

        private RelicDrag _drag;
        private int _index;
        private int _glow;

        public void Initialize(int index, RelicDrag drag)
        {
            _index = index;
            _drag = drag;
            _handle.Initialize(drag);
            _handle.Hovered += OnHovered;
            _handle.Clicked += OnClicked;
        }

        public void OnDrop(PointerEventData eventData)
        {
            SetTargeted(false);
            _drag.DropOn(_index);
        }

        public void OnPointerEnter(PointerEventData eventData) => SetTargeted(_drag.IsActive);

        public void OnPointerExit(PointerEventData eventData) => SetTargeted(false);

        public void Refresh(RelicDefinition relic, int glow, int bonusGlow)
        {
            var isFilled = relic != null;
            var hasChanged = _handle.Relic != relic || _glow != glow;
            _handle.Hold(relic);
            _glow = glow;
            _frame.color = isFilled ? relic.Affinity.Color : _emptyFrameColor;
            _icon.enabled = isFilled;
            _icon.sprite = isFilled ? relic.Icon : null;
            _emptyHint.SetActive(!isFilled);
            _glowPlate.SetActive(isFilled);
            _glowTotal.SetText("{0}", glow);
            _glowBonus.gameObject.SetActive(bonusGlow > 0);
            _glowBonus.SetText("+{0}", bonusGlow);
            if (isFilled && hasChanged)
            {
                _iconPulse.Play();
            }
        }

        private void SetTargeted(bool isTargeted) => _plate.color = isTargeted ? _targetedPlateColor : _plateColor;

        private void OnHovered(RelicDefinition relic) => Hovered?.Invoke(relic);

        private void OnClicked(RelicDefinition relic) => Clicked?.Invoke(relic);
    }
}
