using UnityEngine;

namespace BIGICO
{
    public class BibggBotPatrol : MonoBehaviour
    {
        public float moveSpeed = 4.5f;
        public float turnSpeed = 5f;
        public float roamRadius = 45f;
        public float waypointReachDistance = 2.0f;

        private Vector3 currentTarget;
        private CharacterController controller;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            PickNewTarget();
        }

        private void Update()
        {
            MoveTowardTarget();
        }

        private void PickNewTarget()
        {
            Vector2 circle = Random.insideUnitCircle * roamRadius;
            float y = transform.position.y;
            currentTarget = new Vector3(circle.x, y, circle.y);
        }

        private void MoveTowardTarget()
        {
            Vector3 toTarget = currentTarget - transform.position;
            toTarget.y = 0f;

            if (toTarget.magnitude <= waypointReachDistance)
            {
                PickNewTarget();
                return;
            }

            Vector3 dir = toTarget.normalized;
            Quaternion desiredRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, Time.deltaTime * turnSpeed);

            Vector3 step = dir * moveSpeed + Physics.gravity * 0.5f;
            if (controller != null)
            {
                controller.Move(step * Time.deltaTime);
            }
            else
            {
                transform.position += dir * moveSpeed * Time.deltaTime;
            }
        }
    }
}
