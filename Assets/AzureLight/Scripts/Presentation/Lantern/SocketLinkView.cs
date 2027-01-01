using UnityEngine;
using UnityEngine.UI;

namespace AzureLight.Presentation
{
    public sealed class SocketLinkView : MonoBehaviour
    {
        [SerializeField] private RectTransform _line;
        [SerializeField] private Image _image;
        [SerializeField] private float _idleThickness = 3f;
        [SerializeField] private float _resonantThickness = 8f;
        [SerializeField] private Color _idleColor = Color.gray;
        [SerializeField] private Color _resonantColor = Color.yellow;

        public void Connect(Vector2 from, Vector2 to)
        {
            var direction = to - from;
            _line.anchoredPosition = (from + to) * 0.5f;
            _line.localRotation = Quaternion.Euler(0f, 0f, Vector2.SignedAngle(Vector2.right, direction));
            _line.sizeDelta = new Vector2(direction.magnitude, _idleThickness);
        }

        public void SetResonant(bool isResonant)
        {
            _image.color = isResonant ? _resonantColor : _idleColor;
            _line.sizeDelta = new Vector2(_line.sizeDelta.x, isResonant ? _resonantThickness : _idleThickness);
        }
    }
}
