using AzureLight.Content;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AzureLight.Presentation
{
    public sealed class WaterSectionView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _requirement;
        [SerializeField] private GameObject _lock;
        [SerializeField] private Transform _silhouettes;
        [SerializeField] private Transform _cards;
        [SerializeField] private Image _silhouettePrefab;
        [SerializeField] private Color _revealedTitleColor = Color.cyan;
        [SerializeField] private Color _hiddenTitleColor = Color.gray;

        public WaterDefinition Water { get; private set; }

        public void Initialize(WaterDefinition water)
        {
            Water = water;
            _title.text = water.DisplayName.ToUpperInvariant();
            _requirement.SetText("Reach {0} radiance", water.RequiredReach);
        }

        public RelicCardView AddRelic(RelicDefinition relic, RelicCardView cardPrefab)
        {
            Instantiate(_silhouettePrefab, _silhouettes).sprite = relic.Icon;
            var card = Instantiate(cardPrefab, _cards);
            card.Initialize(relic);
            return card;
        }

        public void Refresh(bool isRevealed)
        {
            _title.color = isRevealed ? _revealedTitleColor : _hiddenTitleColor;
            _requirement.gameObject.SetActive(!isRevealed);
            _lock.SetActive(!isRevealed);
            _silhouettes.gameObject.SetActive(!isRevealed);
            _cards.gameObject.SetActive(isRevealed);
        }
    }
}
