using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AzureLight.Presentation
{
    public sealed class DawnView : MonoBehaviour
    {
        public event Action RestartRequested;

        [SerializeField] private Modal _modal;
        [SerializeField] private TMP_Text _rank;
        [SerializeField] private TMP_Text _summary;
        [SerializeField] private Button _restartButton;

        public void Initialize() => _restartButton.onClick.AddListener(OnRestartClicked);

        public void Show(string rankTitle, int nights, int relicCount, int relicTotal)
        {
            _rank.text = rankTitle;
            _summary.SetText("{0} nights, {1} of {2} relics found", nights, relicCount, relicTotal);
            _modal.Show();
        }

        private void OnRestartClicked() => RestartRequested?.Invoke();
    }
}
