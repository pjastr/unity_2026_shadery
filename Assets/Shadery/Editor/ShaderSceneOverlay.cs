using System;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Shadery.EditorTools
{
    /// <summary>
    /// Panel przewodnika w lewym dolnym rogu okna Scene (tryb edycji, bez Play):
    /// tytuł kroku, bieżąca instrukcja (◀ ▶), podpowiedź, przełącznik Always Refresh
    /// i przyciski: shader, materiał, pełny przewodnik. Można go zwinąć (▼).
    /// </summary>
    [InitializeOnLoad]
    static class ShaderSceneOverlay
    {
        const string PrefOpen = "Shadery.Overlay.Open";
        const string PrefStep = "Shadery.Overlay.Step.";
        const string PrefHint = "Shadery.Overlay.Hint";
        const float Width = 440f;

        static GUIStyle s_Back, s_Title, s_Text, s_HintStyle;
        static ShaderLesson s_Lesson;
        static double s_LookupTime;
        static string s_LookupScene;

        static ShaderSceneOverlay()
        {
            SceneView.duringSceneGui += OnSceneGUI;
        }

        static ShaderLesson CurrentLesson()
        {
            string scene = SceneManager.GetActiveScene().path;
            double now = EditorApplication.timeSinceStartup;
            if (s_Lesson == null || scene != s_LookupScene || now - s_LookupTime > 2.0)
            {
                s_Lesson = ShaderTools.CurrentSceneLesson();
                s_LookupScene = scene;
                s_LookupTime = now;
            }
            return s_Lesson;
        }

        static void InitStyles()
        {
            if (s_Back != null && s_Back.normal.background != null) return;
            var tex = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
            tex.SetPixel(0, 0, new Color(0.08f, 0.09f, 0.12f, 0.9f));
            tex.Apply();
            s_Back = new GUIStyle { normal = { background = tex } };
            s_Title = new GUIStyle(EditorStyles.boldLabel) { wordWrap = true, fontSize = 12, normal = { textColor = new Color(1f, 0.85f, 0.4f) } };
            s_Text = new GUIStyle(EditorStyles.label) { wordWrap = true, richText = true, fontSize = 12, normal = { textColor = new Color(0.92f, 0.93f, 0.95f) } };
            s_HintStyle = new GUIStyle(s_Text) { normal = { textColor = new Color(0.62f, 0.85f, 1f) } };
        }

        static void OnSceneGUI(SceneView sv)
        {
            if (EditorApplication.isPlaying) return;
            var comp = CurrentLesson();
            if (comp == null) return;
            var l = comp.Lesson;
            if (l == null) return;
            int li = Lessons.IndexOf(l.scene);

            InitStyles();
            Handles.BeginGUI();
            float viewH = sv.camera.pixelHeight / EditorGUIUtility.pixelsPerPoint;

            if (!EditorPrefs.GetBool(PrefOpen, true))
            {
                if (GUI.Button(new Rect(10f, viewH - 34f, 230f, 24f), "▲ Przewodnik – krok " + (li + 1)))
                    EditorPrefs.SetBool(PrefOpen, true);
                Handles.EndGUI();
                return;
            }

            int step = Mathf.Clamp(EditorPrefs.GetInt(PrefStep + li, 0), 0, l.steps.Length - 1);
            bool showHint = EditorPrefs.GetBool(PrefHint, false);
            string hint = l.hints.Length > 0 ? "Podpowiedź: " + l.hints[step % l.hints.Length] : "";
            string stepText = $"<b>{step + 1}/{l.steps.Length}.</b> {l.steps[step]}";

            float inner = Width - 20f;
            float h = 8f + s_Title.CalcHeight(new GUIContent(l.title), inner - 30f) + 4f
                      + s_Text.CalcHeight(new GUIContent(stepText), inner) + 6f
                      + 2f * 24f + 8f;
            if (showHint && hint.Length > 0)
                h += s_HintStyle.CalcHeight(new GUIContent(hint), inner) + 6f;
            string graphStatus = null;
            if (l.graph != null)
            {
                var results = ShaderGraphTools.Evaluate(l.graph);
                int ok = 0;
                foreach (var r in results) if (r.ok) ok++;
                graphStatus = $"Sprawdzenie grafu {l.graph.fileName}: <b>{ok}/{results.Count}</b>" + (ok == results.Count ? " ✔" : "  (szczegóły: Przewodnik)");
                h += s_Text.CalcHeight(new GUIContent(graphStatus), inner) + 4f;
            }

            var rect = new Rect(10f, viewH - h - 10f, Width, h);
            GUI.Box(rect, GUIContent.none, s_Back);
            GUILayout.BeginArea(new Rect(rect.x + 10f, rect.y + 6f, inner, rect.height - 8f));

            using (new GUILayout.HorizontalScope())
            {
                GUILayout.Label(l.title, s_Title);
                if (GUILayout.Button("▼", GUILayout.Width(24)))
                    EditorPrefs.SetBool(PrefOpen, false);
            }
            GUILayout.Label(stepText, s_Text);

            using (new GUILayout.HorizontalScope())
            {
                GUI.enabled = step > 0;
                if (GUILayout.Button("◀", GUILayout.Width(30), GUILayout.Height(22)))
                    EditorPrefs.SetInt(PrefStep + li, step - 1);
                GUI.enabled = step < l.steps.Length - 1;
                if (GUILayout.Button("▶", GUILayout.Width(30), GUILayout.Height(22)))
                    EditorPrefs.SetInt(PrefStep + li, step + 1);
                GUI.enabled = true;
                bool nh = GUILayout.Toggle(showHint, "Podpowiedź", "Button", GUILayout.Height(22));
                if (nh != showHint) EditorPrefs.SetBool(PrefHint, nh);
                bool ar = ShaderTools.AlwaysRefresh;
                bool nar = GUILayout.Toggle(ar, ar ? "Always Refresh ✔" : "Always Refresh", "Button", GUILayout.Height(22));
                if (nar != ar) ShaderTools.AlwaysRefresh = nar;
            }

            if (l.graph == null)
            {
                using (new GUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("Otwórz shader", GUILayout.Height(22)))
                        ShaderTools.OpenShader(l.shaders[0]);
                    if (GUILayout.Button("Zaznacz materiał", GUILayout.Height(22)))
                        ShaderTools.SelectNextLessonObject(comp);
                    if (GUILayout.Button("Przewodnik…", GUILayout.Height(22)))
                        ShaderGuideWindow.ShowFor(li);
                }
            }
            else
            {
                var task = l.graph;
                using (new GUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("1. Utwórz graf", GUILayout.Height(22)))
                        EditorApplication.delayCall += () => ShaderGraphTools.CreateGraph(task);
                    if (GUILayout.Button("2. Otwórz", GUILayout.Height(22)))
                        ShaderGraphTools.OpenGraph(task);
                    if (GUILayout.Button("3. Przypisz", GUILayout.Height(22)))
                        EditorApplication.delayCall += () => ShaderGraphTools.AssignGraph(task);
                    if (GUILayout.Button("Przewodnik…", GUILayout.Height(22)))
                        ShaderGuideWindow.ShowFor(li);
                }
            }

            if (graphStatus != null)
                GUILayout.Label(graphStatus, s_Text);
            if (showHint && hint.Length > 0)
                GUILayout.Label(hint, s_HintStyle);

            GUILayout.EndArea();
            Handles.EndGUI();
        }
    }

    /// <summary>
    /// Etykiety komponentów ShaderHint w oknie Scene: tytuł + bieżące wartości wybranych
    /// właściwości materiału (zmieniasz suwak w Inspektorze → etykieta pokazuje nową wartość).
    /// </summary>
    static class ShaderHintGizmos
    {
        public const string PrefLabels = "Shadery.Labels";
        static GUIStyle s_Style;

        [MenuItem("Shadery/Etykiety w oknie Scene (wł. ⁄ wył.)", priority = 30)]
        static void ToggleLabels()
        {
            EditorPrefs.SetBool(PrefLabels, !EditorPrefs.GetBool(PrefLabels, true));
            SceneView.RepaintAll();
        }

        [DrawGizmo(GizmoType.NonSelected | GizmoType.Selected | GizmoType.InSelectionHierarchy)]
        static void DrawHint(ShaderHint hint, GizmoType type)
        {
            if (!hint.showLabel || !EditorPrefs.GetBool(PrefLabels, true)) return;
            var cam = Camera.current;
            if (cam == null) return;
            Vector3 pos = hint.transform.position + hint.labelOffset;
            if ((cam.transform.position - pos).sqrMagnitude > 30f * 30f) return;

            if (s_Style == null || s_Style.normal.background == null)
            {
                var tex = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
                tex.SetPixel(0, 0, new Color(0.05f, 0.06f, 0.09f, 0.82f));
                tex.Apply();
                s_Style = new GUIStyle(EditorStyles.label)
                {
                    richText = true,
                    fontSize = 11,
                    alignment = TextAnchor.MiddleCenter,
                    padding = new RectOffset(6, 6, 3, 3),
                    normal = { background = tex, textColor = Color.white },
                };
            }

            var sb = new StringBuilder();
            sb.Append("<b>").Append(hint.title).Append("</b>");
            var r = hint.GetComponent<Renderer>();
            var m = r != null ? r.sharedMaterial : null;
            if (m != null && hint.properties != null)
                foreach (var p in hint.properties)
                    sb.Append('\n').Append(p).Append(" = ").Append(FormatValue(m, p));
            Handles.Label(pos, sb.ToString(), s_Style);
        }

        /// <summary>Wartość właściwości materiału jako tekst (z nazwami dla [Enum], [KeywordEnum], [Toggle]).</summary>
        public static string FormatValue(Material m, string property)
        {
            if (m == null || !m.HasProperty(property)) return "–";
            var shader = m.shader;
            int idx = shader.FindPropertyIndex(property);
            if (idx < 0) return "–";
            switch (shader.GetPropertyType(idx))
            {
                case ShaderPropertyType.Color:
                    var c = m.GetColor(property);
                    return $"({c.r:0.##}, {c.g:0.##}, {c.b:0.##}, {c.a:0.##})";
                case ShaderPropertyType.Vector:
                    var v = m.GetVector(property);
                    return $"({v.x:0.##}, {v.y:0.##}, {v.z:0.##}, {v.w:0.##})";
                case ShaderPropertyType.Texture:
                    var t = m.GetTexture(property);
                    return t != null ? t.name : "brak";
                case ShaderPropertyType.Int:
                    return m.GetInteger(property).ToString();
                default:
                    float f = m.GetFloat(property);
                    string named = EnumName(shader.GetPropertyAttributes(idx), f);
                    if (named != null) return named;
                    return Mathf.Approximately(f, Mathf.Round(f)) && Mathf.Abs(f) >= 1f ? f.ToString("0") : f.ToString("0.###");
            }
        }

        static string EnumName(string[] attributes, float value)
        {
            int iv = Mathf.RoundToInt(value);
            foreach (var a in attributes)
            {
                if (a.StartsWith("Toggle", StringComparison.Ordinal) || a.StartsWith("ToggleUI", StringComparison.Ordinal))
                    return iv != 0 ? "wł." : "wył.";
                int open = a.IndexOf('('), close = a.LastIndexOf(')');
                if (open < 0 || close <= open) continue;
                string[] args = a.Substring(open + 1, close - open - 1).Split(',');
                if (a.StartsWith("KeywordEnum", StringComparison.Ordinal))
                    return iv >= 0 && iv < args.Length ? args[iv].Trim() : iv.ToString();
                if (!a.StartsWith("Enum", StringComparison.Ordinal)) continue;
                if (args.Length == 1)
                {
                    Type type = null;
                    foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        type = asm.GetType(args[0].Trim());
                        if (type != null) break;
                    }
                    if (type != null && type.IsEnum)
                        return Enum.GetName(type, iv) ?? iv.ToString();
                }
                else
                {
                    for (int i = 0; i + 1 < args.Length; i += 2)
                        if (float.TryParse(args[i + 1].Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float ev)
                            && Mathf.RoundToInt(ev) == iv)
                            return args[i].Trim();
                }
            }
            return null;
        }
    }
}
