using UnityEngine;

namespace BIGICO
{
    public class FreeFireCamera : MonoBehaviour
    {
        [Header("Target & Shoulder Offset")]
        public Transform target;
        public Vector3 normalShoulderOffset = new Vector3(0.85f, 1.65f, -3.6f);
        public Vector3 sprintShoulderOffset = new Vector3(0.75f, 1.75f, -4.4f);
        public Vector3 crouchShoulderOffset = new Vector3(0.85f, 1.15f, -3.3f);
        public Vector3 aimShoulderOffset = new Vector3(0.95f, 1.55f, -2.1f);

        [Header("Field of View")]
        public float normalFOV = 60f;
        public float sprintFOV = 68f;
        public float aimFOV = 42f;
        public float fovSmoothSpeed = 10f;

        [Header("Rotation & Smoothing")]
        public float sensitivityX = 2.2f;
        public float sensitivityY = 1.8f;
        public float minPitch = -35f;
        public float maxPitch = 70f;
        public float positionSmoothSpeed = 14f;
        public float collisionRadius = 0.25f;
        public LayerMask obstacleMask = ~0;

        public LookPad lookPad;

        private float yaw;
        private float pitch = 12f;
        private bool isAiming;
        private Camera cam;
        private FreeFirePlayerController playerController;

        private void Awake()
        {
            cam = GetComponent<Camera>();
            if (cam == null)
            {
                cam = Camera.main;
            }

            if (target != null)
            {
                playerController = target.GetComponent<FreeFirePlayerController>();
                yaw = target.eulerAngles.y;
            }
        }

        public void SetAiming(bool aiming)
        {
            isAiming = aiming;
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
                if (playerObj != null)
                {
                    target = playerObj.transform;
                    playerController = target.GetComponent<FreeFirePlayerController>();
                }
                return;
            }

            ReadLookInput();
            UpdateCameraTransform();
            UpdateFOV();
        }

        private void ReadLookInput()
        {
            float dx = 0f;
            float dy = 0f;

            if (lookPad != null)
            {
                dx += lookPad.LookDelta.x;
                dy += lookPad.LookDelta.y;
            }

            if (Input.GetMouseButton(1))
            {
                dx += Input.GetAxis("Mouse X") * 4f;
                dy += Input.GetAxis("Mouse Y") * 4f;
            }

            yaw += dx * sensitivityX;
            pitch -= dy * sensitivityY;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        private void UpdateCameraTransform()
        {
            Vector3 desiredOffset = normalShoulderOffset;

            if (isAiming)
            {
                desiredOffset = aimShoulderOffset;
            }
            else if (playerController != null && playerController.IsSprinting)
            {
                desiredOffset = sprintShoulderOffset;
            }
            else if (playerController != null && playerController.IsCrouching)
            {
                desiredOffset = crouchShoulderOffset;
            }

            Quaternion camRot = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 pivot = target.position + Vector3.up * 1.1f;
            Vector3 desiredPos = pivot + camRot * desiredOffset;

            Vector3 toDesired = desiredPos - pivot;
            float dist = toDesired.magnitude;
            if (dist > 0.05f)
            {
                if (Physics.SphereCast(pivot, collisionRadius, toDesired.normalized, out RaycastHit hit, dist, obstacleMask, QueryTriggerInteraction.Ignore))
                {
                    desiredPos = pivot + toDesired.normalized * Mathf.Max(0.4f, hit.distance - collisionRadius);
                }
            }

            transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * positionSmoothSpeed);
            transform.rotation = Quaternion.Slerp(transform.rotation, camRot, Time.deltaTime * (positionSmoothSpeed * 1.2f));
        }

        private void UpdateFOV()
        {
            if (cam == null) return;

            float targetFov = normalFOV;
            if (isAiming)
            {
                targetFov = aimFOV;
            }
            else if (playerController != null && playerController.IsSprinting)
            {
                targetFov = sprintFOV;
            }

            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFov, Time.deltaTime * fovSmoothSpeed);
        }
    }
}
