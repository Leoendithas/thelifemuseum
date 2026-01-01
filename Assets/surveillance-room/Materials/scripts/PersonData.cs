using UnityEngine;

public class PersonData : MonoBehaviour
{
    [Header("Person's Details")]
    [Tooltip("The person's current age.")]
    [Range(0, 150)]
    public int currentAge;

    [Tooltip("The average life expectancy to compare against.")]
    [Range(1, 150)]
    public int lifeExpectancy = 85; // A reasonable default

    /// <summary>
    /// Calculates the life percentage as a value between 0.0 and 1.0.
    /// </summary>
    public float GetLifePercentage()
    {
        // We cast to float to ensure we get a decimal result, not just 0 or 1.
        return (float)currentAge / (float)lifeExpectancy;
    }
}