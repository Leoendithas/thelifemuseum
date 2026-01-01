using UnityEngine;
using UnityEditor;
using System.IO;

namespace OojuXRPlugin
{
    /// <summary>
    /// Manages skybox operations including setting up and changing skybox materials
    /// </summary>
    public class SkyboxManager
    {
        private const string PACKAGE_SKYBOX_DIR = "Packages/com.ooju.xrsetup/Skybox/";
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
        /// Sets the skybox based on the selected type
        /// </summary>
        /// <param name="type">Type of skybox to set (Indoor, Outdoor, Sky, City, Custom)</param>
        public static void SetSkyboxByType(string type)
        {
            string matName = $"Skybox_{type}.mat";
            string textureName = $"{type}.exr";
            string matPath = GetSkyboxAssetPath(matName);
            string texturePath = GetSkyboxAssetPath(textureName);

            EnsureDirectoryExists(Settings.customSkyboxDirectory);

            Texture2D hdriTexture = LoadHDRITexture(texturePath);
            if (hdriTexture == null)
            {
                return;
            }

            Material skyboxMat = CreateOrUpdateSkyboxMaterial(hdriTexture, matPath);
            if (skyboxMat != null)
            {
                ApplySkyboxToScene(skyboxMat, type);
            }
        }

        /// <summary>
        /// Sets a custom skybox from a user-selected HDRi file
        /// </summary>
        /// <param name="texturePath">Path to the HDRi texture file</param>
        public static void SetCustomSkybox(string texturePath)
        {
            AssetDatabase.Refresh();
            Texture2D hdriTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            if (hdriTexture == null)
            {
                EditorUtility.DisplayDialog("Error", $"Could not load HDRi texture at path: {texturePath}", "OK");
                return;
            }

            string fileName = Path.GetFileNameWithoutExtension(texturePath);
            string matPath = Path.Combine(Settings.customSkyboxDirectory, $"Skybox_{fileName}.mat");
            EnsureDirectoryExists(Path.GetDirectoryName(matPath));

            Material skyboxMat = CreateOrUpdateSkyboxMaterial(hdriTexture, matPath);
            if (skyboxMat != null)
            {
                ApplySkyboxToScene(skyboxMat, "Custom");
            }
        }

        private static void EnsureDirectoryExists(string directory)
        {
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        private static bool CopyTextureFromPackage(string sourcePath, string destPath)
        {
            if (File.Exists(sourcePath))
            {
                File.Copy(sourcePath, destPath, true);
                AssetDatabase.ImportAsset(destPath);
                return true;
            }
            
            EditorUtility.DisplayDialog("Error", $"HDRi texture not found in package: {sourcePath}", "OK");
            return false;
        }

        private static Texture2D LoadHDRITexture(string texturePath)
        {
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            if (texture == null)
            {
                EditorUtility.DisplayDialog("Error", $"HDRi texture not found: {texturePath}", "OK");
            }
            return texture;
        }

        private static Material CreateOrUpdateSkyboxMaterial(Texture2D hdriTexture, string matPath)
        {
            Material skyboxMat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (skyboxMat == null)
            {
                skyboxMat = new Material(Shader.Find("Skybox/Panoramic"));
                ConfigureSkyboxMaterial(skyboxMat, hdriTexture);
                AssetDatabase.CreateAsset(skyboxMat, matPath);
                AssetDatabase.SaveAssets();
            }
            else
            {
                ConfigureSkyboxMaterial(skyboxMat, hdriTexture);
                EditorUtility.SetDirty(skyboxMat);
                AssetDatabase.SaveAssets();
            }
            return skyboxMat;
        }

        private static void ConfigureSkyboxMaterial(Material material, Texture2D hdriTexture)
        {
            material.SetTexture("_MainTex", hdriTexture);
            material.SetFloat("_Exposure", 1.0f);
            material.SetFloat("_Rotation", 0f);
            material.SetInt("_Mapping", 1); // LatLong mapping
        }

        private static void ApplySkyboxToScene(Material skyboxMat, string type)
        {
            RenderSettings.skybox = skyboxMat;
            EditorUtility.DisplayDialog("Skybox Changed", $"{type} skybox has been applied.", "OK");
        }

        // Helper function to get HDRi or material path from multiple locations
        private static string GetSkyboxAssetPath(string fileName)
        {
            // 1. Try Assets/OOJU/XR/Skybox
            string assetsPath1 = $"Assets/OOJU/XR/Skybox/{fileName}";
            if (File.Exists(assetsPath1) || AssetDatabase.LoadAssetAtPath<Object>(assetsPath1) != null)
                return assetsPath1;
            // 2. Try Assets/OOJUXR/ooju-unity-xr/Skybox
            string assetsPath2 = $"Assets/OOJUXR/ooju-unity-xr/Skybox/{fileName}";
            if (File.Exists(assetsPath2) || AssetDatabase.LoadAssetAtPath<Object>(assetsPath2) != null)
                return assetsPath2;
            // 3. Try Packages/com.ooju.xrsetup/Skybox
            string packagesPath = $"Packages/com.ooju.xrsetup/Skybox/{fileName}";
            if (File.Exists(packagesPath) || AssetDatabase.LoadAssetAtPath<Object>(packagesPath) != null)
                return packagesPath;
            return assetsPath1; // Default: return Assets/OOJU/XR/Skybox path
        }
    }
} 