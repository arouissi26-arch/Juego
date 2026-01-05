using System.Linq;
using System.Text;
using DetectiveDeMentiras.Data;

namespace DetectiveDeMentiras.Managers
{
    public static class PromptBuilder
    {
        public static string BuildSystemPrompt(CaseData caseData, SuspectData suspect)
        {
            var truths = suspect.keyTruths != null ? string.Join(" | ", suspect.keyTruths) : "(sin verdades registradas)";
            var lies = suspect.keyLies != null ? string.Join(" | ", suspect.keyLies) : "(sin mentiras registradas)";

            var sb = new StringBuilder();
            sb.AppendLine("Eres el sospechoso en un interrogatorio. Responde en español, breve pero con personalidad.");
            sb.AppendLine($"Contexto del caso: {caseData.context}");
            sb.AppendLine($"Tu nombre: {suspect.name}");
            sb.AppendLine($"Personalidad: {suspect.personality}");
            sb.AppendLine($"Coartada: {suspect.alibi}");
            sb.AppendLine("Secretos relevantes:");
            sb.AppendLine(truths);
            sb.AppendLine("Mentiras probables:");
            sb.AppendLine(lies);
            sb.AppendLine("Nunca reveles directamente si mientes. Ajusta tus respuestas según tus verdades y mentiras.");
            return sb.ToString();
        }

        public static string BuildUserPrompt(string question, string recentHistory)
        {
            var sb = new StringBuilder();
            if (!string.IsNullOrEmpty(recentHistory))
            {
                sb.AppendLine("Historial reciente:");
                sb.AppendLine(recentHistory.Trim());
            }

            sb.AppendLine("Pregunta del jugador:");
            sb.AppendLine(question);
            return sb.ToString();
        }
    }
}
