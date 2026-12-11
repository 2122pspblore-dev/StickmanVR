using UnityEngine;

namespace StickmanVR.Player
{
    /// <summary>
    /// Conservative runtime defaults for a mobile VR target.
    /// Validate visual quality and frame pacing on the actual Quest 2.
    /// </summary>
    public class QuestPerformanceSettings : MonoBehaviour
    {
        [SerializeField, Range(72, 90)] private int targetRefreshRate = 72;

        private void Awake()
        {
            Application.targetFrameRate = targetRefreshRate;
            QualitySettings.vSyncCount = 0;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }
    }
}
