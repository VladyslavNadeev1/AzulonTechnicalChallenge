using UnityEngine;
using UnityEngine.UI;

namespace AzureLight.Presentation
{
    public sealed class FlyingIcon : MonoBehaviour
    {
        private const float Seconds = 0.45f;
        private const float LandingScale = 0.8f;

        [SerializeField] private Image _icon;
        [SerializeField] private float _arcHeight = 120f;

        private Vector3 _origin;
        private Transform _destination;

        public void Fly(Sprite sprite, Transform origin, Transform destination)
        {
            _icon.sprite = sprite;
            _origin = origin.position;
            _destination = destination;
            gameObject.SetActive(true);
            StopAllCoroutines();
            StartCoroutine(Timeline.Run(Seconds, Step, Land));
        }

        private void Step(float progress)
        {
            var eased = Mathf.SmoothStep(0f, 1f, progress);
            var lift = Mathf.Sin(eased * Mathf.PI) * _arcHeight * transform.lossyScale.y;
            transform.position = Vector3.Lerp(_origin, _destination.position, eased) + Vector3.up * lift;
            _icon.transform.localScale = Vector3.one * Mathf.Lerp(1f, LandingScale, eased);
        }

        private void Land() => gameObject.SetActive(false);
    }
}
