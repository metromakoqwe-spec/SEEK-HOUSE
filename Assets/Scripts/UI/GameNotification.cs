using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SeekHouse.UI
{
    public class GameNotification : MonoBehaviour
    {
        [SerializeField] private GameObject notificationPanel;
        [SerializeField] private Text notificationText;
        [SerializeField] private float displayDuration = 3f;

        private Coroutine currentNotification;

        private void Awake()
        {
            if (notificationPanel != null)
                notificationPanel.SetActive(false);
        }

        public void Show(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            if (notificationPanel == null ||
                notificationText == null)
            {
                Debug.LogWarning("GameNotification: UI не подключён.");
                return;
            }

            if (currentNotification != null)
                StopCoroutine(currentNotification);

            currentNotification = StartCoroutine(
                ShowRoutine(message)
            );
        }

        private IEnumerator ShowRoutine(string message)
        {
            notificationText.text = message;
            notificationPanel.SetActive(true);

            yield return new WaitForSeconds(
                Mathf.Max(0.5f, displayDuration)
            );

            notificationPanel.SetActive(false);
            currentNotification = null;
        }

        public void Hide()
        {
            if (currentNotification != null)
            {
                StopCoroutine(currentNotification);
                currentNotification = null;
            }

            if (notificationPanel != null)
                notificationPanel.SetActive(false);
        }
    }
}
