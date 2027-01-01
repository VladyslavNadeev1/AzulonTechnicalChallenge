using UnityEngine;

namespace AzureLight.Presentation
{
    public sealed class FillBar : MonoBehaviour
    {
        [SerializeField] private RectTransform _fill;
        [SerializeField] private float _seconds = 0.6f;

        private float _from;
        private float _target;

        public void FillTo(float portion)
        {
            if (Mathf.Approximately(portion, _target))
            {
                return;
            }

            StopAllCoroutines();
            _from = _fill.anchorMax.x;
            _target = portion;
            StartCoroutine(Timeline.Run(_seconds, Step));
        }

        private void Step(float progress) =>
            _fill.anchorMax = new Vector2(Mathf.SmoothStep(_from, _target, progress), _fill.anchorMax.y);
    }
}
