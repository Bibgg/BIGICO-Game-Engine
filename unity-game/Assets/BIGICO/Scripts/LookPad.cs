using UnityEngine;
using UnityEngine.EventSystems;

namespace BIGICO
{
    public class LookPad : MonoBehaviour, IDragHandler
    {
        private Vector2 pending;

        public void OnDrag(PointerEventData eventData)
        {
            pending += eventData.delta;
        }

        // Old API
        public Vector2 Consume()
        {
            Vector2 delta = pending;
            pending = Vector2.zero;
            return delta;
        }

        // Compatibility for FreeFireCamera
        public Vector2 LookDelta
        {
            get
            {
                Vector2 delta = pending;
                pending = Vector2.zero;
                return delta;
            }
        }
    }
}
