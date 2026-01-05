using DetectiveDeMentiras.Data;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DetectiveDeMentiras.Managers
{
    public class GameState : MonoBehaviour
    {
        public static GameState Instance { get; private set; }

        public CaseData CurrentCase { get; private set; }
        public int SelectedSuspectIndex { get; private set; }

        [SerializeField] private string defaultCaseFile = "case01";

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public bool LoadDefaultCase()
        {
            CurrentCase = CaseLoader.LoadCase(defaultCaseFile);
            SelectedSuspectIndex = 0;
            return CurrentCase != null;
        }

        public void SetCase(CaseData caseData)
        {
            CurrentCase = caseData;
            SelectedSuspectIndex = 0;
        }

        public void SelectSuspect(int index)
        {
            if (CurrentCase == null || CurrentCase.suspects == null)
            {
                Debug.LogError("GameState: No case loaded to select suspect.");
                return;
            }

            if (index < 0 || index >= CurrentCase.suspects.Count)
            {
                Debug.LogError("GameState: Suspect index out of range.");
                return;
            }

            SelectedSuspectIndex = index;
        }

        public void ResetState()
        {
            CurrentCase = null;
            SelectedSuspectIndex = 0;
        }

        public void GoToScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}
