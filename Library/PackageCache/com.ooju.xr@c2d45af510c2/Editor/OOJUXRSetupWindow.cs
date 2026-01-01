using UnityEditor;
using UnityEngine;
using System.IO;
using OojuXRPlugin;
using System.Linq;
using System;

namespace OojuXRPlugin
{
    public class OOJUXRSetupWindow : EditorWindow
    {
        private UIStyles styles;
        private int selectedSkybox = 0;
        private string[] skyboxOptions = { "Indoor", "Outdoor", "Sky", "City", "Custom" };
        private bool showXRGuide = false;

        // OOJU Manager Interaction 버튼 색상과 동일하게 적용
        private static readonly Color ButtonBgColor = new Color32(0x67, 0x67, 0x67, 0xFF); // #676767
        private static readonly Color ButtonTextColor = new Color32(0xDA, 0xDA, 0xDA, 0xFF); // #DADADA

        [MenuItem("OOJU/XR Setup")]
        public static void ShowWindow()
        {
            GetWindow<OOJUXRSetupWindow>("OOJU XR Setup");
        }

        private void OnEnable()
        {
            styles = new UIStyles();
            selectedSkybox = EditorPrefs.GetInt("OOJU_SelectedSkybox", 0);
        }

        private void OnGUI()
        {
            if (styles == null)
                styles = new UIStyles();
            if (!styles.IsInitialized)
                styles.Initialize();

            // Header bar (logo, title, website button)
            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            Texture2D logo = Resources.Load<Texture2D>("ooju_logo");
            if (logo != null)
                GUILayout.Label(logo, GUILayout.Width(40), GUILayout.Height(40));
            GUILayout.Label("OOJU", new GUIStyle(EditorStyles.boldLabel) { fontSize = 20, alignment = TextAnchor.MiddleCenter }, GUILayout.Height(40));
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Website", GUILayout.Width(80), GUILayout.Height(24)))
            {
                Application.OpenURL("https://www.ooju.world/");
            }
            EditorGUILayout.EndHorizontal();
            GUILayout.Space(8);

            // Use scroll view to prevent text clipping
            Vector2 scrollPos = Vector2.zero;
            scrollPos = EditorGUILayout.BeginScrollView(scrollPos, GUILayout.ExpandHeight(true));

            DrawXRSetupTab();

            EditorGUILayout.EndScrollView();
        }

        private void DrawXRSetupTab()
        {
            float buttonWidth = XRSetupUI.CalculateButtonWidth(position.width);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            GUILayout.Space(16);

            // Project Setup Section
            DrawProjectSetupSection(buttonWidth);
            GUILayout.Space(16);

            // Scene Setup Section
            DrawSceneSetupSection(buttonWidth);
            GUILayout.Space(16);

            // Skybox Setup Section
            DrawSkyboxSetupSection(buttonWidth);
            GUILayout.Space(16);

            EditorGUILayout.EndVertical();
        }

        private void DrawProjectSetupSection(float buttonWidth)
        {
            // Section icon and title
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label(EditorGUIUtility.IconContent("d_Settings"), GUILayout.Width(22), GUILayout.Height(22));
            GUIStyle sectionTitleStyle = new GUIStyle(EditorStyles.boldLabel);
            sectionTitleStyle.fontSize = 14;
            sectionTitleStyle.wordWrap = true;
            EditorGUILayout.LabelField("Get Started with XR", sectionTitleStyle);
            EditorGUILayout.EndHorizontal();
            GUILayout.Space(2);
            // Description
            GUIStyle descLabelStyle = new GUIStyle(EditorStyles.label);
            descLabelStyle.wordWrap = true;
            EditorGUILayout.LabelField("Let's get your project ready for XR! Just click the button below and we'll handle everything for you.", descLabelStyle);
            GUILayout.Space(8);
            // Button
            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            Color prevBg = GUI.backgroundColor;
            Color prevContent = GUI.contentColor;
            GUI.backgroundColor = ButtonBgColor;
            GUI.contentColor = ButtonTextColor;
            if (GUILayout.Button("Prepare XR Project", GUILayout.Width(buttonWidth), GUILayout.Height(30)))
            {
                XRSetupManager.CheckAndInstallXRPluginManagement();
                XRSetupManager.SwitchToAndroidBuildTargetAndSetApiLevel();
            }
            GUI.backgroundColor = prevBg;
            GUI.contentColor = prevContent;
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();
        }

