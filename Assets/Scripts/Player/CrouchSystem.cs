
using UnityEngine;

namespace SeekHouse.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class CrouchSystem : MonoBehaviour
    {
        public float standingHeight = 1.8f;
        public float crouchingHeight = 1.0f;
        public float transitionSpeed = 8f;

        public Transform playerCamera;
        public float standingCameraHeight = 1.65f;
        public float crouchingCameraHeight = 0.9f;

        public bool IsCrouching { get; private set; }

        private CharacterController controller;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            controller.height = standingHeight;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.LeftControl))
                SetCrouching(!IsCrouching);

            float targetHeight = IsCrouching
                ? crouchingHeight : standingHeight;

            controller.height = Mathf.Lerp(
                controller.height,
                targetHeight,
                Time.deltaTime * transitionSpeed
            );

            Vector3 center = controller.center;
            center.y = controller.height / 2f;
            controller.center = center;

            if (playerCamera != null)
            {
                Vector3 cameraPosition = playerCamera.localPosition;

                float targetCameraHeight = IsCrouching
                    ? crouchingCameraHeight : standingCameraHeight;

                cameraPosition.y = Mathf.Lerp(
                    cameraPosition.y,
                    targetCameraHeight,
                    Time.deltaTime * transitionSpeed
                );

                playerCamera.localPosition = cameraPosition;
            }
        }

        public void SetCrouching(bool value)
        {
            IsCrouching = value;
        }
    }
}
