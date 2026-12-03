using UnityEngine;

namespace BIGICO
{
    public class BibggSafeZoneController : MonoBehaviour
    {
        public float startRadius = 90f;
        public float minRadius = 12f;
        public float shrinkSpeed = 1.2f;
        public Transform zoneVisual;

        private float currentRadius;

        private void Awake()
        {
            currentRadius = startRadius;
            if (zoneVisual == null)
            {
                GameObject obj = GameObject.Find("SafeZone_Boundary_Ring");
                if (obj != null) zoneVisual = obj.transform;
            }
            SyncVisual();
        }

        private void Update()
        {
            if (currentRadius > minRadius)
            {
                currentRadius = Mathf.Max(minRadius, currentRadius - shrinkSpeed * Time.deltaTime);
                SyncVisual();
            }
        }

        private void SyncVisual()
        {
            if (zoneVisual != null)
            {
                Vector3 s = zoneVisual.localScale;
                s.x = currentRadius * 2f;
                s.z = currentRadius * 2f;
                zoneVisual.localScale = s;
            }
        }
    }
}
