using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace DetectiveDeMentiras.LLM
{
    [Serializable]
    public class LLMSettings
    {
        public string endpoint;
        public string apiKey;
        public bool mockMode = true;
        public float timeoutSeconds = 20f;
    }

    [Serializable]
    public class LLMRequestPayload
    {
        public string system;
        public string user;
    }

    public class LLMResponse
    {
        public bool success;
        public string text;
        public string error;
    }

    public class LLMClient : MonoBehaviour
    {
        [SerializeField] private LLMSettings settings = new LLMSettings();

        public void SetSettings(LLMSettings newSettings)
        {
            settings = newSettings;
        }

        public IEnumerator RequestCompletion(string systemPrompt, string userPrompt, Action<LLMResponse> onCompleted)
        {
            if (settings == null)
            {
                onCompleted?.Invoke(new LLMResponse { success = false, error = "LLM settings missing" });
                yield break;
            }

            if (settings.mockMode || string.IsNullOrEmpty(settings.endpoint))
            {
                yield return StartCoroutine(MockResponse(systemPrompt, userPrompt, onCompleted));
                yield break;
            }

            var payload = new LLMRequestPayload
            {
                system = systemPrompt,
                user = userPrompt
            };

            var json = JsonUtility.ToJson(payload);
            using (var request = new UnityWebRequest(settings.endpoint, UnityWebRequest.kHttpVerbPOST))
            {
                byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                if (!string.IsNullOrEmpty(settings.apiKey))
                {
                    request.SetRequestHeader("Authorization", $"Bearer {settings.apiKey}");
                }
                request.timeout = Mathf.RoundToInt(settings.timeoutSeconds);

                yield return request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success)
                {
                    onCompleted?.Invoke(new LLMResponse { success = false, error = request.error });
                }
                else
                {
                    var text = request.downloadHandler.text;
                    onCompleted?.Invoke(new LLMResponse { success = true, text = text });
                }
            }
        }

        private IEnumerator MockResponse(string systemPrompt, string userPrompt, Action<LLMResponse> onCompleted)
        {
            yield return new WaitForSeconds(0.8f);
            var summary = "(Mock) " + GenerateMockAnswer(systemPrompt, userPrompt);
            onCompleted?.Invoke(new LLMResponse
            {
                success = true,
                text = summary
            });
        }

        private string GenerateMockAnswer(string systemPrompt, string userPrompt)
        {
            var suspectLine = string.Empty;
            var split = systemPrompt.Split('\n');
            foreach (var line in split)
            {
                if (line.StartsWith("Tu nombre:"))
                {
                    suspectLine = line;
                    break;
                }
            }

            var name = suspectLine.Replace("Tu nombre:", string.Empty).Trim();
            if (string.IsNullOrEmpty(name))
            {
                name = "Sospechoso";
            }

            var canned = "Solo puedo darte un anticipo de mi versión. No confío mucho en este interrogatorio.";
            if (!string.IsNullOrEmpty(userPrompt) && userPrompt.ToLower().Contains("coartada"))
            {
                canned = "Mi coartada es sólida, estaba ocupado y puedo probarlo.";
            }

            return $"{name}: {canned}";
        }
    }
}
