using UnityEngine;

namespace SeekHouse.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class BasicPlayerController : MonoBehaviour
    {
        [Header("Movement")]
        public float walkSpeed = 4f;
        public float runSpeed = 6f;
        public float jumpHeight = 1.5f;
        public float gravity = -20f;

        [Header("Camera")]
        public Transform playerCamera;
        public float mouseSensitivity = 2f;
        public float mobileSensitivity = 0.15f;

        [Header("Systems")]
        public StaminaSystem stamina;
        public CrouchSystem crouch;

        private CharacterController controller;

        private float verticalVelocity;
        private float cameraPitch;

        private Vector2 moveInput;
        private Vector2 lookInput;

        private bool runPressed;
        private bool jumpPressed;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();

            if (stamina == null)
                stamina = GetComponent<StaminaSystem>();

            if (crouch == null)
                crouch = GetComponent<CrouchSystem>();
        }

        private void Update()
        {
            ReadKeyboardInput();
            UpdateMovement();
            UpdateCamera();
        }

        private void ReadKeyboardInput()
        {
            moveInput = new Vector2(
                Input.GetAxisRaw("Horizontal"),
                Input.GetAxisRaw("Vertical")
            );

            moveInput = Vector2.ClampMagnitude(moveInput, 1f);

            runPressed = Input.GetKey(KeyCode.LeftShift);

            if (Input.GetKeyDown(KeyCode.Space))
                jumpPressed = true;

            lookInput += new Vector2(
                Input.GetAxis("Mouse X"),
                Input.GetAxis("Mouse Y")
            ) * mouseSensitivity;
        }

        private void UpdateMovement()
        {
            bool isCrouching =
                crouch != null && crouch.IsCrouching;

            bool canRun =
                runPressed &&
                !isCrouching &&
                moveInput.y > 0f &&
                (stamina == null || stamina.CanSprint());

            if (stamina != null)
                stamina.SetSprinting(canRun);

            float speed = canRun ? runSpeed : walkSpeed;

            if (isCrouching)
                speed *= 0.5f;

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;

            if (controller.isGrounded && jumpPressed)
            {
                verticalVelocity =
                    Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

            jumpPressed = false;

            verticalVelocity += gravity * Time.deltaTime;

            Vector3 direction =
                transform.right * moveInput.x +
                transform.forward * moveInput.y;

            Vector3 velocity = direction * speed;
            velocity.y = verticalVelocity;

            controller.Move(velocity * Time.deltaTime);
        }

        private void UpdateCamera()
        {
            if (playerCamera == null)
                return;

            transform.Rotate(
                Vector3.up * lookInput.x
            );

            cameraPitch -= lookInput.y;
            cameraPitch = Mathf.Clamp(
                cameraPitch, -85f, 85f
            );

            playerCamera.localRotation =
                Quaternion.Euler(cameraPitch, 0f, 0f);

            lookInput = Vector2.zero;
        }

        public void SetMobileMove(Vector2 value)
        {
            moveInput = Vector2.ClampMagnitude(value, 1f);
        }

        public void SetMobileLook(Vector2 value)
        {
            lookInput += value * mobileSensitivity;
        }

        public void SetRun(bool value)
        {
            runPressed = value;
        }

        public void Jump()
        {
            jumpPressed = true;
        }

        public void SetCrouch(bool value)
        {
            if (crouch != null)
                crouch.SetCrouching(value);
        }

        private void OnDisable()
        {
            if (stamina != null)
                stamina.SetSprinting(false);

            runPressed = false;
            jumpPressed = false;
        }
    }
}
