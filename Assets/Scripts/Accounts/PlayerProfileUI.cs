using UnityEngine;
using UnityEngine.UI;

namespace SeekHouse.Accounts
{
    public class PlayerProfileUI : MonoBehaviour
    {
        [Header("Profile fields")]
        [SerializeField] private Text usernameText;
        [SerializeField] private Text playerIdText;
        [SerializeField] private Text levelText;
        [SerializeField] private Text winsText;
        [SerializeField] private Text lossesText;
        [SerializeField] private Text winRateText;

        public void ShowProfile(PlayerProfile profile)
        {
            if (profile == null)
                return;

            if (usernameText != null)
                usernameText.text = "@" + profile.username;

            if (playerIdText != null)
                playerIdText.text = "ID: " + profile.playerId;

            if (levelText != null)
                levelText.text = "Уровень: " + profile.level;

            if (winsText != null)
                winsText.text = "Победы: " + profile.wins;

            if (lossesText != null)
                lossesText.text = "Поражения: " + profile.losses;

            if (winRateText != null)
                winRateText.text =
                    "Побед: " + profile.WinRate.ToString("F1") + "%";
        }

        public void HideProfile()
        {
            gameObject.SetActive(false);
        }

        public void OpenProfile()
        {
            gameObject.SetActive(true);
        }
    }
}
