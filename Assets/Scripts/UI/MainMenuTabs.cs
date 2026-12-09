
using UnityEngine;
using UnityEngine.UI;

namespace SeekHouse.UI
{
    public sealed class MainMenuTabs : MonoBehaviour
    {
        [System.Serializable]
        public class MenuTab
        {
            public Button button;
            public GameObject panel;
        }

        [Header("Menu tabs")]
        [SerializeField] private MenuTab[] tabs;

        [Header("Default tab")]
        [SerializeField] private int defaultTabIndex = 0;

        private void Awake()
        {
            if (tabs == null || tabs.Length == 0)
            {
                Debug.LogWarning("SEEK HOUSE: No menu tabs assigned.");
                return;
            }

            for (int i = 0; i < tabs.Length; i++)
            {
                int index = i;

                if (tabs[i] != null && tabs[i].button != null)
                {
                    tabs[i].button.onClick.AddListener(
                        () => OpenTab(index)
                    );
                }
            }

            OpenTab(defaultTabIndex);
        }

        public void OpenTab(int index)
        {
            if (tabs == null || index < 0 || index >= tabs.Length)
            {
                Debug.LogWarning("SEEK HOUSE: Invalid tab index.");
                return;
            }

            for (int i = 0; i < tabs.Length; i++)
            {
                if (tabs[i] == null || tabs[i].panel == null)
                    continue;

                tabs[i].panel.SetActive(i == index);
            }
        }

        private void OnDestroy()
        {
            if (tabs == null)
                return;

            foreach (MenuTab tab in tabs)
            {
                if (tab != null && tab.button != null)
                    tab.button.onClick.RemoveAllListeners();
            }
        }
    }
}
