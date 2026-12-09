
using System.Collections;
using UnityEngine;

namespace SeekHouse.Combat
{
    public class KnifeAnimator : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform knifeTransform;
        [SerializeField] private Transform cameraTransform;

        [Header("Attack")]
        [SerializeField] private float attackDuration = 0.35f;
        [SerializeField] private float attackDistance = 0.35f;
        [SerializeField] private float attackRotation = 75f;

        [Header("Inspect")]
        [SerializeField] private float inspectDuration = 2.2f;
        [SerializeField] private float inspectRotation = 360f;

        private Vector3 defaultPosition;
        private Quaternion defaultRotation;
        private Quaternion defaultCameraRotation;

        private Coroutine currentAnimation;
        private bool isAnimating;

        private void Awake()
        {
            if (knifeTransform == null)
                return;

            defaultPosition = knifeTransform.localPosition;
            defaultRotation = knifeTransform.localRotation;

            if (cameraTransform != null)
                defaultCameraRotation =
                    cameraTransform.localRotation;
        }

        public void PlayAttack()
        {
            if (isAnimating || knifeTransform == null)
                return;

            currentAnimation = StartCoroutine(AttackRoutine());
        }

        public void PlayInspect()
        {
            if (isAnimating || knifeTransform == null)
                return;

            currentAnimation = StartCoroutine(InspectRoutine());
        }

        private IEnumerator AttackRoutine()
        {
            isAnimating = true;

            float half = attackDuration * 0.5f;
            float elapsed = 0f;

            Vector3 startPosition = defaultPosition;
            Quaternion startRotation = defaultRotation;

            Vector3 attackPosition =
                defaultPosition +
                new Vector3(0f, -attackDistance, attackDistance);

            Quaternion attackRotationValue =
                defaultRotation *
                Quaternion.Euler(attackRotation, 0f, -attackRotation);

            while (elapsed < half)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / half);
                t = Mathf.SmoothStep(0f, 1f, t);

                knifeTransform.localPosition =
                    Vector3.Lerp(startPosition, attackPosition, t);

                knifeTransform.localRotation =
                    Quaternion.Slerp(startRotation, attackRotationValue, t);

                yield return null;
            }

            elapsed = 0f;

            while (elapsed < half)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / half);
                t = Mathf.SmoothStep(0f, 1f, t);

                knifeTransform.localPosition =
                    Vector3.Lerp(attackPosition, defaultPosition, t);

                knifeTransform.localRotation =
                    Quaternion.Slerp(attackRotationValue, defaultRotation, t);

                yield return null;
            }

            ResetPose();
            isAnimating = false;
            currentAnimation = null;
        }

        private IEnumerator InspectRoutine()
        {
            isAnimating = true;

            float elapsed = 0f;
            float duration = Mathf.Max(0.1f, inspectDuration);

            Vector3 inspectPosition =
                defaultPosition + new Vector3(-0.12f, 0.12f, 0.05f);

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);

                float rotation =
                    Mathf.SmoothStep(0f, inspectRotation, t);

                knifeTransform.localPosition =
                    inspectPosition;

                knifeTransform.localRotation =
                    defaultRotation *
                    Quaternion.Euler(0f, rotation, rotation * 0.25f);

                yield return null;
            }

            ResetPose();
            isAnimating = false;
            currentAnimation = null;
        }

        private void ResetPose()
        {
            knifeTransform.localPosition = defaultPosition;
            knifeTransform.localRotation = defaultRotation;

            if (cameraTransform != null)
                cameraTransform.localRotation =
                    defaultCameraRotation;
        }

        public bool IsAnimating()
        {
            return isAnimating;
        }
    }
}
