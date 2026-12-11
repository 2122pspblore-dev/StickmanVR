using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace StickmanVR.Story
{
    public class MissionDirector : MonoBehaviour
    {
        [Header("Mission")]
        [SerializeField] private string missionId = "intro";
        [SerializeField] private string missionTitle = "The Museum Job";
        [SerializeField, TextArea] private string briefing;
        [SerializeField] private List<ChoiceDefinition> choices = new List<ChoiceDefinition>();

        public string MissionId => missionId;
        public string MissionTitle => missionTitle;
        public string Briefing => briefing;
        public IReadOnlyList<ChoiceDefinition> Choices => choices;

        public void SelectChoice(string choiceId)
        {
            ChoiceDefinition choice = choices.Find(c => c != null && c.id == choiceId);
            if (choice == null)
            {
                Debug.LogWarning($"Unknown choice '{choiceId}' in mission '{missionId}'.", this);
                return;
            }

            if (!string.IsNullOrWhiteSpace(choice.endingId))
                PlayerPrefs.SetString("StickmanVR.LastEnding", choice.endingId);

            PlayerPrefs.SetString("StickmanVR.LastMission", missionId);
            PlayerPrefs.SetString("StickmanVR.LastChoice", choice.id);
            PlayerPrefs.Save();

            if (!string.IsNullOrWhiteSpace(choice.nextScene))
                SceneManager.LoadScene(choice.nextScene);
            else
                Debug.Log($"Choice selected: {choice.displayName}. Configure a next scene or ending UI.", this);
        }
    }
}
