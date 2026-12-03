using UnityEngine;

namespace Bigico.Game
{
    /// <summary>
    /// First-person movement: joystick to walk, look pad to turn, jump with gravity.
    /// Keyboard and mouse also work in the Editor when the old Input Manager is enabled.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private VirtualJoystick joystick;
        [SerializeField] private LookPad lookPad;
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float lookSensitivity = 0.15f;
        [SerializeField] private float jumpHeight = 1.2f;
        [SerializeField] private float gravity = -20f;

        private CharacterController controller;
        private float pitch;
        private float verticalVelocity;
        private bool jumpQueued;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        /// <summary>Hook this to the Jump button's OnClick.</summary>
        public void QueueJump()
        {
            jumpQueued = true;
        }

        private void Update()
        {
            Vector2 look = lookPad != null ? lookPad.Consume() : Vector2.zero;
            Vector2 move = joystick != null ? joystick.Value : Vector2.zero;

#if ENABLE_LEGACY_INPUT_MANAGER
            move += new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (Input.GetKeyDown(KeyCode.Space)) jumpQueued = true;
            if (Input.GetMouseButton(1))
            {
                look += new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 10f;
            }
#endif

            move = Vector2.ClampMagnitude(move, 1f);

            transform.Rotate(0f, look.x * lookSensitivity, 0f);
            pitch = Mathf.Clamp(pitch - look.y * lookSensitivity, -80f, 80f);
            if (cameraPivot != null) cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);

            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            if (jumpQueued && controller.isGrounded) verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumpQueued = false;
            verticalVelocity += gravity * Time.deltaTime;

            Vector3 horizontal = (transform.right * move.x + transform.forward * move.y) * moveSpeed;
            controller.Move((horizontal + Vector3.up * verticalVelocity) * Time.deltaTime);
        }
    }
}
