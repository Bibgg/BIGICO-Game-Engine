using UnityEngine;

namespace Bigico.Game
{
    /// <summary>Fires the player's weapon from the camera while the Fire button is held (or left mouse in the Editor).</summary>
    public class PlayerCombat : MonoBehaviour
    {
        [SerializeField] private Weapon weapon;
        [SerializeField] private Camera playerCamera;
        [SerializeField] private HoldButton fireButton;

        private void Update()
        {
            if (weapon == null || playerCamera == null) return;

            bool fire = fireButton != null && fireButton.IsHeld;
#if ENABLE_LEGACY_INPUT_MANAGER
            fire |= Input.GetMouseButton(0);
            if (Input.GetKeyDown(KeyCode.R)) weapon.Reload();
#endif
            if (fire) weapon.TryFire(playerCamera.transform.forward);
        }
    }
}
