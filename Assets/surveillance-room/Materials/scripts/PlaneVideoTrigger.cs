using UnityEngine;
using UnityEngine.Video;

[RequireComponent(typeof(VideoPlayer))]
public class PlaneVideoTrigger : MonoBehaviour, IMediaTrigger
{
    public VideoPlayer videoPlayer;

    void Awake()
    {
        if (videoPlayer == null)
            videoPlayer = GetComponent<VideoPlayer>();

        videoPlayer.playOnAwake = false;
        videoPlayer.renderMode = VideoRenderMode.MaterialOverride;
        videoPlayer.targetMaterialRenderer = GetComponent<Renderer>();

        // Register this trigger with the central MediaManager.
        MediaManager.Instance.RegisterTrigger(this);
    }

    void OnDestroy()
    {
        // Unregister when this object is destroyed.
        MediaManager.Instance.UnregisterTrigger(this);
    }

    public void PlayVideo()
    {
        // Tell the MediaManager to stop all other triggers.
        MediaManager.Instance.StopAllTriggers(this);

        if (videoPlayer != null && !videoPlayer.isPlaying)
        {
            videoPlayer.Play();
        }
    }

    // This method fulfills the interface contract.
    public void StopPlayback()
    {
        if (videoPlayer != null && videoPlayer.isPlaying)
        {
            videoPlayer.Stop();
        }
    }
}