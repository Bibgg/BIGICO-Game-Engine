using UnityEngine;
using UnityEngine.EventSystems;

namespace Bigico.Game
{
    /// <summary>
    /// On-screen movement joystick. Put this on a UI Image (the background).
    /// The background pivot must be centered, and the handle must be a child anchored at the center.
    /// Works with both the old and the new Input System through the UI EventSystem.
    /// </summary>
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField] private float radius = 100f;

        /// <summary>Stick position, each axis from -1 to 1.</summary>
        public Vector2 Value { get; private set; }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (background == null) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    background, eventData.position, eventData.pressEventCamera, out Vector2 local))
            {
                return;
            }

            Vector2 clamped = Vector2.ClampMagnitude(local, radius);
            if (handle != null) handle.anchoredPosition = clamped;
            Value = clamped / radius;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Value = Vector2.zero;
            if (handle != null) handle.anchoredPosition = Vector2.zero;
        }
    }
}
