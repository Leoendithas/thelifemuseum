using UnityEngine;
using UnityEditor;

namespace OojuXRPlugin
{
    /// <summary>
    /// Handles UI-related functionality for XR setup window
    /// </summary>
    public class XRSetupUI
    {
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
        /// Draws the header bar with logo and website link
        /// </summary>
        public static void DrawHeaderBar()
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            
            Texture2D logo = Resources.Load<Texture2D>("ooju_logo");
            if (logo != null)
            {
                GUILayout.Label(logo, GUILayout.Width(40), GUILayout.Height(40));
            }
            
            GUILayout.Label("OOJU", new GUIStyle(EditorStyles.boldLabel) 
            { 
                fontSize = 20, 
                alignment = TextAnchor.MiddleCenter 
            }, GUILayout.Height(40));
            
            GUILayout.FlexibleSpace();
            
            if (GUILayout.Button("Website", GUILayout.Width(80), GUILayout.Height(24)))
            {
                Application.OpenURL("https://www.ooju.world/");
            }
            
            EditorGUILayout.EndHorizontal();
            GUILayout.Space(8);
        }

        /// <summary>
        /// Draws a section with a title and description
        /// </summary>
        public static void BeginSection(string title, string description)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            GUILayout.Space(Settings.defaultSpacing);
            
            EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
            GUILayout.Space(5);
            EditorGUILayout.LabelField(description, EditorStyles.miniLabel);
            GUILayout.Space(Settings.defaultSpacing);
        }

        /// <summary>
        /// Ends a section
        /// </summary>
        public static void EndSection()
        {
            GUILayout.Space(Settings.defaultSpacing);
            EditorGUILayout.EndVertical();
        }

        /// <summary>
        /// Draws a centered button
        /// </summary>
        public static bool DrawCenteredButton(string text, string tooltip = "", float width = -1)
        {
            if (width < 0)
            {
                width = Settings.defaultButtonWidth;
            }

            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            
            bool result = GUILayout.Button(
                new GUIContent(text, tooltip),
                GUILayout.Width(width),
                GUILayout.Height(Settings.defaultButtonHeight)
            );
            
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();
            
            return result;
        }

        /// <summary>
        /// Draws a foldout section
        /// </summary>
        public static bool DrawFoldout(bool isExpanded, string title, string content)
        {
            isExpanded = EditorGUILayout.Foldout(isExpanded, title, true, EditorStyles.foldout);
            if (isExpanded)
            {
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField(content, EditorStyles.wordWrappedLabel);
                EditorGUILayout.EndVertical();
            }
            return isExpanded;
        }

        /// <summary>
        /// Calculates button width based on window width
        /// </summary>
        public static float CalculateButtonWidth(float windowWidth)
        {
            float contentWidth = windowWidth - 40f; // 20px margin on each side
            return Mathf.Min(Settings.defaultButtonWidth, contentWidth * 0.8f);
        }
    }
} 