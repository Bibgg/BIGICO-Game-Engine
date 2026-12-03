using UnityEngine;
using UnityEngine.EventSystems;

namespace Bigico.Game
{
    /// <summary>
    /// Invisible touch area (usually the right half of the screen). Dragging on it turns the camera.
    /// Put this on a transparent UI Image that has Raycast Target turned on.
    /// </summary>
    public class LookPad : MonoBehaviour, IDragHandler
    {
        private Vector2 pending;

        public void OnDrag(PointerEventData eventData)
        {
            pending += eventData.delta;
        }

        /// <summary>Returns the drag since the last call, in pixels, and resets it.</summary>
        public Vector2 Consume()
        {
            Vector2 delta = pending;
            pending = Vector2.zero;
            return delta;
        }
    }
}
