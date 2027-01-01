using System;
using System.Collections;
using UnityEngine;

namespace AzureLight.Presentation
{
    public static class Timeline
    {
        public static IEnumerator Run(float seconds, Action<float> step, Action finished = null)
        {
            for (var elapsed = 0f; elapsed < seconds; elapsed += Time.unscaledDeltaTime)
            {
                step(elapsed / seconds);
                yield return null;
            }

            step(1f);
            finished?.Invoke();
        }
    }
}
