using UnityEngine;
using UnityEngine.EventSystems;

namespace Bigico.Game
{
    /// <summary>A UI button that reports whether a finger is currently holding it. Used for Fire.</summary>
    public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public bool IsHeld { get; private set; }

        public void OnPointerDown(PointerEventData eventData)
        {
            IsHeld = true;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            IsHeld = false;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            IsHeld = false;
        }

        private void OnDisable()
        {
            IsHeld = false;
        }
    }
}
