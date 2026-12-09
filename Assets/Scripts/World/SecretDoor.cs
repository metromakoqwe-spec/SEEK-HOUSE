
using UnityEngine;
using System.Collections;

namespace SeekHouse.World
{
    public sealed class SecretDoor : MonoBehaviour
    {
        [Header("Door")]
        [SerializeField] private Transform door;
        [SerializeField] private Vector3 openRotation = new Vector3(0f, 90f, 0f);
        [SerializeField] private float animationDuration = 0.7f;

        [Header("Access")]
        [SerializeField] private bool locked;
        [SerializeField] private bool startsOpen;

        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip openSound;
        [SerializeField] private AudioClip closeSound;

        private Quaternion closedRotation;
        private Quaternion targetRotation;
        private bool isOpen;
        private bool isAnimating;

        public bool IsOpen => isOpen;

        private void Awake()
        {
            if (door == null)
                door = transform;

            closedRotation = door.localRotation;
            isOpen = startsOpen;

            targetRotation = isOpen
                ? closedRotation * Quaternion.Euler(openRotation)
                : closedRotation;

            door.localRotation = targetRotation;
        }

        public void Interact()
        {
            if (locked || isAnimating)
                return;

            isOpen = !isOpen;

            targetRotation = isOpen
                ? closedRotation * Quaternion.Euler(openRotation)
                : closedRotation;

            PlaySound(isOpen ? openSound : closeSound);

            StartCoroutine(AnimateDoor());
        }

        public void SetLocked(bool value)
        {
            locked = value;
        }

        private IEnumerator AnimateDoor()
        {
            isAnimating = true;

            Quaternion startRotation = door.localRotation;
            float elapsed = 0f;

            while (elapsed < animationDuration)
            {
                elapsed += Time.deltaTime;

                float progress = Mathf.Clamp01(
                    elapsed / animationDuration
                );

                door.localRotation = Quaternion.Slerp(
                    startRotation,
                    targetRotation,
                    progress
                );

                yield return null;
            }

            door.localRotation = targetRotation;
            isAnimating = false;
        }

        private void PlaySound(AudioClip clip)
        {
            if (audioSource != null && clip != null)
                audioSource.PlayOneShot(clip);
        }
    }
}
