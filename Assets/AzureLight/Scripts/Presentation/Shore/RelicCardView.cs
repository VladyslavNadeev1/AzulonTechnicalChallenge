using System;
using AzureLight.Content;
using AzureLight.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AzureLight.Presentation
{
    public sealed class RelicCardView : MonoBehaviour
    {
        public event Action<RelicDefinition> SalvageRequested;

        private const float OwnedAlpha = 0.5f;

        [SerializeField] private RelicInfoView _info;
        [SerializeField] private CanvasGroup _body;
        [SerializeField] private Shake _refusal;
        [SerializeField] private Button _salvageButton;
        [SerializeField] private Image _salvagePlate;
        [SerializeField] private TMP_Text _salvageTitle;
        [SerializeField] private GameObject _priceRow;
        [SerializeField] private TMP_Text _price;
        [SerializeField] private Color _availablePlateColor = Color.yellow;
        [SerializeField] private Color _availableTextColor = Color.black;
        [SerializeField] private Color _expensivePlateColor = Color.gray;
        [SerializeField] private Color _expensiveTextColor = Color.white;
        [SerializeField] private Color _ownedTextColor = Color.green;

        private RelicDefinition _relic;

        public Transform Icon => _info.Icon;

        public void Initialize(RelicDefinition relic)
        {
            _relic = relic;
            _info.Show(relic);
            _price.SetText("{0}", relic.Price);
            _salvageButton.onClick.AddListener(OnSalvageClicked);
        }

        public void Refresh(SalvageStatus status)
        {
            var isOwned = status == SalvageStatus.AlreadyOwned;
            var isExpensive = status == SalvageStatus.NotEnoughEmbers;
            var textColor = isOwned ? _ownedTextColor : isExpensive ? _expensiveTextColor : _availableTextColor;
            _body.alpha = isOwned ? OwnedAlpha : 1f;
            _salvageButton.interactable = !isOwned;
            _salvagePlate.enabled = !isOwned;
            _salvagePlate.color = isExpensive ? _expensivePlateColor : _availablePlateColor;
            _salvageTitle.text = isOwned ? "Owned" : "Salvage";
            _salvageTitle.color = textColor;
            _price.color = textColor;
            _priceRow.SetActive(!isOwned);
        }

        public void PlayRefusal() => _refusal.Play();

        private void OnSalvageClicked() => SalvageRequested?.Invoke(_relic);
    }
}
