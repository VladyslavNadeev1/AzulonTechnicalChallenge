using System;
using AzureLight.Content;
using UnityEngine;
using UnityEngine.UI;

namespace AzureLight.Presentation
{
    public sealed class SatchelSlotView : MonoBehaviour
    {
        public event Action<RelicDefinition> Hovered;

        public event Action<RelicDefinition> Clicked;

        [SerializeField] private RelicHandle _handle;
        [SerializeField] private HoverScale _hover;
        [SerializeField] private Image _plate;
        [SerializeField] private Image _frame;
        [SerializeField] private Image _icon;
        [SerializeField] private GameObject _placedBadge;
        [SerializeField] private Color _emptyPlateColor = Color.black;
        [SerializeField] private Color _filledPlateColor = Color.blue;
        [SerializeField] private Color _emptyFrameColor = Color.gray;
        [SerializeField] private Color _placedIconColor = Color.gray;

        public void Initialize(RelicDrag drag)
        {
            _handle.Initialize(drag);
            _handle.Hovered += OnHovered;
            _handle.Clicked += OnClicked;
        }

        public void Refresh(RelicDefinition relic, bool isPlaced)
        {
            var isFilled = relic != null;
            _handle.Hold(relic);
            _hover.enabled = isFilled;
            _plate.color = isFilled ? _filledPlateColor : _emptyPlateColor;
            _frame.color = isFilled ? relic.Affinity.Color : _emptyFrameColor;
            _icon.enabled = isFilled;
            _icon.sprite = isFilled ? relic.Icon : null;
            _icon.color = isPlaced ? _placedIconColor : Color.white;
            _placedBadge.SetActive(isPlaced);
        }

        private void OnHovered(RelicDefinition relic) => Hovered?.Invoke(relic);

        private void OnClicked(RelicDefinition relic) => Clicked?.Invoke(relic);
    }
}
