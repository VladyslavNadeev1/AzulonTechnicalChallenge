using System;
using System.Collections.Generic;
using System.Text;
using AzureLight.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AzureLight.Presentation
{
    public sealed class NightReportView : MonoBehaviour
    {
        public event Action Closed;

        private readonly StringBuilder _builder = new();

        [SerializeField] private Modal _modal;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _radiance;
        [SerializeField] private GameObject _relicsLine;
        [SerializeField] private TMP_Text _relics;
        [SerializeField] private GameObject _shipLine;
        [SerializeField] private TMP_Text _shipOutcome;
        [SerializeField] private TMP_Text _ship;
        [SerializeField] private TMP_Text _total;
        [SerializeField] private TMP_Text _reveal;
        [SerializeField] private Button _continueButton;
        [SerializeField] private TMP_Text _continueTitle;
        [SerializeField] private Color _earnedColor = Color.yellow;
        [SerializeField] private Color _missedColor = Color.gray;

        public void Initialize() => _continueButton.onClick.AddListener(OnContinueClicked);

        public void Show(NightReport report)
        {
            _title.SetText("Night {0} is over", report.Night);
            _radiance.SetText("+{0}", report.Radiance);
            _relicsLine.SetActive(report.RelicEmbers > 0);
            _relics.SetText("+{0}", report.RelicEmbers);
            _total.SetText("+{0}", report.TotalEmbers);
            _continueTitle.text = report.DawnBroke ? "Watch the horizon" : "Next night";
            ShowShip(report);
            ShowRevealedWaters(report.RevealedWaters);
            _modal.Show();
        }

        private void ShowShip(NightReport report)
        {
            _shipLine.SetActive(report.Ship != null);
            if (report.Ship == null)
            {
                return;
            }

            _shipOutcome.text = report.ShipGuided
                ? $"{report.Ship.DisplayName} came home safely"
                : $"{report.Ship.DisplayName} sailed past in the dark";
            _ship.SetText("+{0}", report.ShipEmbers);
            _ship.color = report.ShipGuided ? _earnedColor : _missedColor;
        }

        private void ShowRevealedWaters(IReadOnlyList<IWater> waters)
        {
            _reveal.gameObject.SetActive(waters.Count > 0);
            _builder.Clear().Append("New waters revealed: ");
            for (var i = 0; i < waters.Count; i++)
            {
                _builder.Append(i == 0 ? "the " : ", the ").Append(waters[i].DisplayName);
            }

            _reveal.text = _builder.ToString();
        }

        private void OnContinueClicked()
        {
            _modal.Hide();
            Closed?.Invoke();
        }
    }
}
