using UnityEngine;

namespace Bigico.Game
{
    /// <summary>A medkit or ammo box. Needs a Collider set to Is Trigger. The player picks it up by walking into it.</summary>
    public class Pickup : MonoBehaviour
    {
        public enum Kind
        {
            Medkit,
            Ammo
        }

        [SerializeField] private Kind kind = Kind.Medkit;
        [SerializeField] private float healAmount = 40f;
        [SerializeField] private int ammoAmount = 30;

        private void OnTriggerEnter(Collider other)
        {
            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player == null) return;

            if (kind == Kind.Medkit)
            {
                Health health = player.GetComponent<Health>();
                if (health == null || health.Current >= health.Max) return;
                health.Heal(healAmount);
            }
            else
            {
                Weapon weapon = player.GetComponentInChildren<Weapon>();
                if (weapon == null) return;
                weapon.AddAmmo(ammoAmount);
            }

            Destroy(gameObject);
        }
    }
}
