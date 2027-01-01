using UnityEngine;

namespace AzureLight.Presentation
{
    public sealed class Fader : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private float _seconds = 0.5f;

        private float _from;
        private float _target;

        public void FadeTo(float alpha)
        {
            if (Mathf.Approximately(alpha, _target))
            {
                return;
            }

            StopAllCoroutines();
            _from = _group.alpha;
            _target = alpha;
            StartCoroutine(Timeline.Run(_seconds, Step));
        }

        private void Step(float progress) => _group.alpha = Mathf.SmoothStep(_from, _target, progress);
    }
}
