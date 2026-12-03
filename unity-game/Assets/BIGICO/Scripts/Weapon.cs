using System;
using System.Collections;
using UnityEngine;

namespace Bigico.Game
{
    /// <summary>A simple hitscan rifle with a magazine, reserve ammo and reload. Used by the player and bots.</summary>
    public class Weapon : MonoBehaviour
    {
        [SerializeField] private Transform aimOrigin;
        [SerializeField] private float damage = 20f;
        [SerializeField] private float range = 80f;
        [SerializeField] private float fireInterval = 0.12f;
        [SerializeField] private int magazineSize = 30;
        [SerializeField] private int startReserveAmmo = 90;
        [SerializeField] private float reloadTime = 1.6f;
        [SerializeField] private LayerMask hitMask = ~0;

        private float nextFireTime;
        private bool reloading;

        public int AmmoInMagazine { get; private set; }
        public int ReserveAmmo { get; private set; }
        public bool IsReloading => reloading;

        public event Action Changed;

        private void Awake()
        {
            AmmoInMagazine = magazineSize;
            ReserveAmmo = startReserveAmmo;
            if (aimOrigin == null) aimOrigin = transform;
        }

        /// <summary>Fires one shot in the given direction if allowed. Returns true if a shot was fired.</summary>
        public bool TryFire(Vector3 direction)
        {
            if (reloading || Time.time < nextFireTime) return false;

            if (AmmoInMagazine <= 0)
            {
                Reload();
                return false;
            }

            nextFireTime = Time.time + fireInterval;
            AmmoInMagazine--;

            Vector3 origin = aimOrigin.position;
            if (Physics.Raycast(origin, direction, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
            {
                Health target = hit.collider.GetComponentInParent<Health>();
                if (target != null && target.transform.root != transform.root)
                {
                    target.TakeDamage(damage);
                }
                Debug.DrawLine(origin, hit.point, Color.yellow, 0.1f);
            }
            else
            {
                Debug.DrawRay(origin, direction * range, Color.yellow, 0.1f);
            }

            Changed?.Invoke();
            return true;
        }

        /// <summary>Hook this to the Reload button's OnClick.</summary>
        public void Reload()
        {
            if (reloading || AmmoInMagazine >= magazineSize || ReserveAmmo <= 0) return;
            StartCoroutine(ReloadRoutine());
        }

        public void AddAmmo(int amount)
        {
            if (amount <= 0) return;
            ReserveAmmo += amount;
            Changed?.Invoke();
        }

        private IEnumerator ReloadRoutine()
        {
            reloading = true;
            Changed?.Invoke();
            yield return new WaitForSeconds(reloadTime);

            int needed = magazineSize - AmmoInMagazine;
            int taken = Mathf.Min(needed, ReserveAmmo);
            AmmoInMagazine += taken;
            ReserveAmmo -= taken;
            reloading = false;
            Changed?.Invoke();
        }

        private void OnDisable()
        {
            reloading = false;
        }
    }
}
