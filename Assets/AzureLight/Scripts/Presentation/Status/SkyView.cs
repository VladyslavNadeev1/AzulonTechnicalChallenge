using AzureLight.Core;
using UnityEngine;

namespace AzureLight.Presentation
{
    public sealed class SkyView : MonoBehaviour
    {
        private const float BrightestNight = 0.4f;

        [SerializeField] private Fader _dawn;

        public void Refresh(GameSession session)
        {
            var progress = Mathf.Clamp01((float)session.Horizon.Reach / session.DawnRadiance);
            _dawn.FadeTo(session.DawnBroke ? 1f : progress * progress * BrightestNight);
        }
    }
}
