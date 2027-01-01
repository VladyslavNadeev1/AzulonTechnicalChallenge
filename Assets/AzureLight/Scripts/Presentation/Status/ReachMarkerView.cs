using UnityEngine;
using UnityEngine.UI;

namespace AzureLight.Presentation
{
    public sealed class ReachMarkerView : MonoBehaviour
    {
        [SerializeField] private RectTransform _marker;
        [SerializeField] private Image _core;
        [SerializeField] private Color _aheadColor = Color.gray;
        [SerializeField] private Color _reachedColor = Color.yellow;

        public void PlaceAt(float portion)
        {
            _marker.anchorMin = new Vector2(portion, _marker.anchorMin.y);
            _marker.anchorMax = new Vector2(portion, _marker.anchorMax.y);
        }

        public void SetReached(bool isReached) => _core.color = isReached ? _reachedColor : _aheadColor;
    }
}
