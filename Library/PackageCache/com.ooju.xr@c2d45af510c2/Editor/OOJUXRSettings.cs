using UnityEngine;
using UnityEditor;

namespace OojuXRPlugin
{
    /// <summary>
    /// ScriptableObject to store and manage OOJU XR settings
    /// </summary>
    public class OOJUXRSettings : ScriptableObject
    {
        private const string SETTINGS_PATH = "Assets/OOJU/XR/Settings/OOJUXRSettings.asset";

        [Header("Skybox Settings")]
        [Tooltip("Default skybox type to use")]
        public string defaultSkyboxType = "Indoor";
        
        [Tooltip("Custom skybox directory path")]
        public string customSkyboxDirectory = "Assets/OOJU/XR/Skybox";

        [Header("XR Settings")]
        [Tooltip("Minimum Android API Level required for XR")]
        public int minAndroidApiLevel = 32;
        
        [Tooltip("Target Android API Level for XR")]
        public int targetAndroidApiLevel = 32;

        [Header("UI Settings")]
        [Tooltip("Default button width in pixels")]
        public float defaultButtonWidth = 300f;
        
        [Tooltip("Default button height in pixels")]
        public float defaultButtonHeight = 30f;
        
        [Tooltip("Default spacing between UI elements in pixels")]
        public float defaultSpacing = 10f;

        /// <summary>
        /// Gets or creates the settings asset
        /// </summary>
        /// <returns>The OOJUXRSettings instance</returns>
        public static OOJUXRSettings GetOrCreateSettings()
        {
            var settings = AssetDatabase.LoadAssetAtPath<OOJUXRSettings>(SETTINGS_PATH);
            
            if (settings == null)
            {
                settings = ScriptableObject.CreateInstance<OOJUXRSettings>();
                
                // Ensure the directory exists
                string directory = System.IO.Path.GetDirectoryName(SETTINGS_PATH);
                if (!System.IO.Directory.Exists(directory))
                {
                    System.IO.Directory.CreateDirectory(directory);
                }
                
                AssetDatabase.CreateAsset(settings, SETTINGS_PATH);
                AssetDatabase.SaveAssets();
            }
            
            return settings;
        }

        /// <summary>
        /// Saves the current settings
        /// </summary>
        public void SaveSettings()
        {
            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssets();
        }
    }
} 