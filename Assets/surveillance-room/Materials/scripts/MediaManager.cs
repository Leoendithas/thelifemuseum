using System.Collections.Generic;
using UnityEngine;

public class MediaManager : MonoBehaviour
{
    // The Singleton pattern: a static property to hold the one instance of this class.
    public static MediaManager Instance { get; private set; }

    // THE ONE TRUE LIST of all playable media triggers.
    private List<IMediaTrigger> allTriggers = new List<IMediaTrigger>();

    private void Awake()
    {
        // Set up the singleton instance.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    // A method for triggers to add themselves to the master list.
    public void RegisterTrigger(IMediaTrigger trigger)
    {
        if (!allTriggers.Contains(trigger))
        {
            allTriggers.Add(trigger);
        }
    }

    // A method for triggers to remove themselves when they are destroyed.
    public void UnregisterTrigger(IMediaTrigger trigger)
    {
        if (allTriggers.Contains(trigger))
        {
            allTriggers.Remove(trigger);
        }
    }

    // The main method that any trigger can call to stop all OTHER triggers.
    public void StopAllTriggers(IMediaTrigger currentTrigger)
    {
        foreach (IMediaTrigger trigger in allTriggers)
        {
            // If the trigger in the list is not the one that called this method, stop it.
            if (trigger != currentTrigger)
            {
                trigger.StopPlayback();
            }
        }
    }
}