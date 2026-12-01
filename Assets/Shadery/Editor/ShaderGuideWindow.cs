using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Shadery.EditorTools
{
    /// <summary>
    /// Okno "Shadery > Przewodnik krok po kroku": lista kroków kursu, a dla wybranego kroku –
    /// opis, najważniejszy kod, instrukcja z polami do odhaczania, podpowiedzi odsłaniane po kolei,
    /// ćwiczenie i przyciski (otwórz scenę / shader, zaznacz materiał, Always Refresh, kopia do ćwiczeń).
    /// Wszystko działa w trybie edycji – bez uruchamiania gry.
    /// </summary>
    public class ShaderGuideWindow : EditorWindow
    {
        int m_Selected;
        Vector2 m_ListScroll;
        Vector2 m_Scroll;
        GUIStyle m_Wrap, m_Title, m_Code, m_Box, m_StepDone;
        Font m_Mono;

        [MenuItem("Shadery/Przewodnik krok po kroku", priority = -10)]
        public static void ShowWindow()
        {
            var w = GetWindow<ShaderGuideWindow>("Shadery – przewodnik");
            w.minSize = new Vector2(760, 480);
            w.SelectCurrentScene();
        }

        public static void ShowFor(int lessonIndex)
        {
            var w = GetWindow<ShaderGuideWindow>("Shadery – przewodnik");
            w.minSize = new Vector2(760, 480);
            w.m_Selected = Mathf.Clamp(lessonIndex, 0, Lessons.All.Length - 1);
            w.Repaint();
        }

        void OnEnable()
        {
            EditorSceneManagerHook(true);
            SelectCurrentScene();
        }

        void OnDisable() => EditorSceneManagerHook(false);

        void EditorSceneManagerHook(bool on)
        {
            UnityEditor.SceneManagement.EditorSceneManager.activeSceneChangedInEditMode -= OnSceneChanged;
            if (on) UnityEditor.SceneManagement.EditorSceneManager.activeSceneChangedInEditMode += OnSceneChanged;
        }

        void OnSceneChanged(Scene a, Scene b)
        {
            SelectCurrentScene();
            Repaint();
        }

        void SelectCurrentScene()
        {
            int idx = Lessons.IndexOf(SceneManager.GetActiveScene().name);
            if (idx >= 0) m_Selected = idx;
        }

        void InitStyles()
        {
            if (m_Wrap != null) return;
            m_Wrap = new GUIStyle(EditorStyles.label) { wordWrap = true, richText = true, fontSize = 12 };
            m_Title = new GUIStyle(EditorStyles.boldLabel) { fontSize = 15, wordWrap = true };
            m_Box = new GUIStyle(EditorStyles.helpBox) { padding = new RectOffset(10, 10, 8, 8), richText = true, wordWrap = true, fontSize = 12 };
            m_StepDone = new GUIStyle(m_Wrap);
            m_StepDone.normal.textColor = new Color(0.45f, 0.75f, 0.45f);
            m_Mono = Font.CreateDynamicFontFromOSFont(new[] { "Consolas", "Cascadia Mono", "Courier New", "Menlo", "DejaVu Sans Mono" }, 12);
            m_Code = new GUIStyle(EditorStyles.textArea) { wordWrap = false, richText = false, fontSize = 12, font = m_Mono, padding = new RectOffset(8, 8, 6, 6) };
        }

        static string StepKey(int lesson, int step) => $"Shadery.Lesson{lesson}.Step{step}";
        static string HintKey(int lesson) => $"Shadery.Lesson{lesson}.Hints";

        static int DoneCount(int li)
        {
            var l = Lessons.All[li];
            int n = 0;
            for (int i = 0; i < l.steps.Length; i++)
                if (EditorPrefs.GetBool(StepKey(li, i), false)) n++;
            return n;
        }

        void OnGUI()
        {
            InitStyles();
            using (new EditorGUILayout.HorizontalScope())
            {
                DrawList();
                DrawLesson();
            }
        }

        void DrawList()
        {
            using (new EditorGUILayout.VerticalScope(GUILayout.Width(250)))
            {
                EditorGUILayout.Space(4);
                EditorGUILayout.LabelField("Kroki kursu", EditorStyles.boldLabel);
                m_ListScroll = EditorGUILayout.BeginScrollView(m_ListScroll);
                for (int i = 0; i < Lessons.All.Length; i++)
                {
                    var l = Lessons.All[i];
                    int done = DoneCount(i);
                    string mark = done == l.steps.Length ? "✔ " : done > 0 ? "◐ " : "   ";
                    string label = mark + l.title.Replace("Krok ", "").Replace(" – ", ". ");
                    var style = new GUIStyle(i == m_Selected ? EditorStyles.helpBox : EditorStyles.label) { wordWrap = true, fontSize = 11 };
                    if (GUILayout.Button(label, style))
                    {
                        m_Selected = i;
                        m_Scroll = Vector2.zero;
                        GUI.FocusControl(null);
                    }
                }
                EditorGUILayout.EndScrollView();
                EditorGUILayout.Space(4);
                if (GUILayout.Button("Generuj wszystkie sceny"))
                    EditorApplication.delayCall += SceneBuilder.GenerateAllMenu;
                if (GUILayout.Button("Wyczyść odhaczone kroki"))
                {
                    for (int li = 0; li < Lessons.All.Length; li++)
                    {
                        for (int s = 0; s < Lessons.All[li].steps.Length; s++)
                            EditorPrefs.DeleteKey(StepKey(li, s));
                        EditorPrefs.DeleteKey(HintKey(li));
                    }
                }
                EditorGUILayout.Space(4);
            }
        }

        void DrawLesson()
        {
            var l = Lessons.All[m_Selected];
            var sceneLesson = ShaderTools.CurrentSceneLesson();
            bool sceneOpen = SceneManager.GetActiveScene().name == l.scene;

            using (new EditorGUILayout.VerticalScope())
            {
                m_Scroll = EditorGUILayout.BeginScrollView(m_Scroll);
                EditorGUILayout.Space(6);
                EditorGUILayout.LabelField(l.title, m_Title);
                EditorGUILayout.Space(2);

                // --- przyciski ---
                using (new EditorGUILayout.HorizontalScope())
                {
                    GUI.enabled = !EditorApplication.isPlaying;
                    if (GUILayout.Button(sceneOpen ? "Scena otwarta ✔" : "Otwórz scenę", GUILayout.Height(24)))
                    {
                        var lesson = l;
                        EditorApplication.delayCall += () => ShaderTools.OpenScene(lesson);
                    }
                    GUI.enabled = sceneOpen && sceneLesson != null;
                    if (GUILayout.Button("Zaznacz obiekt z materiałem", GUILayout.Height(24)))
                        ShaderTools.SelectNextLessonObject(sceneLesson);
                    GUI.enabled = true;
                    bool ar = ShaderTools.AlwaysRefresh;
                    bool nar = GUILayout.Toggle(ar, ar ? "Always Refresh: WŁ." : "Always Refresh: wył.", "Button", GUILayout.Height(24));
                    if (nar != ar) ShaderTools.AlwaysRefresh = nar;
                }

                using (new EditorGUILayout.HorizontalScope())
                {
                    if (l.graph != null)
                        GUILayout.Label("Wzór w HLSL:", GUILayout.ExpandWidth(false));
                    foreach (var sh in l.shaders)
                    {
                        string err = ShaderTools.FirstError(sh);
                        var c = GUI.color;
                        if (err != null) GUI.color = new Color(1f, 0.6f, 0.6f);
                        if (GUILayout.Button(new GUIContent("Otwórz shader " + sh, "Otwiera plik w edytorze kodu"), GUILayout.Height(22)))
                            ShaderTools.OpenShader(sh);
                        GUI.color = c;
                        GUI.enabled = sceneOpen;
                        if (GUILayout.Button(new GUIContent("Kopia do ćwiczeń", "Kopiuje shader do Assets/Shadery/Moje, tworzy materiał i przypisuje go do zaznaczonego obiektu (albo nowej kuli)"), GUILayout.Height(22), GUILayout.Width(130)))
                        {
                            string file = sh;
                            var lesson = sceneLesson;
                            EditorApplication.delayCall += () => ShaderTools.CopyForExercise(file, lesson);
                        }
                        GUI.enabled = true;
                    }
                }

                foreach (var sh in l.shaders)
                {
                    string err = ShaderTools.FirstError(sh);
                    if (err != null)
                        EditorGUILayout.HelpBox($"Shader {sh} ma błąd kompilacji – {err}\nObiekty z tym shaderem są różowe. Szczegóły: zaznacz plik shadera (Inspektor) lub okno Console.", MessageType.Error);
                }
                if (!sceneOpen)
                    EditorGUILayout.HelpBox("Otwórz scenę tego kroku, aby korzystać z przycisków „Zaznacz” i „Kopia do ćwiczeń”.", MessageType.Info);

                // --- lekcje Shader Graph: graf ucznia i automatyczne sprawdzenie ---
                ShaderGraphTools.DrawSection(l, sceneOpen);

                // --- opis ---
                EditorGUILayout.Space(6);
                EditorGUILayout.LabelField(l.summary, m_Box);

                // --- kod ---
                EditorGUILayout.Space(4);
                EditorGUILayout.LabelField("Najważniejszy kod", EditorStyles.boldLabel);
                float codeHeight = m_Code.CalcHeight(new GUIContent(l.code), 2000f) + 6f;
                EditorGUILayout.SelectableLabel(l.code, m_Code, GUILayout.Height(codeHeight));

                // --- krok po kroku ---
                EditorGUILayout.Space(6);
                EditorGUILayout.LabelField($"Krok po kroku ({DoneCount(m_Selected)}/{l.steps.Length})", EditorStyles.boldLabel);
                for (int i = 0; i < l.steps.Length; i++)
                {
                    string key = StepKey(m_Selected, i);
                    bool done = EditorPrefs.GetBool(key, false);
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        bool nd = EditorGUILayout.Toggle(done, GUILayout.Width(18));
                        if (nd != done) EditorPrefs.SetBool(key, nd);
                        EditorGUILayout.LabelField($"{i + 1}. {l.steps[i]}", done ? m_StepDone : m_Wrap);
                    }
                }

                // --- podpowiedzi ---
                EditorGUILayout.Space(6);
                int shown = EditorPrefs.GetInt(HintKey(m_Selected), 0);
                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField($"Podpowiedzi ({shown}/{l.hints.Length})", EditorStyles.boldLabel);
                    GUI.enabled = shown < l.hints.Length;
                    if (GUILayout.Button("Pokaż następną podpowiedź", GUILayout.Width(190)))
                        EditorPrefs.SetInt(HintKey(m_Selected), shown + 1);
                    GUI.enabled = shown > 0;
                    if (GUILayout.Button("Ukryj", GUILayout.Width(60)))
                        EditorPrefs.SetInt(HintKey(m_Selected), 0);
                    GUI.enabled = true;
                }
                for (int i = 0; i < Mathf.Min(shown, l.hints.Length); i++)
                    EditorGUILayout.HelpBox(l.hints[i], MessageType.Info);

                // --- ćwiczenie ---
                EditorGUILayout.Space(6);
                EditorGUILayout.LabelField("Ćwiczenie", EditorStyles.boldLabel);
                EditorGUILayout.LabelField(l.exercise, m_Box);

                // --- nawigacja ---
                EditorGUILayout.Space(8);
                using (new EditorGUILayout.HorizontalScope())
                {
                    GUI.enabled = m_Selected > 0;
                    if (GUILayout.Button("◀ Poprzedni krok", GUILayout.Height(24)))
                    {
                        m_Selected--;
                        m_Scroll = Vector2.zero;
                    }
                    GUI.enabled = m_Selected < Lessons.All.Length - 1;
                    if (GUILayout.Button("Następny krok ▶", GUILayout.Height(24)))
                    {
                        m_Selected++;
                        m_Scroll = Vector2.zero;
                    }
                    GUI.enabled = true;
                }
                EditorGUILayout.Space(8);
                EditorGUILayout.EndScrollView();
            }
        }

        void OnInspectorUpdate() => Repaint();
    }
}
