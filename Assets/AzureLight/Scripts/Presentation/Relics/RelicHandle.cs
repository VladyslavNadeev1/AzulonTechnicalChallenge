using System;
using AzureLight.Content;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AzureLight.Presentation
{
    public sealed class RelicHandle : MonoBehaviour,
        IPointerEnterHandler, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public event Action<RelicDefinition> Hovered;

        public event Action<RelicDefinition> Clicked;

        private RelicDrag _drag;

        public RelicDefinition Relic { get; private set; }

        public void Initialize(RelicDrag drag) => _drag = drag;

        public void Hold(RelicDefinition relic) => Relic = relic;

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (Relic != null && !_drag.IsActive)
            {
                Hovered?.Invoke(Relic);
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (Relic != null && !eventData.dragging && eventData.button == PointerEventData.InputButton.Left)
            {
                Clicked?.Invoke(Relic);
            }
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (Relic == null || eventData.button != PointerEventData.InputButton.Left)
            {
                eventData.pointerDrag = null;
                return;
            }

            _drag.Begin(Relic, eventData.position);
        }

        public void OnDrag(PointerEventData eventData) => _drag.Move(eventData.position);

        public void OnEndDrag(PointerEventData eventData) => _drag.End();
    }
}
