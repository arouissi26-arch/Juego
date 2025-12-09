using System.Linq;
using DetectiveDeMentiras.Managers;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DetectiveDeMentiras.UI
{
    public class ResolutionUI : MonoBehaviour
    {
        [SerializeField] private Dropdown suspectDropdown;
        [SerializeField] private InputField reasonInput;
        [SerializeField] private Button resolveButton;
        [SerializeField] private Text resultText;
        [SerializeField] private Text officialText;
        [SerializeField] private Button backButton;
        [SerializeField] private string mainMenuScene = "MainMenu";

        private void Start()
        {
            if (GameState.Instance == null || GameState.Instance.CurrentCase == null)
            {
                ShowImmediateError("No hay caso cargado.");
                return;
            }

            PopulateDropdown();
            if (resolveButton != null) resolveButton.onClick.AddListener(OnResolveClicked);
            if (backButton != null) backButton.onClick.AddListener(OnBackClicked);
        }

        private void OnDestroy()
        {
            if (resolveButton != null) resolveButton.onClick.RemoveListener(OnResolveClicked);
            if (backButton != null) backButton.onClick.RemoveListener(OnBackClicked);
        }

        private void PopulateDropdown()
        {
            if (suspectDropdown == null)
            {
                Debug.LogError("ResolutionUI: suspectDropdown no asignado.");
                return;
            }

            suspectDropdown.ClearOptions();
            var names = GameState.Instance.CurrentCase.suspects.Select(s => s.name).ToList();
            suspectDropdown.AddOptions(names);
        }

        private void OnResolveClicked()
        {
            if (suspectDropdown == null || reasonInput == null || resultText == null)
            {
                Debug.LogError("ResolutionUI: faltan referencias en inspector.");
                return;
            }

            if (suspectDropdown.options == null || suspectDropdown.options.Count == 0)
            {
                ShowImmediateError("No hay sospechosos para resolver.");
                return;
            }

            var selectedName = suspectDropdown.options[suspectDropdown.value].text;
            var reason = reasonInput.text.Trim();
            var correct = GameState.Instance.CurrentCase.solution.liarName == selectedName;
            resultText.text = correct ? "¡Acertaste!" : "Te equivocaste.";
            var official = GameState.Instance.CurrentCase.solution.reason;
            officialText.text = $"Resolución oficial: {official}";
            if (string.IsNullOrEmpty(reason))
            {
                reason = "(sin explicación)";
            }
            resultText.text += $"\nTu explicación: {reason}";
        }

        private void OnBackClicked()
        {
            GameState.Instance.ResetState();
            SceneManager.LoadScene(mainMenuScene);
        }

        private void ShowImmediateError(string message)
        {
            if (resultText != null)
            {
                resultText.text = message;
            }
        }
    }
}
