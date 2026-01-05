using System;
using DetectiveDeMentiras.Data;
using UnityEngine;

namespace DetectiveDeMentiras.Managers
{
    public static class CaseLoader
    {
        private const string CasesFolder = "Cases";

        public static CaseData LoadCase(string caseFileName)
        {
            if (string.IsNullOrEmpty(caseFileName))
            {
                Debug.LogError("CaseLoader: caseFileName is null or empty.");
                return null;
            }

            var path = $"{CasesFolder}/{caseFileName}";
            var textAsset = Resources.Load<TextAsset>(path);
            if (textAsset == null)
            {
                Debug.LogError($"CaseLoader: Could not find case at Resources/{path}");
                return null;
            }

            try
            {
                var data = JsonUtility.FromJson<CaseData>(textAsset.text);
                if (data == null || data.suspects == null || data.suspects.Count == 0)
                {
                    Debug.LogError("CaseLoader: Parsed data is invalid or has no suspects.");
                    return null;
                }

                return data;
            }
            catch (Exception ex)
            {
                Debug.LogError($"CaseLoader: Failed to parse case JSON. {ex.Message}");
                return null;
            }
        }
    }
}
