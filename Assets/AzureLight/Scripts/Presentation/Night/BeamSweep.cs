using System;
using UnityEngine;

namespace AzureLight.Presentation
{
    public sealed class BeamSweep : MonoBehaviour
    {
        private const float FadePortion = 0.18f;

        [SerializeField] private RectTransform _ray;
        [SerializeField] private CanvasGroup _rayGroup;
        [SerializeField] private RectTransform _halo;
        [SerializeField] private float _seconds = 1.7f;
        [SerializeField] private float _startAngle = 215f;
        [SerializeField] private float _endAngle = -35f;
        [SerializeField] private float _haloSwell = 0.5f;

        public void Play(Action finished) => StartCoroutine(Timeline.Run(_seconds, Step, finished));

        private void Step(float progress)
        {
            var visibility = Mathf.Clamp01(Mathf.Min(progress, 1f - progress) / FadePortion);
            _rayGroup.alpha = visibility;
            _ray.localRotation = Quaternion.Euler(0f, 0f, Mathf.SmoothStep(_startAngle, _endAngle, progress));
            _halo.localScale = Vector3.one * (1f + _haloSwell * visibility);
        }
    }
}
