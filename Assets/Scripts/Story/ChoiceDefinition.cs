using System;
using UnityEngine;

namespace StickmanVR.Story
{
    [Serializable]
    public class ChoiceDefinition
    {
        [Tooltip("Stable identifier used by save data and branching.")]
        public string id;
        public string displayName;
        [TextArea] public string description;
        [Tooltip("Scene to load when this choice is selected. Leave empty to stay in the current scene.")]
        public string nextScene;
        [Tooltip("Optional ending identifier reached by this choice.")]
        public string endingId;
    }
}
