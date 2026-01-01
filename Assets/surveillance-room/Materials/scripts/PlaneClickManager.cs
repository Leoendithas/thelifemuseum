using UnityEngine;

public class PlaneClickManager : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Left click
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                // Check if the hit object has a Video Trigger
                if (hit.collider.TryGetComponent(out PlaneVideoTrigger videoTrigger))
                {
                    videoTrigger.PlayVideo();
                }
                // If not, check if it has an Audio Trigger
                else if (hit.collider.TryGetComponent(out PlaneAudioTrigger audioTrigger))
                {
                    audioTrigger.PlayAudio();
                }
            }
        }
    }
}