        private void DrawSceneSetupSection(float buttonWidth)
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label(EditorGUIUtility.IconContent("d_UnityEditor.SceneView"), GUILayout.Width(22), GUILayout.Height(22));
            GUIStyle sectionTitleStyle = new GUIStyle(EditorStyles.boldLabel);
            sectionTitleStyle.fontSize = 14;
            sectionTitleStyle.wordWrap = true;
            EditorGUILayout.LabelField("Set Up Your Scene", sectionTitleStyle);
            EditorGUILayout.EndHorizontal();
            GUILayout.Space(2);
            GUIStyle descLabelStyle = new GUIStyle(EditorStyles.label);
            descLabelStyle.wordWrap = true;
            EditorGUILayout.LabelField("Set up your scene for VR or MR in a snap! Add cameras and hand tracking with just one click.", descLabelStyle);
            GUILayout.Space(8);
            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            Color prevBg = GUI.backgroundColor;
            Color prevContent = GUI.contentColor;
            GUI.backgroundColor = ButtonBgColor;
            GUI.contentColor = ButtonTextColor;
            if (GUILayout.Button("Set VR Scene", GUILayout.Width(buttonWidth), GUILayout.Height(28)))
            {
                XRSceneSetup.SetupXRScene();
            }
            GUI.backgroundColor = prevBg;
            GUI.contentColor = prevContent;
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();
            GUILayout.Space(4);
            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            prevBg = GUI.backgroundColor;
            prevContent = GUI.contentColor;
            GUI.backgroundColor = ButtonBgColor;
            GUI.contentColor = ButtonTextColor;
            if (GUILayout.Button("Set MR Scene", GUILayout.Width(buttonWidth), GUILayout.Height(28)))
            {
                XRSceneSetup.SetupPassthroughAndRealHands();
            }
            GUI.backgroundColor = prevBg;
            GUI.contentColor = prevContent;
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();
        }

        private void DrawSkyboxSetupSection(float buttonWidth)
        {
            EditorGUILayout.BeginHorizontal();
            // Change icon to d_Toolbar Plus (+ icon)
            GUILayout.Label(EditorGUIUtility.IconContent("d_Toolbar Plus"), GUILayout.Width(22), GUILayout.Height(22));
            GUIStyle sectionTitleStyle = new GUIStyle(EditorStyles.boldLabel);
            sectionTitleStyle.fontSize = 14;
            sectionTitleStyle.wordWrap = true;
            EditorGUILayout.LabelField("Choose a Sky for Your World", sectionTitleStyle);
            EditorGUILayout.EndHorizontal();
            GUILayout.Space(2);
            GUIStyle descLabelStyle = new GUIStyle(EditorStyles.label);
            descLabelStyle.wordWrap = true;
            EditorGUILayout.LabelField("Change the mood of your scene with a beautiful skybox. Pick one and see the magic!", descLabelStyle);
            GUILayout.Space(8);
            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            int newSelectedSkybox = EditorGUILayout.Popup(selectedSkybox, skyboxOptions, GUILayout.Width(buttonWidth - 110));
            if (newSelectedSkybox != selectedSkybox)
            {
                EditorPrefs.SetInt("OOJU_SelectedSkybox", newSelectedSkybox);
                selectedSkybox = newSelectedSkybox;
            }
            Color prevBg = GUI.backgroundColor;
            Color prevContent = GUI.contentColor;
            GUI.backgroundColor = ButtonBgColor;
            GUI.contentColor = ButtonTextColor;
            if (GUILayout.Button("Apply", GUILayout.Width(100), GUILayout.Height(24)))
            {
                if (selectedSkybox == 4) // Custom option
                {
                    string path = EditorUtility.OpenFilePanelWithFilters(
                        "Select HDRi Texture",
                        "",
                        new string[] { "HDR/EXR files", "hdr,exr", "All files", "*" }
                    );
                    if (!string.IsNullOrEmpty(path))
                    {
                        string projectPath = HandleCustomSkyboxPath(path);
                        if (!string.IsNullOrEmpty(projectPath))
                        {
                            SkyboxManager.SetCustomSkybox(projectPath);
                        }
                    }
                }
                else
                {
                    SkyboxManager.SetSkyboxByType(skyboxOptions[selectedSkybox]);
                }
            }
            GUI.backgroundColor = prevBg;
            GUI.contentColor = prevContent;
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();
        }

        private string HandleCustomSkyboxPath(string path)
        {
            string skyboxDir = "Assets/OOJU/XR/Skybox";
            string projectPath = path;

            if (path.StartsWith(Application.dataPath))
            {
                projectPath = "Assets" + path.Substring(Application.dataPath.Length);
                if (!projectPath.StartsWith(skyboxDir))
                {
                    string fileName = Path.GetFileName(path);
                    string destPath = Path.Combine(skyboxDir, fileName);
                    if (!Directory.Exists(skyboxDir))
                        Directory.CreateDirectory(skyboxDir);
                    File.Copy(path, destPath, true);
                    AssetDatabase.Refresh();
                    projectPath = destPath;
                }
            }
            else
            {
                string fileName = Path.GetFileName(path);
                string destPath = Path.Combine(skyboxDir, fileName);
                try
                {
                    if (!Directory.Exists(skyboxDir))
                    {
                        Directory.CreateDirectory(skyboxDir);
                    }
                    File.Copy(path, destPath, true);
                    AssetDatabase.Refresh();
                    projectPath = destPath;
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"Error copying file: {e.Message}");
                    EditorUtility.DisplayDialog("Error", "Failed to copy HDRi file to project.", "OK");
                    return null;
                }
            }

            return projectPath;
        }
    }
} 