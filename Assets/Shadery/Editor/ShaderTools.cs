using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Shadery.EditorTools
{
    /// <summary>
    /// Wspólne akcje przewodnika: otwieranie scen i shaderów, zaznaczanie materiałów,
    /// odświeżanie okna Scene (animacje _Time bez trybu Play), kopia shadera do ćwiczeń.
    /// </summary>
    public static class ShaderTools
    {
        public static ShaderLesson CurrentSceneLesson()
        {
            return Object.FindFirstObjectByType<ShaderLesson>();
        }

        public static Shader LoadShader(string file) => SceneBuilder.LoadShader(file);

        public static void OpenScene(Lesson lesson)
        {
            if (lesson == null || EditorApplication.isPlaying) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string path = SceneBuilder.ScenePath(lesson.scene);
            if (!File.Exists(path))
            {
                var def = SceneBuilder.Scenes.FirstOrDefault(d => d.file == lesson.scene);
                if (def.file == null) return;
                SceneBuilder.GenerateScene(def);
                SceneBuilder.UpdateBuildSettings();
            }
            EditorSceneManager.OpenScene(path);
        }

        /// <summary>Otwiera plik shadera w edytorze kodu (Visual Studio / Rider / VS Code).</summary>
        public static void OpenShader(string file)
        {
            var sh = LoadShader(file);
            if (sh == null)
            {
                Debug.LogWarning("[Shadery] Brak shadera " + file);
                return;
            }
            EditorGUIUtility.PingObject(sh);
            AssetDatabase.OpenAsset(sh);
        }

        public static void PingShader(string file)
        {
            var sh = LoadShader(file);
            if (sh == null) return;
            Selection.activeObject = sh;
            EditorGUIUtility.PingObject(sh);
        }

        public static bool ShaderHasError(string file)
        {
            var sh = LoadShader(file);
            return sh == null || ShaderUtil.ShaderHasError(sh);
        }

        static readonly System.Collections.Generic.Dictionary<string, KeyValuePairCache> s_ErrorCache =
            new System.Collections.Generic.Dictionary<string, KeyValuePairCache>();

        struct KeyValuePairCache
        {
            public double time;
            public string error;
        }

        /// <summary>Pierwszy błąd kompilacji shadera ("linia N: komunikat") albo null; wynik pamiętany przez 1,5 s.</summary>
        public static string FirstError(string file)
        {
            double now = EditorApplication.timeSinceStartup;
            if (s_ErrorCache.TryGetValue(file, out var c) && now - c.time < 1.5)
                return c.error;
            string err = FirstErrorUncached(file);
            s_ErrorCache[file] = new KeyValuePairCache { time = now, error = err };
            return err;
        }

        static string FirstErrorUncached(string file)
        {
            var sh = LoadShader(file);
            if (sh == null) return "brak pliku " + file + ".shader";
            if (!ShaderUtil.ShaderHasError(sh)) return null;
            foreach (var m in ShaderUtil.GetShaderMessages(sh))
                if (m.severity.ToString() == "Error")
                    return $"linia {m.line}: {m.message}";
            return "błąd kompilacji";
        }

        static int s_MaterialCursor;

        /// <summary>Zaznacza kolejny obiekt sceny używający materiału lekcji (Inspektor pokaże materiał).</summary>
        public static void SelectNextLessonObject(ShaderLesson lesson)
        {
            if (lesson == null || lesson.materials == null || lesson.materials.Length == 0) return;
            for (int attempt = 0; attempt < lesson.materials.Length; attempt++)
            {
                var mat = lesson.materials[s_MaterialCursor++ % lesson.materials.Length];
                if (mat == null) continue;
                var r = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)
                    .FirstOrDefault(x => x.sharedMaterials.Contains(mat));
                if (r != null)
                {
                    Selection.activeGameObject = r.gameObject;
                    EditorGUIUtility.PingObject(r.gameObject);
                    if (SceneView.lastActiveSceneView != null)
                        SceneView.lastActiveSceneView.Frame(r.bounds, false);
                }
                else
                {
                    Selection.activeObject = mat;
                    EditorGUIUtility.PingObject(mat);
                }
                return;
            }
        }

        // ------------------------------------------------------------ Always Refresh

        public static bool AlwaysRefresh
        {
            get
            {
                var sv = SceneView.lastActiveSceneView;
                return sv != null && sv.sceneViewState.alwaysRefreshEnabled;
            }
            set
            {
                foreach (SceneView sv in SceneView.sceneViews)
                {
                    if (value) sv.sceneViewState.fxEnabled = true;
                    sv.sceneViewState.alwaysRefresh = value;
                    sv.Repaint();
                }
            }
        }

        // ------------------------------------------------------------ kopia do ćwiczeń

        /// <summary>
        /// Kopiuje shader lekcji do Assets/Shadery/Moje (z nową nazwą w menu "Moje/..."),
        /// tworzy materiał i przypisuje go do zaznaczonego obiektu albo do nowej kuli "Twoj_obiekt".
        /// </summary>
        public static void CopyForExercise(string shaderFile, ShaderLesson lesson)
        {
            var src = LoadShader(shaderFile);
            if (src == null) return;
            SceneBuilder.EnsureFolder(SceneBuilder.MyDir);

            string srcPath = AssetDatabase.GetAssetPath(src);
            string baseName = "Moj_" + shaderFile;
            string dstPath = AssetDatabase.GenerateUniqueAssetPath($"{SceneBuilder.MyDir}/{baseName}.shader");
            string newName = Path.GetFileNameWithoutExtension(dstPath);

            string code = File.ReadAllText(srcPath);
            code = Regex.Replace(code, "^\\s*Shader\\s+\"[^\"]*\"", m => "Shader \"Moje/" + newName + "\"", RegexOptions.Multiline);
            code = "// Kopia do ćwiczeń: " + srcPath + "\n// Zmieniaj kod i zapisuj (Ctrl+S) – Unity skompiluje shader i odświeży widok.\n" + code;
            File.WriteAllText(dstPath, code);
            AssetDatabase.ImportAsset(dstPath);
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(dstPath);

            // materiał: kopia wartości z materiału lekcji (jeśli jest) albo domyślne
            var mat = new Material(shader) { name = newName };
            var template = lesson != null && lesson.materials != null
                ? lesson.materials.FirstOrDefault(m => m != null && m.shader == src)
                : null;
            if (template != null)
            {
                mat.CopyPropertiesFromMaterial(template);
                mat.shader = shader;
            }
            string matPath = AssetDatabase.GenerateUniqueAssetPath($"{SceneBuilder.MyDir}/{newName}.mat");
            AssetDatabase.CreateAsset(mat, matPath);

            // obiekt docelowy
            GameObject target = Selection.activeGameObject;
            if (target == null || target.GetComponent<MeshRenderer>() == null)
            {
                target = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                target.name = "Twoj_obiekt_" + newName;
                target.transform.position = lesson != null ? lesson.exerciseSpot : new Vector3(0f, 0.6f, -2.5f);
                target.transform.localScale = Vector3.one * 1.2f;
                Undo.RegisterCreatedObjectUndo(target, "Twój obiekt");
            }
            var r = target.GetComponent<MeshRenderer>();
            Undo.RecordObject(r, "Przypisz materiał");
            r.sharedMaterial = mat;
            EditorSceneManager.MarkSceneDirty(target.scene);

            Selection.activeGameObject = target;
            EditorGUIUtility.PingObject(shader);
            AssetDatabase.OpenAsset(shader);
            Debug.Log($"[Shadery] Utworzono {dstPath} i {matPath}; materiał przypisany do obiektu {target.name}.");
        }
    }
}
