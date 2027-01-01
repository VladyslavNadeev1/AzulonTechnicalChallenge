using TMPro;
using UnityEngine;

namespace AzureLight.Presentation
{
    public sealed class CountingText : MonoBehaviour
    {
        private const float Seconds = 0.5f;

        [SerializeField] private TMP_Text _text;

        private int _from;
        private int _shown;

        public int Target { get; private set; }

        public void Show(int value)
        {
            StopAllCoroutines();
            Target = value;
            Write(value);
        }

        public void CountTo(int target)
        {
            if (target == Target)
            {
                return;
            }

            StopAllCoroutines();
            Target = target;
            _from = _shown;
            StartCoroutine(Timeline.Run(Seconds, Step));
        }

        private void Step(float progress)
        {
            var value = Mathf.RoundToInt(Mathf.SmoothStep(_from, Target, progress));
            if (value != _shown)
            {
                Write(value);
            }
        }

        private void Write(int value)
        {
            _shown = value;
            _text.SetText("{0}", value);
        }
    }
}
