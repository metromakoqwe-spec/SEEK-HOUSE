
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SeekHouse.UI
{
    public sealed class MainMenuController : MonoBehaviour
    {
        [Header("Menu")]
        [SerializeField] private GameObject mainMenu;
        [SerializeField] private GameObject settingsMenu;
        [SerializeField] private GameObject profileMenu;
        [SerializeField] private GameObject shopMenu;

        [Header("Buttons")]
        [SerializeField] private Button playButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button profileButton;
        [SerializeField] private Button shopButton;
        [SerializeField] private Button backButton;
        [SerializeField] private Button quitButton;

        [Header("Game")]
        [SerializeField] private string gameSceneName = "Game";

        private void Awake()
        {
            if (playButton != null)
                playButton.onClick.AddListener(Play);

            if (settingsButton != null)
                settingsButton.onClick.AddListener(OpenSettings);

            if (profileButton != null)
                profileButton.onClick.AddListener(OpenProfile);

            if (shopButton != null)
                shopButton.onClick.AddListener(OpenShop);

            if (backButton != null)
                backButton.onClick.AddListener(BackToMainMenu);

            if (quitButton != null)
                quitButton.onClick.AddListener(QuitGame);

            BackToMainMenu();
        }

        public void Play()
        {
            if (string.IsNullOrWhiteSpace(gameSceneName))
            {
                Debug.LogError("SEEK HOUSE: Game scene name is empty.");
                return;
            }

            SceneManager.LoadScene(gameSceneName);
        }

        public void OpenSettings()
        {
            ShowOnly(settingsMenu);
        }

        public void OpenProfile()
        {
            ShowOnly(profileMenu);
        }

        public void OpenShop()
        {
            ShowOnly(shopMenu);
        }

        public void BackToMainMenu()
        {
            ShowOnly(mainMenu);
        }

        private void ShowOnly(GameObject selectedMenu)
        {
            if (mainMenu != null)
                mainMenu.SetActive(selectedMenu == mainMenu);

            if (settingsMenu != null)
                settingsMenu.SetActive(selectedMenu == settingsMenu);

            if (profileMenu != null)
                profileMenu.SetActive(selectedMenu == profileMenu);

            if (shopMenu != null)
                shopMenu.SetActive(selectedMenu == shopMenu);
        }

        public void QuitGame()
        {
            Debug.Log("SEEK HOUSE: Quit requested.");

            Application.Quit();
        }
    }
}
