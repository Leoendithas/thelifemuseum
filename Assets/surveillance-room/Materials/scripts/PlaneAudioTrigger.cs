using UnityEngine;

public class PlaneAudioTrigger : MonoBehaviour, IMediaTrigger
{
    public AudioSource audioSource;

    void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        // Register this trigger with the central MediaManager.
        MediaManager.Instance.RegisterTrigger(this);
    }

    void OnDestroy()
    {
        // Unregister when this object is destroyed.
        MediaManager.Instance.UnregisterTrigger(this);
    }

    public void PlayAudio()
    {
        // Tell the MediaManager to stop all other triggers.
        MediaManager.Instance.StopAllTriggers(this);

        if (audioSource != null && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }

    // This method fulfills the interface contract.
    public void StopPlayback()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
}