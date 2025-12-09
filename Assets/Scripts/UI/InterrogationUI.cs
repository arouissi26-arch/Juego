using System;
using DetectiveDeMentiras.Data;
using DetectiveDeMentiras.LLM;
using DetectiveDeMentiras.Managers;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DetectiveDeMentiras.UI
{
    public class InterrogationUI : MonoBehaviour
    {
        [Header("Suspect Selection")]
        [SerializeField] private Transform suspectButtonContainer;
        [SerializeField] private Button suspectButtonPrefab;

        [Header("Chat UI")]
        [SerializeField] private Transform chatContent;
        [SerializeField] private GameObject messagePrefab;
        [SerializeField] private ScrollRect chatScroll;

        [Header("Input")]
        [SerializeField] private InputField questionInput;
        [SerializeField] private Button sendButton;
        [SerializeField] private Button accuseButton;
        [SerializeField] private GameObject thinkingOverlay;
        [SerializeField] private Text errorText;

        [Header("Systems")]
        [SerializeField] private LLMClient llmClient;

        private ChatManager _chatManager;
        private CaseData _caseData;
        private int _currentSuspectIndex;

        private void Awake()
        {
            _chatManager = new ChatManager();
        }

        private void Start()
        {
            if (GameState.Instance == null)
            {
                ShowError("Falta GameState en la escena.");
                return;
            }

            _caseData = GameState.Instance.CurrentCase;
            if (_caseData == null)
            {
                ShowError("No hay caso cargado.");
                return;
            }

            _chatManager.Initialize(_caseData.suspects);
            BuildSuspectButtons();
            SelectSuspect(GameState.Instance.SelectedSuspectIndex);
            SetThinking(false);
            ClearError();

            if (sendButton != null) sendButton.onClick.AddListener(OnSendClicked);
            if (accuseButton != null) accuseButton.onClick.AddListener(OnAccuseClicked);
        }

        private void OnDestroy()
        {
            if (sendButton != null) sendButton.onClick.RemoveListener(OnSendClicked);
            if (accuseButton != null) accuseButton.onClick.RemoveListener(OnAccuseClicked);
        }

        private void BuildSuspectButtons()
        {
            if (suspectButtonContainer == null || suspectButtonPrefab == null)
            {
                Debug.LogError("InterrogationUI: Suspect button container or prefab missing.");
                return;
            }

            foreach (Transform child in suspectButtonContainer)
            {
                Destroy(child.gameObject);
            }

            for (int i = 0; i < _caseData.suspects.Count; i++)
            {
                int index = i;
                var btn = Instantiate(suspectButtonPrefab, suspectButtonContainer);
                var label = btn.GetComponentInChildren<Text>();
                if (label != null)
                {
                    label.text = _caseData.suspects[i].name;
                }

                btn.onClick.AddListener(() => SelectSuspect(index));
            }
        }

        private void SelectSuspect(int index)
        {
            if (_caseData == null || index < 0 || index >= _caseData.suspects.Count)
            {
                return;
            }

            _currentSuspectIndex = index;
            GameState.Instance.SelectSuspect(index);
            RefreshChatUI();
        }

        private void RefreshChatUI()
        {
            if (chatContent == null || messagePrefab == null)
            {
                return;
            }

            foreach (Transform child in chatContent)
            {
                Destroy(child.gameObject);
            }

            var suspectName = _caseData.suspects[_currentSuspectIndex].name;
            var history = _chatManager.GetHistory(suspectName);
            foreach (var message in history)
            {
                AddMessageToUI(message);
            }

            ScrollToBottom();
        }

        private void AddMessageToUI(ChatMessage message)
        {
            var instance = Instantiate(messagePrefab, chatContent);
            var text = instance.GetComponentInChildren<Text>();
            if (text != null)
            {
                text.text = $"{(message.fromPlayer ? "Tú" : message.sender)}: {message.message}";
                text.alignment = message.fromPlayer ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft;
                text.color = message.fromPlayer ? Color.white : new Color(0.85f, 0.95f, 1f);
            }
        }

        private void ScrollToBottom()
        {
            if (chatScroll != null)
            {
                Canvas.ForceUpdateCanvases();
                chatScroll.verticalNormalizedPosition = 0f;
            }
        }

        private void OnSendClicked()
        {
            if (string.IsNullOrWhiteSpace(questionInput?.text))
            {
                ShowError("Escribe una pregunta primero.");
                return;
            }

            if (llmClient == null)
            {
                ShowError("Falta LLMClient en la escena.");
                return;
            }

            var suspect = _caseData.suspects[_currentSuspectIndex];
            var playerMessage = new ChatMessage
            {
                sender = "Player",
                message = questionInput.text.Trim(),
                timestamp = DateTime.Now,
                fromPlayer = true
            };

            _chatManager.AppendMessage(suspect.name, playerMessage);
            AddMessageToUI(playerMessage);
            questionInput.text = string.Empty;
            ScrollToBottom();
            ClearError();

            var systemPrompt = PromptBuilder.BuildSystemPrompt(_caseData, suspect);
            var recent = _chatManager.GetRecentHistoryText(suspect.name);
            var userPrompt = PromptBuilder.BuildUserPrompt(playerMessage.message, recent);

            SetThinking(true);
            StartCoroutine(llmClient.RequestCompletion(systemPrompt, userPrompt, OnLLMResponse));
        }

        private void OnLLMResponse(LLMResponse response)
        {
            SetThinking(false);
            if (response == null || !response.success)
            {
                var error = response?.error ?? "Respuesta vacía";
                ShowError($"Error IA: {error}");
                return;
            }

            ClearError();
            var suspect = _caseData.suspects[_currentSuspectIndex];
            var npcMessage = new ChatMessage
            {
                sender = suspect.name,
                message = response.text,
                timestamp = DateTime.Now,
                fromPlayer = false
            };

            _chatManager.AppendMessage(suspect.name, npcMessage);
            AddMessageToUI(npcMessage);
            ScrollToBottom();
        }

        private void OnAccuseClicked()
        {
            SceneManager.LoadScene("ResolutionScene");
        }

        private void SetThinking(bool value)
        {
            if (thinkingOverlay != null)
            {
                thinkingOverlay.SetActive(value);
            }
        }

        private void ShowError(string message)
        {
            if (errorText != null)
            {
                errorText.text = message;
                errorText.gameObject.SetActive(true);
            }
        }

        private void ClearError()
        {
            if (errorText != null)
            {
                errorText.text = string.Empty;
                errorText.gameObject.SetActive(false);
            }
        }
    }
}
