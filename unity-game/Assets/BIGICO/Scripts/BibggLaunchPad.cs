using UnityEngine;

namespace BIGICO
{
    public class BibggLaunchPad : MonoBehaviour
    {
        public float launchUpwardForce = 14.5f;
        public float launchForwardBoost = 6.5f;
        public float cooldown = 0.6f;

        private float lastLaunchTime = -10f;

        private void OnTriggerEnter(Collider other)
        {
            TryLaunch(other.gameObject);
        }

        private void OnCollisionEnter(Collision collision)
        {
            TryLaunch(collision.gameObject);
        }

        private void TryLaunch(GameObject target)
        {
            if (Time.time - lastLaunchTime < cooldown) return;

            CharacterController cc = target.GetComponent<CharacterController>();
            if (cc != null)
            {
                lastLaunchTime = Time.time;
                Vector3 boost = transform.forward * launchForwardBoost + Vector3.up * launchUpwardForce;
                cc.Move(boost * Time.deltaTime * 12f);
                return;
            }

            Rigidbody rb = target.GetComponent<Rigidbody>();
            if (rb != null)
            {
                lastLaunchTime = Time.time;
                rb.AddForce(transform.forward * launchForwardBoost + Vector3.up * launchUpwardForce, ForceMode.VelocityChange);
            }
        }
    }
}
