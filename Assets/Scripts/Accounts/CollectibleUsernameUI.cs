using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

namespace SeekHouse.Accounts
{
    public class CollectibleUsernameUI : MonoBehaviour
    {
        [SerializeField] private Text usernameText;
        [SerializeField] private Button usernameButton;
        [SerializeField] private Outline purpleOutline;
        [SerializeField] private GameObject infoPanel;
        [SerializeField] private Text infoText;

        private CollectibleUsername collectible;

        private void Awake()
        {
            if (usernameButton != null)
                usernameButton.onClick.AddListener(ShowInfo);

            if (purpleOutline != null)
            {
                purpleOutline.effectColor =
                    new Color(0.65f, 0.25f, 1f, 1f);

                purpleOutline.effectDistance =
                    new Vector2(2f, 2f);
            }

            if (infoPanel != null)
                infoPanel.SetActive(false);
        }

        public void Setup(CollectibleUsername data)
        {
            collectible = data;

            if (usernameText != null)
                usernameText.text =
                    data != null ? data.DisplayName : "";

            if (purpleOutline != null)
                purpleOutline.enabled =
                    data != null && data.isUnlocked;
        }

        private void ShowInfo()
        {
            if (collectible == null || infoPanel == null)
                return;

            infoPanel.SetActive(true);

            if (infoText != null)
                infoText.text = collectible.GetInfo();
        }

        public void CloseInfo()
        {
            if (infoPanel != null)
                infoPanel.SetActive(false);
        }

        private void OnDestroy()
        {
            if (usernameButton != null)
                usernameButton.onClick.RemoveListener(ShowInfo);
        }
    }
}
