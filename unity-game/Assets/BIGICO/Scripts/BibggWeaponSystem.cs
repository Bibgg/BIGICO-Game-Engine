using UnityEngine;

namespace BIGICO
{
    public class BibggWeaponSystem : MonoBehaviour
    {
        public string weaponName = "BIBGG-X9 Rifle";
        public float fireRate = 0.14f;
        public float range = 120f;
        public float damage = 24f;
        public int magazineSize = 30;
        public float reloadTime = 1.6f;

        public int CurrentAmmo { get; private set; }
        public bool IsReloading { get; private set; }

        private float nextFireTime;

        private void Awake()
        {
            CurrentAmmo = magazineSize;
        }

        private void Update()
        {
            if (IsReloading) return;

            if (Input.GetKeyDown(KeyCode.R))
            {
                StartReload();
            }

            if (Input.GetMouseButton(0) || Input.GetKey(KeyCode.F))
            {
                TryFire();
            }
        }

        public void TryFire()
        {
            if (IsReloading) return;
            if (Time.time < nextFireTime) return;

            if (CurrentAmmo <= 0)
            {
                StartReload();
                return;
            }

            nextFireTime = Time.time + fireRate;
            CurrentAmmo--;

            Transform origin = Camera.main != null ? Camera.main.transform : transform;
            if (Physics.Raycast(origin.position, origin.forward, out RaycastHit hit, range))
            {
                Health hp = hit.collider.GetComponentInParent<Health>();
                if (hp != null && hp.gameObject != gameObject)
                {
                    hp.TakeDamage(damage);
                }
            }
        }

        public void StartReload()
        {
            if (IsReloading || CurrentAmmo >= magazineSize) return;
            StartCoroutine(ReloadRoutine());
        }

        private System.Collections.IEnumerator ReloadRoutine()
        {
            IsReloading = true;
            yield return new WaitForSeconds(reloadTime);
            CurrentAmmo = magazineSize;
            IsReloading = false;
        }
    }
}
