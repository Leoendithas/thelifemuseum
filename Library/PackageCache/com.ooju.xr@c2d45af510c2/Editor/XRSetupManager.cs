using UnityEngine;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using System.Linq;

namespace OojuXRPlugin
{
    /// <summary>
    /// Manages XR setup and configuration operations
    /// </summary>
    public class XRSetupManager
    {
        private const string XR_PLUGIN_MANAGEMENT_PACKAGE = "com.unity.xr.management";
        private static OOJUXRSettings settings;

        /// <summary>
        /// Gets the current settings instance
        /// </summary>
        private static OOJUXRSettings Settings
        {
            get
            {
                if (settings == null)
                {
                    settings = OOJUXRSettings.GetOrCreateSettings();
                }
                return settings;
            }
        }

        /// <summary>
        /// Checks if XR Plugin Management package is installed and installs it if needed
        /// </summary>
        /// <returns>True if package is installed or installation was successful</returns>
        public static bool CheckAndInstallXRPluginManagement()
        {
            var listRequest = Client.List(true, false);
            while (!listRequest.IsCompleted) { }
            
            bool installed = listRequest.Result.Any(p => p.name == XR_PLUGIN_MANAGEMENT_PACKAGE);
            if (installed)
            {
                EditorUtility.DisplayDialog("XR Plugin Management", 
                    "XR Plugin Management package is already installed.", "OK");
                return true;
            }

            if (EditorUtility.DisplayDialog("XR Plugin Management Required", 
                "XR Plugin Management package is not installed. Would you like to install it now?", 
                "Install", "Cancel"))
            {
                Client.Add(XR_PLUGIN_MANAGEMENT_PACKAGE);
                EditorUtility.DisplayDialog("XR Plugin Management", 
                    "Installation started. Please check the Package Manager window.", "OK");
                return true;
            }

            return false;
        }

        /// <summary>
        /// Switches build target to Android and sets API Level to 32 (Android 12L)
        /// </summary>
        /// <returns>True if operation was successful</returns>
        public static bool SwitchToAndroidBuildTargetAndSetApiLevel()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
                EditorUtility.DisplayDialog("Build Target Switched", 
                    "Build target switched to Android.", "OK");
            }
            else
            {
                EditorUtility.DisplayDialog("Build Target", 
                    "Build target is already Android.", "OK");
            }

            PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)Settings.minAndroidApiLevel;
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)Settings.targetAndroidApiLevel;
            EditorUtility.DisplayDialog("API Level Set", 
                $"Android min/target API Level set to {Settings.minAndroidApiLevel} (Android 12L).", "OK");
            
            return true;
        }

        /// <summary>
        /// Validates XR setup and returns validation result
        /// </summary>
        /// <returns>True if XR setup is valid</returns>
        public static bool ValidateXRSetup()
        {
            // Check if XR Plugin Management is installed
            if (!CheckAndInstallXRPluginManagement())
            {
                return false;
            }

            // Check if build target is Android
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                EditorUtility.DisplayDialog("Build Target Error", 
                    "Build target must be set to Android for XR development.", "OK");
                return false;
            }

            // Check Android API Level
            if (PlayerSettings.Android.minSdkVersion < (AndroidSdkVersions)Settings.minAndroidApiLevel)
            {
                EditorUtility.DisplayDialog("API Level Error", 
                    $"Android min SDK version must be at least {Settings.minAndroidApiLevel} (Android 12L).", "OK");
                return false;
            }

            return true;
        }
    }
} 