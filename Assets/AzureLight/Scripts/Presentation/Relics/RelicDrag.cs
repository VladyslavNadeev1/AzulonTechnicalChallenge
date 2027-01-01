using System;
using AzureLight.Content;
using UnityEngine;
using UnityEngine.UI;

namespace AzureLight.Presentation
{
    public sealed class RelicDrag : MonoBehaviour
    {
        public event Action<RelicDefinition, int> DroppedOnSocket;

        public event Action<RelicDefinition> DroppedOutside;

        [SerializeField] private Image _ghost;

        private RelicDefinition _relic;

        public bool IsActive => _relic != null;

        public void Begin(RelicDefinition relic, Vector2 screenPosition)
        {
            _relic = relic;
            _ghost.sprite = relic.Icon;
            gameObject.SetActive(true);
            Move(screenPosition);
        }

        public void Move(Vector2 screenPosition) => transform.position = screenPosition;

        public void DropOn(int socket)
        {
            if (IsActive)
            {
                DroppedOnSocket?.Invoke(Release(), socket);
            }
        }

        public void End()
        {
            if (IsActive)
            {
                DroppedOutside?.Invoke(Release());
            }
        }

        private RelicDefinition Release()
        {
            var relic = _relic;
            _relic = null;
            gameObject.SetActive(false);
            return relic;
        }
    }
}
