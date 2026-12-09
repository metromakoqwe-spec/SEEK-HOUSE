using UnityEngine;
using SeekHouse.Accounts;

namespace SeekHouse.Combat
{
    public class KnifeHitDetection : MonoBehaviour
    {
        [SerializeField] private Camera playerCamera;
        [SerializeField] private float attackDistance = 2.2f;
        [SerializeField] private LayerMask hitLayers = ~0;

        public bool TryHit()
        {
            if (playerCamera == null)
                return false;

            Ray ray = new Ray(
                playerCamera.transform.position,
                playerCamera.transform.forward
            );

            if (!Physics.Raycast(
                ray,
                out RaycastHit hit,
                attackDistance,
                hitLayers))
            {
                return false;
            }

            PlayerHealth health =
                hit.collider.GetComponentInParent<PlayerHealth>();

            if (health == null)
                return false;

            if (health.gameObject == gameObject)
                return false;

            // Серверная проверка урона будет подключена позже.
            health.TakeDamage(KnifeSettings.Damage);

            return true;
        }
    }
}
