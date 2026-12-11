using UnityEngine;
using UnityEngine.Events;

namespace StickmanVR.Story
{
    /// <summary>Connect a Unity UI Button or XR UI Button to this component's Select method.</summary>
    public class ChoiceButton : MonoBehaviour
    {
        [SerializeField] private MissionDirector director;
        [SerializeField] private string choiceId;

        public void Select()
        {
            if (director == null)
            {
                Debug.LogError("ChoiceButton needs a MissionDirector reference.", this);
                return;
            }

            director.SelectChoice(choiceId);
        }
    }
}
