
using UnityEngine;

namespace SeekHouse.Player
{
    [RequireComponent(typeof(BasicPlayerController))]
    public class PlayerCameraSetup : MonoBehaviour
    {
        [Header("Camera Settings")]
        public float cameraHeight = 1.65f;
        public float cameraFieldOfView = 85f;

        private BasicPlayerController playerController;
        private Camera playerCamera;

        private void Awake()
        {
            playerController = GetComponent<BasicPlayerController>();

            CreateCamera();
        }

        private void CreateCamera()
        {
            GameObject cameraObject = new GameObject("PlayerCamera");

            cameraObject.transform.SetParent(transform);
            cameraObject.transform.localPosition =
                new Vector3(0f, cameraHeight, 0f);

            cameraObject.transform.localRotation = Quaternion.identity;

            playerCamera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();

            playerCamera.fieldOfView = cameraFieldOfView;
            playerCamera.nearClipPlane = 0.05f;

            playerController.playerCamera = cameraObject.transform;
        }
    }
}
