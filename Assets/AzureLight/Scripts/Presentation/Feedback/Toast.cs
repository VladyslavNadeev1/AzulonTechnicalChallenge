using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AzureLight.Presentation
{
    public sealed class Toast : MonoBehaviour
    {
        private const float FadeSeconds = 0.2f;
        private const float ReadingSeconds = 2.4f;

        private readonly WaitForSecondsRealtime _reading = new(ReadingSeconds);

        [SerializeField] private CanvasGroup _group;
        [SerializeField] private Image _frame;
        [SerializeField] private TMP_Text _message;
        [SerializeField] private Color _goodColor = Color.green;
        [SerializeField] private Color _badColor = Color.red;

        public void Show(string message, ToastTone tone)
        {
            _message.text = message;
            _frame.color = tone == ToastTone.Good ? _goodColor : _badColor;
            gameObject.SetActive(true);
            StopAllCoroutines();
            StartCoroutine(Play());
        }

        private IEnumerator Play()
        {
            yield return Timeline.Run(FadeSeconds, FadeIn);
            _reading.Reset();
            yield return _reading;
            yield return Timeline.Run(FadeSeconds, FadeOut);
            gameObject.SetActive(false);
        }

        private void FadeIn(float progress) => _group.alpha = progress;

        private void FadeOut(float progress) => _group.alpha = 1f - progress;
    }
}
