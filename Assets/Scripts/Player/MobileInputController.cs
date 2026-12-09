
using UnityEngine;
using UnityEngine.EventSystems;

namespace SeekHouse.Player
{
    public sealed class MobileInputController : MonoBehaviour
    {
        public static MobileInputController Instance { get; private set; }

        [Header("Movement")]
        public Vector2 MoveInput { get; private set; }

        [Header("Camera")]
        public Vector2 LookInput { get; private set; }

        [Header("Buttons")]
        public bool SprintHeld { get; private set; }
        public bool CrouchHeld { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool InteractPressed { get; private set; }
        public bool AttackPressed { get; private set; }
        public bool UseItemPressed { get; private set; }

        private Vector2 lastTouchPosition;
        private bool isLooking;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Update()
        {
            ReadCameraTouch();

            JumpPressed = false;
            InteractPressed = false;
            AttackPressed = false;
            UseItemPressed = false;

            LookInput = Vector2.zero;
        }

        public void SetMovement(Vector2 value)
        {
            MoveInput = Vector2.ClampMagnitude(value, 1f);
        }

        public void SetSprint(bool value)
        {
            SprintHeld = value;
        }

        public void SetCrouch(bool value)
        {
            CrouchHeld = value;
        }

        public void PressJump()
        {
            JumpPressed = true;
        }

        public void PressInteract()
        {
            InteractPressed = true;
        }

        public void PressAttack()
        {
            AttackPressed = true;
        }

        public void PressUseItem()
        {
            UseItemPressed = true;
        }

        private void ReadCameraTouch()
        {
            if (Input.touchCount == 0)
            {
                isLooking = false;
                return;
            }

            foreach (Touch touch in Input.touches)
            {
                if (touch.position.x < Screen.width * 0.4f)
                    continue;

                if (EventSystem.current != null &&
                    EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                    continue;

                if (touch.phase == TouchPhase.Began)
                {
                    lastTouchPosition = touch.position;
                    isLooking = true;
                }
                else if (touch.phase == TouchPhase.Moved && isLooking)
                {
                    LookInput = touch.deltaPosition;
                    lastTouchPosition = touch.position;
                }
                else if (touch.phase == TouchPhase.Ended ||
                         touch.phase == TouchPhase.Canceled)
                {
                    isLooking = false;
                }
            }
        }

        private void OnDisable()
        {
            MoveInput = Vector2.zero;
            LookInput = Vector2.zero;
            SprintHeld = false;
            CrouchHeld = false;
            isLooking = false;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}
