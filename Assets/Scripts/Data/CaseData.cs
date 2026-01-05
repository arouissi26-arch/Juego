using System;
using System.Collections.Generic;

namespace DetectiveDeMentiras.Data
{
    [Serializable]
    public class CaseData
    {
        public string title;
        public string context;
        public List<SuspectData> suspects;
        public SolutionData solution;
    }

    [Serializable]
    public class SuspectData
    {
        public string name;
        public string personality;
        public string alibi;
        public string secret;
        public bool isLiar;
        public List<string> keyTruths;
        public List<string> keyLies;
    }

    [Serializable]
    public class SolutionData
    {
        public string liarName;
        public string reason;
    }

    [Serializable]
    public class ChatMessage
    {
        public string sender;
        public string message;
        public DateTime timestamp;
        public bool fromPlayer;
    }
}
