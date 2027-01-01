using UnityEngine;

namespace AzureLight.Presentation
{
    public sealed class Shake : MonoBehaviour
    {
        private const float Cycles = 3f;

        [SerializeField] private RectTransform _target;
        [SerializeField] private float _distance = 10f;
        [SerializeField] private float _seconds = 0.35f;

        private Vector2 _restPosition;
        private bool _isPlaying;

        public void Play()
        {
            if (_isPlaying)
            {
                return;
            }

            _isPlaying = true;
            _restPosition = _target.anchoredPosition;
            StartCoroutine(Timeline.Run(_seconds, Step, Finish));
        }

        private void Step(float progress)
        {
            var offset = Mathf.Sin(progress * Cycles * 2f * Mathf.PI) * _distance * (1f - progress);
            _target.anchoredPosition = _restPosition + Vector2.right * offset;
        }

        private void Finish() => _isPlaying = false;
    }
}
