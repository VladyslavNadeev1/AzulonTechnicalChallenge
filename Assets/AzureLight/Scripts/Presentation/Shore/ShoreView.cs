using System;
using System.Collections.Generic;
using AzureLight.Content;
using AzureLight.Core;
using UnityEngine;

namespace AzureLight.Presentation
{
    public sealed class ShoreView : MonoBehaviour
    {
        public event Action<RelicDefinition> SalvageRequested;

        private readonly List<WaterSectionView> _sections = new();
        private readonly Dictionary<RelicDefinition, RelicCardView> _cards = new();

        [SerializeField] private Transform _list;
        [SerializeField] private WaterSectionView _sectionPrefab;
        [SerializeField] private RelicCardView _cardPrefab;

        public void Initialize(GameCatalog catalog)
        {
            for (var i = 0; i < catalog.Waters.Count; i++)
            {
                var section = Instantiate(_sectionPrefab, _list);
                section.Initialize(catalog.Waters[i]);
                _sections.Add(section);
                FillSection(section, catalog.Relics);
            }
        }

        public Transform IconOf(RelicDefinition relic) => _cards[relic].Icon;

        public void PlayRefusal(RelicDefinition relic) => _cards[relic].PlayRefusal();

        public void Refresh(GameSession session)
        {
            for (var i = 0; i < _sections.Count; i++)
            {
                _sections[i].Refresh(session.Horizon.IsRevealed(_sections[i].Water));
            }

            foreach (var pair in _cards)
            {
                pair.Value.Refresh(session.Shore.StatusOf(pair.Key));
            }
        }

        private void FillSection(WaterSectionView section, IReadOnlyList<RelicDefinition> relics)
        {
            for (var i = 0; i < relics.Count; i++)
            {
                if (relics[i].Water != section.Water)
                {
                    continue;
                }

                var card = section.AddRelic(relics[i], _cardPrefab);
                card.SalvageRequested += OnSalvageRequested;
                _cards.Add(relics[i], card);
            }
        }

        private void OnSalvageRequested(RelicDefinition relic) => SalvageRequested?.Invoke(relic);
    }
}
