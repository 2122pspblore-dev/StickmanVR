using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace StickmanVR.Interaction
{
    /// <summary>Optional feedback hook for an XR Grab Interactable.</summary>
    [RequireComponent(typeof(XRGrabInteractable))]
    public class GrabFeedback : MonoBehaviour
    {
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip grabClip;
        [SerializeField] private AudioClip releaseClip;

        private XRGrabInteractable grabInteractable;

        private void Awake()
        {
            grabInteractable = GetComponent<XRGrabInteractable>();
            grabInteractable.selectEntered.AddListener(OnGrab);
            grabInteractable.selectExited.AddListener(OnRelease);
        }

        private void OnDestroy()
        {
            if (grabInteractable == null) return;
            grabInteractable.selectEntered.RemoveListener(OnGrab);
            grabInteractable.selectExited.RemoveListener(OnRelease);
        }

        private void OnGrab(SelectEnterEventArgs args) => Play(grabClip);
        private void OnRelease(SelectExitEventArgs args) => Play(releaseClip);

        private void Play(AudioClip clip)
        {
            if (audioSource != null && clip != null)
                audioSource.PlayOneShot(clip);
        }
    }
}
