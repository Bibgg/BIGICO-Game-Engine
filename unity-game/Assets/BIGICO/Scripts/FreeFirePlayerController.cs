using UnityEngine;

namespace BIGICO
{
    [RequireComponent(typeof(CharacterController))]
    public class FreeFirePlayerController : MonoBehaviour
    {
        [Header("Movement Speeds")]
        public float walkSpeed = 3.2f;
        public float jogSpeed = 6.2f;
        public float sprintSpeed = 9.8f;
        public float crouchSpeed = 2.5f;
        public float rotationSmoothTime = 0.08f;

        [Header("Jump & Gravity")]
        public float jumpForce = 7.2f;
        public float gravity = -19.6f;
        public float groundedStickForce = -2.5f;

        [Header("Crouch Settings")]
        public float standingHeight = 1.85f;
        public float crouchHeight = 1.05f;
        public float crouchTransitionSpeed = 12f;

        [Header("References")]
        public Transform cameraTransform;
        public VirtualJoystick moveJoystick;

        public enum MoveState
        {
            Idle,
            Walk,
            Jog,
            Sprint,
            Crouch
        }

        public MoveState CurrentState { get; private set; } = MoveState.Idle;
        public bool IsCrouching { get; private set; }
        public bool IsSprinting { get; private set; }
        public bool IsGrounded => controller.isGrounded;
        public float NormalizedSpeed { get; private set; }

        private CharacterController controller;
        private Vector3 velocity;
        private float turnSmoothVelocity;
        private bool sprintRequested;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            controller.height = standingHeight;
            controller.center = new Vector3(0f, standingHeight * 0.5f, 0f);

            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }
        }

        private void Update()
        {
            HandleKeyboardShortcuts();
            ApplyGravity();
            MoveCharacter();
            UpdateCrouchHeight();
        }

        public void SetSprint(bool active)
        {
            sprintRequested = active;
            if (active && IsCrouching)
            {
                IsCrouching = false;
            }
        }

        public void ToggleSprint()
        {
            SetSprint(!IsSprinting);
        }

        public void ToggleCrouch()
        {
            IsCrouching = !IsCrouching;
            if (IsCrouching)
            {
                sprintRequested = false;
                IsSprinting = false;
            }
        }

        public void Jump()
        {
            if (controller.isGrounded)
            {
                if (IsCrouching)
                {
                    IsCrouching = false;
                }
                velocity.y = jumpForce;
            }
        }

        private void HandleKeyboardShortcuts()
        {
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            if ((Mathf.Abs(h) > 0.01f || Mathf.Abs(v) > 0.01f) && moveJoystick == null)
            {
                // Keyboard fallback when no touch joystick is assigned
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                Jump();
            }

            if (Input.GetKeyDown(KeyCode.C) || Input.GetKeyDown(KeyCode.LeftControl))
            {
                ToggleCrouch();
            }

            if (Input.GetKey(KeyCode.LeftShift))
            {
                SetSprint(true);
            }
            else if (Input.GetKeyUp(KeyCode.LeftShift))
            {
                SetSprint(false);
            }
        }

        private void ApplyGravity()
        {
            if (controller.isGrounded && velocity.y < 0f)
            {
                velocity.y = groundedStickForce;
            }
            else
            {
                velocity.y += gravity * Time.deltaTime;
            }
        }

        private void MoveCharacter()
        {
            Vector2 input = Vector2.zero;
            if (moveJoystick != null)
            {
                input = new Vector2(moveJoystick.Horizontal, moveJoystick.Vertical);
            }

            if (input.sqrMagnitude < 0.001f)
            {
                input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            }

            float magnitude = Mathf.Clamp01(input.magnitude);
            Vector3 direction = new Vector3(input.x, 0f, input.y).normalized;

            float targetSpeed = 0f;
            IsSprinting = false;

            if (magnitude > 0.05f)
            {
                float baseYaw = cameraTransform != null ? cameraTransform.eulerAngles.y : transform.eulerAngles.y;
                float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + baseYaw;
                float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, rotationSmoothTime);
                transform.rotation = Quaternion.Euler(0f, angle, 0f);

                Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

                if (IsCrouching)
                {
                    targetSpeed = crouchSpeed * magnitude;
                    CurrentState = MoveState.Crouch;
                }
                else if (sprintRequested && magnitude > 0.35f)
                {
                    targetSpeed = sprintSpeed;
                    IsSprinting = true;
                    CurrentState = MoveState.Sprint;
                }
                else if (magnitude > 0.65f)
                {
                    targetSpeed = jogSpeed * magnitude;
                    CurrentState = MoveState.Jog;
                }
                else
                {
                    targetSpeed = walkSpeed * (magnitude / 0.65f);
                    CurrentState = MoveState.Walk;
                }

                Vector3 totalMove = moveDir.normalized * targetSpeed + new Vector3(0f, velocity.y, 0f);
                controller.Move(totalMove * Time.deltaTime);
            }
            else
            {
                IsSprinting = false;
                CurrentState = IsCrouching ? MoveState.Crouch : MoveState.Idle;
                controller.Move(new Vector3(0f, velocity.y, 0f) * Time.deltaTime);
            }

            NormalizedSpeed = Mathf.Clamp01(targetSpeed / sprintSpeed);
        }

        private void UpdateCrouchHeight()
        {
            float targetHeight = IsCrouching ? crouchHeight : standingHeight;
            if (!Mathf.Approximately(controller.height, targetHeight))
            {
                controller.height = Mathf.Lerp(controller.height, targetHeight, Time.deltaTime * crouchTransitionSpeed);
                controller.center = new Vector3(0f, controller.height * 0.5f, 0f);
            }
        }
    }
}
