using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace OojuXRPlugin
{
    public class XRSceneSetup
    {
        // Helper function to load prefab from multiple locations
        private static GameObject LoadPrefab(string prefabName)
        {
            string prefabPathPackages = $"Packages/com.ooju.xr/Prefabs/{prefabName}";
            return AssetDatabase.LoadAssetAtPath<GameObject>(prefabPathPackages);
        }

        public static void SetupXRScene()
        {
            // Get current scene
            Scene currentScene = SceneManager.GetActiveScene();

            // Remove all existing cameras in the scene
            // Changed to FindObjectsByType for better performance and to avoid deprecation warning
            Camera[] cameras = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
            foreach (Camera cam in cameras)
            {
                Object.DestroyImmediate(cam.gameObject);
            }

            // Path to the prefab in Packages and Assets
            string prefabName = "OOJU_XR_Setup_Hands.prefab";
            GameObject prefab = LoadPrefab(prefabName);
            if (prefab != null)
            {
                // Instantiate the prefab in the scene
                PrefabUtility.InstantiatePrefab(prefab);
            }
            else
            {
                EditorUtility.DisplayDialog("Prefab Missing", $"{prefabName} prefab not found.", "OK");
                return;
            }

            // Mark scene as dirty and save
            EditorSceneManager.MarkSceneDirty(currentScene);
            EditorSceneManager.SaveScene(currentScene);

            EditorUtility.DisplayDialog("Success", "OOJU XR Setup Hands prefab added to the scene!", "OK");
        }

        public static void SetupPassthroughAndRealHands()
        {
            // Get current scene
            Scene currentScene = SceneManager.GetActiveScene();

            // Remove all existing cameras in the scene
            // Changed to FindObjectsByType for better performance and to avoid deprecation warning
            Camera[] cameras = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
            foreach (Camera cam in cameras)
            {
                Object.DestroyImmediate(cam.gameObject);
            }

            // List of prefab names to add
            string[] prefabNames = {
                "OOJU_XR_Camera Rig.prefab",
                "OOJU_XR_Passthrough.prefab",
                "OOJU_XR_Real_Hands.prefab"
            };

            // Try to add each prefab from Packages first, then Assets
            foreach (string prefabName in prefabNames)
            {
                GameObject prefab = LoadPrefab(prefabName);
                if (prefab != null)
                {
                    // Instantiate the prefab in the scene
                    PrefabUtility.InstantiatePrefab(prefab);
                }
                else
                {
                    EditorUtility.DisplayDialog("Prefab Missing", $"{prefabName} not found in either Packages or Assets folder.", "OK");
                    return;
                }
            }

            // Mark scene as dirty and save
            EditorSceneManager.MarkSceneDirty(currentScene);
            EditorSceneManager.SaveScene(currentScene);

            EditorUtility.DisplayDialog("Success", "Passthrough & Real Hands prefabs added to the scene!", "OK");
        }
    }
} 