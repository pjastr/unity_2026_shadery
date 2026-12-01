using UnityEditor;
using UnityEngine;

namespace Shadery.EditorTools
{
    /// <summary>
    /// Inspektor komponentu ShaderHint: podpowiedź + kontrolki tylko najważniejszych właściwości
    /// materiału (z obsługą [Enum], [Toggle], [KeywordEnum] – jak w Inspektorze materiału).
    /// </summary>
    [CustomEditor(typeof(ShaderHint))]
    public class ShaderHintEditor : Editor
    {
        MaterialEditor m_MaterialEditor;
        Material m_Material;
        bool m_ShowSettings;

        void OnDisable()
        {
            if (m_MaterialEditor != null) DestroyImmediate(m_MaterialEditor);
        }

        public override void OnInspectorGUI()
        {
            var h = (ShaderHint)target;
            var wrap = new GUIStyle(EditorStyles.boldLabel) { wordWrap = true, fontSize = 13 };
            EditorGUILayout.LabelField(h.title, wrap);
            if (!string.IsNullOrEmpty(h.hint))
                EditorGUILayout.HelpBox(h.hint, MessageType.Info);

            var r = h.GetComponent<Renderer>();
            var mat = r != null ? r.sharedMaterial : null;
            if (mat != null)
            {
                if (m_MaterialEditor == null || m_Material != mat)
                {
                    if (m_MaterialEditor != null) DestroyImmediate(m_MaterialEditor);
                    m_MaterialEditor = (MaterialEditor)CreateEditor(mat);
                    m_Material = mat;
                }

                EditorGUILayout.LabelField($"Wypróbuj: materiał „{mat.name}” (shader {mat.shader.name})", EditorStyles.miniBoldLabel);
                if (h.properties != null)
                {
                    foreach (var p in h.properties)
                    {
                        if (!mat.HasProperty(p)) continue;
                        var mp = MaterialEditor.GetMaterialProperty(new Object[] { mat }, p);
                        m_MaterialEditor.ShaderProperty(mp, mp.displayName + "  (" + p + ")");
                    }
                }

                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("Zaznacz materiał"))
                    {
                        Selection.activeObject = mat;
                        EditorGUIUtility.PingObject(mat);
                    }
                    if (GUILayout.Button("Otwórz shader"))
                        AssetDatabase.OpenAsset(mat.shader);
                    if (GUILayout.Button("Przewodnik"))
                    {
                        var lesson = ShaderTools.CurrentSceneLesson();
                        ShaderGuideWindow.ShowFor(lesson != null ? Lessons.IndexOf(lesson.lessonScene) : 0);
                    }
                }
                EditorGUILayout.HelpBox("Zmiana materiału działa od razu, także bez trybu Play – i dotyczy wszystkich obiektów z tym materiałem.", MessageType.None);
            }

            EditorGUILayout.Space(4);
            m_ShowSettings = EditorGUILayout.Foldout(m_ShowSettings, "Ustawienia podpowiedzi");
            if (m_ShowSettings)
                DrawDefaultInspector();
        }
    }
}
