using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AzureLight.Presentation
{
    public sealed class HoverScale : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private const float Seconds = 0.1f;

        [SerializeField] private Selectable _selectable;
        [SerializeField] private float _hoveredScale = 1.05f;

        private float _from;
        private float _target = 1f;

        private bool IsAvailable => _selectable == null || _selectable.IsInteractable();

        private void OnDisable()
        {
            _target = 1f;
            transform.localScale = Vector3.one;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (IsAvailable)
            {
                ScaleTo(_hoveredScale);
            }
        }

        public void OnPointerExit(PointerEventData eventData) => ScaleTo(1f);

        private void ScaleTo(float scale)
        {
            StopAllCoroutines();
            _from = transform.localScale.x;
            _target = scale;
            StartCoroutine(Timeline.Run(Seconds, Step));
        }

        private void Step(float progress) =>
            transform.localScale = Vector3.one * Mathf.SmoothStep(_from, _target, progress);
    }
}
