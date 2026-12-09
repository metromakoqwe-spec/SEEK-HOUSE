
using UnityEngine;

namespace SeekHouse.Player
{
    public sealed class ItemUseSystem : MonoBehaviour
    {
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private float adrenalineDuration = 5f;
        [SerializeField] private float speedMultiplier = 1.5f;

        public bool UseItem(ItemType item)
        {
            if (inventory == null || inventory.GetAmount(item) <= 0)
                return false;

            switch (item)
            {
                case ItemType.Flashlight:
                    ToggleFlashlight();
                    return true;

                case ItemType.SmokeGrenade:
                    Debug.Log("SEEK HOUSE: Smoke grenade requested.");
                    break;

                case ItemType.FlashGrenade:
                    Debug.Log("SEEK HOUSE: Flash grenade requested.");
                    break;

                case ItemType.SoundDecoy:
                    Debug.Log("SEEK HOUSE: Sound decoy requested.");
                    break;

                case ItemType.Adrenaline:
                    StartCoroutine(UseAdrenaline());
                    break;
            }

            return inventory.RemoveItem(item);
        }

        private void ToggleFlashlight()
        {
            Debug.Log("SEEK HOUSE: Flashlight toggled.");
        }

        private System.Collections.IEnumerator UseAdrenaline()
        {
            Debug.Log("SEEK HOUSE: Adrenaline activated.");

            yield return new WaitForSeconds(adrenalineDuration);

            Debug.Log("SEEK HOUSE: Adrenaline ended.");
        }
    }
}
