using UnityEngine;

namespace AzureLight.Presentation
{
    public sealed class Pulse : MonoBehaviour
    {
        [SerializeField] private float _peakScale = 1.15f;
        [SerializeField] private float _seconds = 0.25f;

        public void Play()
        {
            StopAllCoroutines();
            StartCoroutine(Timeline.Run(_seconds, Step));
        }

        private void Step(float progress) =>
            transform.localScale = Vector3.one * Mathf.Lerp(1f, _peakScale, Mathf.Sin(progress * Mathf.PI));
    }
}
