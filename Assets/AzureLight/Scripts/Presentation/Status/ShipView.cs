using System.Collections.Generic;
using AzureLight.Content;
using AzureLight.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AzureLight.Presentation
{
    public sealed class ShipView : MonoBehaviour
    {
        private readonly List<Image> _pips = new();

        [SerializeField] private Image _frame;
        [SerializeField] private Pulse _arrival;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _message;
        [SerializeField] private TMP_Text _reward;
        [SerializeField] private Transform _pipRow;
        [SerializeField] private Image _pipPrefab;
        [SerializeField] private Color _waitingFrameColor = Color.gray;
        [SerializeField] private Color _guidedFrameColor = Color.green;
        [SerializeField] private Color _unlitPipColor = Color.gray;

        private ShipDefinition _ship;

        public void Refresh(GameSession session)
        {
            var ship = session.ShipLane.Current?.AsDefinition();
            gameObject.SetActive(ship != null);
            if (ship == null)
            {
                return;
            }

            if (_ship != ship)
            {
                ShowShip(ship);
            }

            var litCount = session.Lantern.CountOf(ship.WantedAffinity);
            for (var i = 0; i < ship.WantedCount; i++)
            {
                _pips[i].color = i < litCount ? Color.white : _unlitPipColor;
            }

            _frame.color = session.ShipLane.IsGuidedBy(session.Lantern) ? _guidedFrameColor : _waitingFrameColor;
        }

        private void ShowShip(ShipDefinition ship)
        {
            _ship = ship;
            _name.text = $"{ship.DisplayName} needs {ship.WantedCount} {ship.WantedAffinity.DisplayName}";
            _message.text = ship.Message;
            _reward.SetText("+{0}", ship.Reward);
            while (_pips.Count < ship.WantedCount)
            {
                _pips.Add(Instantiate(_pipPrefab, _pipRow));
            }

            for (var i = 0; i < _pips.Count; i++)
            {
                _pips[i].gameObject.SetActive(i < ship.WantedCount);
                _pips[i].sprite = ship.WantedAffinity.Icon;
            }

            _arrival.Play();
        }
    }
}
