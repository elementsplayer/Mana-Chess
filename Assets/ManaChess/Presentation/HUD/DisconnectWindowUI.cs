using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

namespace ManaChess.Presentation
{
    public class DisconnectWindowUI : MonoBehaviour
    {
        [SerializeField] ModalWindowManager modalWindowManager;
        [SerializeField] SettingsUI settingsUI;

        [SerializeField] TMP_Text timerText;
        [SerializeField] Button endMatchBtn;

        float waitTime = 120f;
        ulong clientId;

        void Start()
        {
            endMatchBtn.onClick.AddListener(EndMatch);
        }

        public void OpenWindow(ulong disconnectedClientId)
        {
            clientId = disconnectedClientId;
            modalWindowManager.ToggleModalWindow();
            gameObject.SetActive(true);
            NetworkGameManager.OnClientDisconnected -= OpenWindow;
        }

        void EndMatch()
        {
            modalWindowManager.ToggleModalWindow();
            gameObject.SetActive(false);

            settingsUI.InGameReturnToMainMenu();
        }

        // --- Wait Timer Functions ---
        void Update()
        {
            UpdateTime();
        }

        void UpdateTime()
        {
            if (waitTime < 0)
            {
                Debug.Log("times up");
                EndMatch();
                // return;
            }

            waitTime -= Time.deltaTime;
            DisplayTime();
        }

        void DisplayTime()
        {
            int minute = (int) math.floor(waitTime / 60);
            int second = (int) waitTime % 60;
            string text = $"{minute:00}:{second:00}";

            if (waitTime <= 0)
            {
                text = "00:00";
            }

            timerText.text = text;
        }
    }
}
