
using System.Collections;
using UnityEngine;

namespace SeekHouse.Match
{
    public sealed class KillerSense : MonoBehaviour
    {
        [Header("Detection")]
        [SerializeField] private float detectionRadius = 15f;
        [SerializeField] private float abilityDuration = 4f;
        [SerializeField] private float cooldown = 40f;
        [SerializeField] private LayerMask survivorLayer;

        [Header("Ability")]
        [SerializeField] private KeyCode activationKey = KeyCode.Q;

        public bool IsActive { get; private set; }
        public bool IsOnCooldown { get; private set; }

        private void Update()
        {
            if (Input.GetKeyDown(activationKey))
                TryActivate();
        }

        public void TryActivate()
        {
            if (IsActive || IsOnCooldown)
                return;

            StartCoroutine(SenseRoutine());
        }

        private IEnumerator SenseRoutine()
        {
            IsActive = true;

            Collider[] targets = Physics.OverlapSphere(
                transform.position,
                detectionRadius,
                survivorLayer
            );

            foreach (Collider target in targets)
            {
                Debug.Log("SEEK HOUSE: Survivor detected: " + target.name);
            }

            yield return new WaitForSeconds(abilityDuration);

            IsActive = false;
            IsOnCooldown = true;

            yield return new WaitForSeconds(cooldown);

            IsOnCooldown = false;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, detectionRadius);
        }
    }
}
