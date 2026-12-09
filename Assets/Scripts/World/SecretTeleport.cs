
using UnityEngine;
using System.Collections;

namespace SeekHouse.World
{
    public sealed class SecretTeleport : MonoBehaviour
    {
        [Header("Teleport")]
        [SerializeField] private Transform destination;
        [SerializeField] private float cooldown = 2f;
        [SerializeField] private bool requireInteraction = false;

        [Header("Effects")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip teleportSound;
        [SerializeField] private ParticleSystem teleportEffect;

        private bool isOnCooldown;
        private bool playerInside;
        private Transform playerToTeleport;

        private void OnTriggerEnter(Collider other)
        {
            if (requireInteraction || isOnCooldown)
                return;

            if (!other.CompareTag("Player"))
                return;

            Teleport(other.transform);
        }

        public void Interact()
        {
            if (!playerInside || isOnCooldown)
                return;

            if (playerToTeleport != null)
                Teleport(playerToTeleport);
        }

        private void OnTriggerStay(Collider other)
        {
            if (!other.CompareTag("Player"))
                return;

            playerInside = true;
            playerToTeleport = other.transform;
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player"))
                return;

            playerInside = false;
            playerToTeleport = null;
        }

        private void Teleport(Transform target)
        {
            if (destination == null || target == null || isOnCooldown)
                return;

            CharacterController controller =
                target.GetComponent<CharacterController>();

            if (controller != null)
                controller.enabled = false;

            target.SetPositionAndRotation(
                destination.position,
                destination.rotation
            );

            if (controller != null)
                controller.enabled = true;

            if (audioSource != null && teleportSound != null)
                audioSource.PlayOneShot(teleportSound);

            if (teleportEffect != null)
                teleportEffect.Play();

            StartCoroutine(CooldownRoutine());
        }

        private IEnumerator CooldownRoutine()
        {
            isOnCooldown = true;
            yield return new WaitForSeconds(cooldown);
            isOnCooldown = false;
        }
    }
}
