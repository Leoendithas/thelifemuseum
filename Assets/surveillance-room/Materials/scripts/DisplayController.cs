using UnityEngine;
using UnityEngine.UI; // Required for using the Slider

public class DisplayController : MonoBehaviour
{
    [Header("Component References")]
    [Tooltip("The PersonData script holding the age information.")]
    public PersonData personData;

    [Tooltip("The UI Slider that will act as the life bar.")]
    public Slider lifeBarSlider;

    // You can add references to your PlaneVideoTrigger or PlaneAudioTrigger here if needed.
    // public PlaneVideoTrigger videoTrigger;

    void Start()
    {
        // Make sure all references are set
        if (personData == null || lifeBarSlider == null)
        {
            Debug.LogError("Please assign PersonData and the Life Bar Slider in the Inspector for " + gameObject.name);
            return;
        }

        UpdateDisplay();
    }

    /// <summary>
    /// Reads the data and updates the UI elements.
    /// </summary>
    public void UpdateDisplay()
    {
        // Get the percentage (a value from 0.0 to 1.0)
        float lifePercentage = personData.GetLifePercentage();

        // Set the slider's value directly to this percentage.
        lifeBarSlider.value = lifePercentage;
    }
}