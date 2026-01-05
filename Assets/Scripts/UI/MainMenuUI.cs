using DetectiveDeMentiras.Managers;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DetectiveDeMentiras.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        [SerializeField] private Button playButton;
        [SerializeField] private Text feedbackText;
        [SerializeField] private string interrogationSceneName = "InterrogationScene";

        private void Awake()
        {
            if (playButton == null)
            {
                Debug.LogError("MainMenuUI: Play button is not assigned.");
            }
        }

        private void Start()
        {
            if (playButton != null)
            {
                playButton.onClick.AddListener(OnPlayClicked);
            }
        }

        private void OnDestroy()
        {
            if (playButton != null)
            {
                playButton.onClick.RemoveListener(OnPlayClicked);
            }
        }

        private void OnPlayClicked()
        {
            if (GameState.Instance == null)
            {
                Debug.LogError("MainMenuUI: GameState is missing in scene.");
                if (feedbackText != null)
                {
                    feedbackText.text = "Falta GameState en la escena.";
                }
                return;
            }

            var loaded = GameState.Instance.LoadDefaultCase();
            if (!loaded)
            {
                if (feedbackText != null)
                {
                    feedbackText.text = "No se pudo cargar el caso.";
                }
                return;
            }

            SceneManager.LoadScene(interrogationSceneName);
        }
    }
}
