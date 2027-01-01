using System;
using System.Collections.Generic;
using AzureLight.Content;
using AzureLight.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AzureLight.Presentation
{
    public sealed class StatusBarView : MonoBehaviour
    {
        public event Action RestartRequested;

        private readonly List<ReachMarkerView> _markers = new();

        [SerializeField] private TMP_Text _night;
        [SerializeField] private TMP_Text _goal;
        [SerializeField] private CountingText _embers;
        [SerializeField] private FillBar _reachBar;
        [SerializeField] private FillBar _beamPreviewBar;
        [SerializeField] private Transform _markerRoot;
        [SerializeField] private ReachMarkerView _markerPrefab;
        [SerializeField] private Button _restartButton;

        private GameCatalog _catalog;

        public void Initialize(GameCatalog catalog)
        {
            _catalog = catalog;
            _embers.Show(catalog.StartingEmbers);
            _restartButton.onClick.AddListener(OnRestartClicked);
            for (var i = 0; i < catalog.Waters.Count; i++)
            {
                var marker = Instantiate(_markerPrefab, _markerRoot);
                marker.PlaceAt(PortionOfDawn(catalog.Waters[i].RequiredReach));
                _markers.Add(marker);
            }
        }

        public void Refresh(GameSession session)
        {
            _night.SetText("Night {0}", session.Night);
            _goal.text = DescribeGoal(session.Horizon);
            _embers.CountTo(session.Purse.Amount);
            _reachBar.FillTo(PortionOfDawn(session.Horizon.Reach));
            _beamPreviewBar.FillTo(PortionOfDawn(session.Beam.Radiance));
            for (var i = 0; i < _markers.Count; i++)
            {
                _markers[i].SetReached(session.Horizon.IsRevealed(_catalog.Waters[i]));
            }
        }

        private string DescribeGoal(Horizon horizon)
        {
            for (var i = 0; i < _catalog.Waters.Count; i++)
            {
                var water = _catalog.Waters[i];
                if (!horizon.IsRevealed(water))
                {
                    return $"Best beam {horizon.Reach}. Shine {water.RequiredReach} to reveal the {water.DisplayName}";
                }
            }

            return horizon.Reach < _catalog.DawnRadiance
                ? $"Best beam {horizon.Reach}. Shine {_catalog.DawnRadiance} to bring back the dawn"
                : $"Best beam {horizon.Reach}. The dawn has returned";
        }

        private void OnRestartClicked() => RestartRequested?.Invoke();

        private float PortionOfDawn(int radiance) => Mathf.Clamp01((float)radiance / _catalog.DawnRadiance);
    }
}
