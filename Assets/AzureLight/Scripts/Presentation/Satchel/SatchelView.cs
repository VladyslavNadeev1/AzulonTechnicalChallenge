using System;
using System.Collections.Generic;
using AzureLight.Content;
using AzureLight.Core;
using TMPro;
using UnityEngine;

namespace AzureLight.Presentation
{
    public sealed class SatchelView : MonoBehaviour
    {
        public event Action<RelicDefinition> RelicHovered;

        public event Action<RelicDefinition> RelicClicked;

        private readonly List<SatchelSlotView> _slots = new();

        [SerializeField] private TMP_Text _count;
        [SerializeField] private Transform _grid;
        [SerializeField] private SatchelSlotView _slotPrefab;

        public void Initialize(int slotCount, RelicDrag drag)
        {
            for (var i = 0; i < slotCount; i++)
            {
                var slot = Instantiate(_slotPrefab, _grid);
                slot.Initialize(drag);
                slot.Hovered += OnSlotHovered;
                slot.Clicked += OnSlotClicked;
                _slots.Add(slot);
            }
        }

        public Transform SlotAt(int index) => _slots[index].transform;

        public void Refresh(GameSession session)
        {
            var relics = session.Satchel.Relics;
            _count.SetText("{0} / {1} relics", relics.Count, _slots.Count);
            for (var i = 0; i < _slots.Count; i++)
            {
                var relic = i < relics.Count ? relics[i] : null;
                var isPlaced = session.Lantern.SocketOf(relic) != Lantern.NoSocket;
                _slots[i].Refresh(relic?.AsDefinition(), isPlaced);
            }
        }

        private void OnSlotHovered(RelicDefinition relic) => RelicHovered?.Invoke(relic);

        private void OnSlotClicked(RelicDefinition relic) => RelicClicked?.Invoke(relic);
    }
}
