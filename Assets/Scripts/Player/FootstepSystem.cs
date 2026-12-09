
using UnityEngine;

namespace SeekHouse.Player
{
    public sealed class FootstepSystem : MonoBehaviour
    {
        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip[] walkSounds;
        [SerializeField] private AudioClip[] runSounds;
        [SerializeField] private AudioClip[] crouchSounds;

        [Header("Timing")]
        [SerializeField] private float walkInterval = 0.55f;
        [SerializeField] private float runInterval = 0.32f;
        [SerializeField] private float crouchInterval = 0.8f;

        private float footstepTimer;
        private bool isMoving;
        private bool isRunning;
        private bool isCrouching;

        private void Update()
        {
            if (!isMoving || audioSource == null)
                return;

            footstepTimer -= Time.deltaTime;

            if (footstepTimer <= 0f)
            {
                PlayFootstep();
                footstepTimer = GetInterval();
            }
        }

        public void SetMovement(bool moving, bool running, bool crouching)
        {
            isMoving = moving;
            isRunning = running;
            isCrouching = crouching;

            if (!moving)
                footstepTimer = 0f;
        }

        private float GetInterval()
        {
            if (isCrouching)
                return crouchInterval;

            if (isRunning)
                return runInterval;

            return walkInterval;
        }

        private void PlayFootstep()
        {
            AudioClip[] sounds = isCrouching
                ? crouchSounds
                : isRunning ? runSounds : walkSounds;

            if (sounds == null || sounds.Length == 0)
                return;

            AudioClip clip = sounds[Random.Range(0, sounds.Length)];

            if (clip != null)
                audioSource.PlayOneShot(clip);
        }
    }
}
