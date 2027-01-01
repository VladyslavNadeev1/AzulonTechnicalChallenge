using UnityEngine;

namespace AzureLight.Presentation
{
    public sealed class Modal : MonoBehaviour
    {
        private const float Seconds = 0.3f;
        private const float HiddenScale = 0.94f;

        [SerializeField] private CanvasGroup _group;
        [SerializeField] private RectTransform _card;

        public void Show()
        {
            gameObject.SetActive(true);
            _group.blocksRaycasts = true;
            _group.interactable = true;
            StopAllCoroutines();
            StartCoroutine(Timeline.Run(Seconds, Reveal));
        }

        public void Hide()
        {
            _group.blocksRaycasts = false;
            _group.interactable = false;
            StopAllCoroutines();
            StartCoroutine(Timeline.Run(Seconds, Conceal, Collapse));
        }

        private void Reveal(float progress)
        {
            var eased = Mathf.SmoothStep(0f, 1f, progress);
            _group.alpha = eased;
            _card.localScale = Vector3.one * Mathf.Lerp(HiddenScale, 1f, eased);
        }

        private void Conceal(float progress) => Reveal(1f - progress);

        private void Collapse() => gameObject.SetActive(false);
    }
}
