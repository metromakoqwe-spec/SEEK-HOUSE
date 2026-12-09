
using UnityEngine;

namespace SeekHouse.Combat
{
    public class KnifeRunAnimation : MonoBehaviour
    {
        [SerializeField] private Transform knifeTransform;

        [Header("Running movement")]
        [SerializeField] private float bobSpeed = 9f;
        [SerializeField] private float bobAmount = 0.035f;
        [SerializeField] private float rotationAmount = 5f;

        private Vector3 defaultPosition;
        private Quaternion defaultRotation;
        private bool isRunning;

        private void Awake()
        {
            if (knifeTransform == null)
                return;

            defaultPosition = knifeTransform.localPosition;
            defaultRotation = knifeTransform.localRotation;
        }

        private void Update()
        {
            if (knifeTransform == null)
                return;

            if (isRunning)
            {
                float wave = Mathf.Sin(Time.time * bobSpeed);

                knifeTransform.localPosition =
                    defaultPosition +
                    new Vector3(0f, wave * bobAmount, 0f);

                knifeTransform.localRotation =
                    defaultRotation *
                    Quaternion.Euler(
                        wave * rotationAmount,
                        0f,
                        wave * rotationAmount
                    );
            }
            else
            {
                knifeTransform.localPosition =
                    Vector3.Lerp(
                        knifeTransform.localPosition,
                        defaultPosition,
                        Time.deltaTime * 8f
                    );

                knifeTransform.localRotation =
                    Quaternion.Slerp(
                        knifeTransform.localRotation,
                        defaultRotation,
                        Time.deltaTime * 8f
                    );
            }
        }

        public void SetRunning(bool running)
        {
            isRunning = running;
        }
    }
}
