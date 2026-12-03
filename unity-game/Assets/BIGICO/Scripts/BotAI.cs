using UnityEngine;

namespace Bigico.Game
{
    /// <summary>
    /// Very simple enemy: wanders inside the arena, and when it can see the player it chases and shoots.
    /// It walks in straight lines (no pathfinding yet), so keep the stage 1 map open.
    /// </summary>
    [RequireComponent(typeof(Health), typeof(CharacterController))]
    public class BotAI : MonoBehaviour
    {
        [SerializeField] private Weapon weapon;
        [SerializeField] private Transform eye;
        [SerializeField] private float moveSpeed = 3.5f;
        [SerializeField] private float turnSpeed = 6f;
        [SerializeField] private float sightRange = 40f;
        [SerializeField] private float attackRange = 25f;
        [SerializeField] private float aimErrorDegrees = 6f;
        [SerializeField] private float gravity = -20f;

        private Health self;
        private CharacterController controller;
        private Health target;
        private Vector3 arenaCenter;
        private float arenaRadius = 100f;
        private Vector3 wanderPoint;
        private float nextWanderTime;
        private float verticalVelocity;

        private void Awake()
        {
            self = GetComponent<Health>();
            controller = GetComponent<CharacterController>();
            if (eye == null) eye = transform;
        }

        public void Init(Health player, Vector3 center, float radius)
        {
            target = player;
            arenaCenter = center;
            arenaRadius = radius;
            PickWanderPoint();
        }

        private void Update()
        {
            if (self.IsDead) return;

            Vector3 desiredDirection = Vector3.zero;
            bool seesTarget = false;

            if (target != null && !target.IsDead)
            {
                Vector3 toTarget = target.transform.position - transform.position;
                toTarget.y = 0f;
                float distance = toTarget.magnitude;
                seesTarget = distance <= sightRange && HasLineOfSight();

                if (seesTarget)
                {
                    if (distance > attackRange * 0.6f) desiredDirection = toTarget.normalized;
                    FaceTowards(toTarget);
                    if (distance <= attackRange) ShootAtTarget();
                }
            }

            if (!seesTarget)
            {
                if (Time.time >= nextWanderTime || FlatDistance(transform.position, wanderPoint) < 1.5f)
                {
                    PickWanderPoint();
                }
                Vector3 toPoint = wanderPoint - transform.position;
                toPoint.y = 0f;
                desiredDirection = toPoint.normalized;
                FaceTowards(toPoint);
            }

            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            verticalVelocity += gravity * Time.deltaTime;
            controller.Move((desiredDirection * moveSpeed + Vector3.up * verticalVelocity) * Time.deltaTime);
        }

        private bool HasLineOfSight()
        {
            Vector3 from = eye.position;
            Vector3 to = target.transform.position + Vector3.up * 1f;
            if (Physics.Linecast(from, to, out RaycastHit hit, ~0, QueryTriggerInteraction.Ignore))
            {
                return hit.transform.root == target.transform.root;
            }
            return true;
        }

        private void ShootAtTarget()
        {
            if (weapon == null) return;
            Vector3 aimPoint = target.transform.position + Vector3.up * 1f;
            Vector3 direction = (aimPoint - eye.position).normalized;
            direction = Quaternion.Euler(
                Random.Range(-aimErrorDegrees, aimErrorDegrees),
                Random.Range(-aimErrorDegrees, aimErrorDegrees),
                0f) * direction;
            weapon.TryFire(direction);
        }

        private void FaceTowards(Vector3 flatDirection)
        {
            if (flatDirection.sqrMagnitude < 0.001f) return;
            Quaternion wanted = Quaternion.LookRotation(flatDirection.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, wanted, turnSpeed * Time.deltaTime);
        }

        private void PickWanderPoint()
        {
            Vector2 offset = Random.insideUnitCircle * arenaRadius;
            wanderPoint = new Vector3(arenaCenter.x + offset.x, transform.position.y, arenaCenter.z + offset.y);
            nextWanderTime = Time.time + Random.Range(4f, 8f);
        }

        private static float FlatDistance(Vector3 a, Vector3 b)
        {
            a.y = 0f;
            b.y = 0f;
            return Vector3.Distance(a, b);
        }
    }
}
