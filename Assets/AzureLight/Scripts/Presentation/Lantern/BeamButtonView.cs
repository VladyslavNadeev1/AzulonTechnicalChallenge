using System;
using AzureLight.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AzureLight.Presentation
{
    public sealed class BeamButtonView : MonoBehaviour
    {
        public event Action Clicked;

        private const string EmptyLanternHint = "Place a relic in the lantern first";
        private const string DawnHint = "The sun will take it from here";

        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _hint;

        public void Initialize() => _button.onClick.AddListener(OnClicked);

        public void Lock() => _button.interactable = false;

        public void Refresh(GameSession session)
        {
            _button.interactable = session.CanLightBeam;
            if (session.CanLightBeam)
            {
                _hint.SetText("End the night, earn {0} embers", session.Beam.Radiance);
            }
            else
            {
                _hint.text = session.DawnBroke ? DawnHint : EmptyLanternHint;
            }
        }

        private void OnClicked() => Clicked?.Invoke();
    }
}
