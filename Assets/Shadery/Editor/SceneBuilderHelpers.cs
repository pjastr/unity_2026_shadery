using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Shadery.EditorTools
{
    /// <summary>
    /// Pomocnicze funkcje generatora dla projektu o shaderach: materiały z własnych shaderów,
    /// tabliczki z napisami widoczne bez trybu Play, podpowiedzi przy obiektach,
    /// tekstury i siatki tworzone kodem.
    /// </summary>
    public static partial class SceneBuilder
    {
        public const string Params = "<b>A / D</b> – parametr   <b>W / S</b> – wartość";

        static readonly List<Transform> s_Signs = new List<Transform>();
        static ShaderLesson s_Lesson;

        // =====================================================================
        //  LEKCJA
        // =====================================================================

        /// <summary>Początek sceny-lekcji: światło, kamera, HUD z opisem lekcji, podłoga, znacznik ShaderLesson.</summary>
        public static ShaderLesson BeginLesson(string scene, string sceneHint, string controls = Params, float statusWidth = 560f)
        {
            var lesson = Lessons.Find(scene);
            if (lesson == null)
                throw new Exception("Brak lekcji dla sceny " + scene + " w Lessons.All");
            Begin(lesson.title, lesson.summary, sceneHint, controls, false, statusWidth, 640f);
            s_Lesson = Manager<ShaderLesson>();
            s_Lesson.lessonScene = scene;
            Floor();
            return s_Lesson;
        }

        public static void LessonMaterials(params Material[] materials)
        {
            if (s_Lesson != null) s_Lesson.materials = materials;
        }

        // =====================================================================
        //  MATERIAŁY Z WŁASNYCH SHADERÓW
        // =====================================================================

        public static Shader LoadShader(string shaderFile)
        {
            return AssetDatabase.LoadAssetAtPath<Shader>($"{ShaderDir}/{shaderFile}.shader");
        }

        /// <summary>
        /// Materiał z shadera Assets/Shadery/Shaders/{shaderFile}.shader. Przy ponownym generowaniu
        /// wartości wracają do domyślnych z shadera, potem ustawia je setup.
        /// </summary>
        public static Material ShaderMat(string name, string shaderFile, Action<Material> setup = null)
        {
            var shader = LoadShader(shaderFile);
            if (shader == null)
            {
                Debug.LogError($"[Shadery] Nie znaleziono shadera {ShaderDir}/{shaderFile}.shader");
                shader = Shader.Find("Universal Render Pipeline/Unlit");
            }
            string path = $"{MatDir}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(shader);
                AssetDatabase.CreateAsset(m, path);
            }
            else
            {
                m.shader = shader;
                var fresh = new Material(shader);
                m.CopyPropertiesFromMaterial(fresh);
                UnityEngine.Object.DestroyImmediate(fresh);
            }
            setup?.Invoke(m);
            EditorUtility.SetDirty(m);
            return m;
        }

        /// <summary>[Toggle(SŁOWO)] ustawiany skryptem: wartość właściwości + słowo kluczowe.</summary>
        public static void SetToggle(Material m, string property, string keyword, bool on)
        {
            m.SetFloat(property, on ? 1f : 0f);
            if (on) m.EnableKeyword(keyword);
            else m.DisableKeyword(keyword);
        }

        /// <summary>[KeywordEnum(A, B, C)] ustawiany skryptem: _WŁAŚCIWOŚĆ_NAZWA.</summary>
        public static void SetKeywordEnum(Material m, string property, string[] names, int index)
        {
            m.SetFloat(property, index);
            string prefix = property.ToUpperInvariant() + "_";
            for (int i = 0; i < names.Length; i++)
            {
                string kw = prefix + names[i].ToUpperInvariant();
                if (i == index) m.EnableKeyword(kw);
                else m.DisableKeyword(kw);
            }
        }

        public static Renderer R(GameObject go) => go.GetComponent<Renderer>();

        // =====================================================================
        //  PODPOWIEDZI I TABLICZKI (widoczne bez trybu Play)
        // =====================================================================

        /// <summary>Podpowiedź przy obiekcie: etykieta w oknie Scene + suwaki w Inspektorze komponentu ShaderHint.</summary>
        public static ShaderHint Hint(GameObject go, string title, string hint, params string[] properties)
        {
            var h = go.GetComponent<ShaderHint>();
            if (h == null) h = go.AddComponent<ShaderHint>();
            h.title = title;
            h.hint = hint;
            h.properties = properties;
            var r = go.GetComponent<Renderer>();
            float top = r != null ? r.bounds.max.y - go.transform.position.y : 0.6f;
            h.labelOffset = new Vector3(0f, top + 0.35f, 0f);
            return h;
        }

        /// <summary>
        /// Tabliczka z napisem (TextMesh + ciemne tło) – widoczna w trybie edycji i w grze.
        /// lineHeight – wysokość wiersza w metrach. Tabliczki są obracane w stronę kamery na końcu budowy sceny.
        /// </summary>
        public static GameObject Sign(string text, Vector3 position, float lineHeight = 0.18f, Color? color = null, Transform parent = null)
        {
            var root = new GameObject("Tabliczka_" + Regex.Replace(text.Split('\n')[0], "<[^>]+>", ""));
            if (parent != null) root.transform.SetParent(parent, true);
            root.transform.position = position;

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            const int fontSize = 64;
            float charSize = lineHeight * 10f / fontSize;

            // pomiar szerokości tekstu (bez znaczników rich text)
            string plain = Regex.Replace(text, "<[^>]+>", "");
            string[] lines = plain.Split('\n');
            font.RequestCharactersInTexture(plain, fontSize, FontStyle.Normal);
            font.RequestCharactersInTexture(plain, fontSize, FontStyle.Bold);
            float maxAdvance = 0f;
            foreach (var line in lines)
            {
                float w = 0f;
                foreach (char ch in line)
                    if (font.GetCharacterInfo(ch, out CharacterInfo ci, fontSize, FontStyle.Bold))
                        w += ci.advance;
                maxAdvance = Mathf.Max(maxAdvance, w);
            }
            float width = Mathf.Max(0.3f, maxAdvance * charSize * 0.1f);
            float height = lines.Length * lineHeight * 1.15f;

            var textGo = new GameObject("Tekst");
            textGo.transform.SetParent(root.transform, false);
            textGo.transform.localPosition = new Vector3(0f, 0f, -0.01f);
            var tm = textGo.AddComponent<TextMesh>();
            tm.font = font;
            tm.fontSize = fontSize;
            tm.characterSize = charSize;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.richText = true;
            tm.color = color ?? Color.white;
            tm.text = text;
            var tr = textGo.GetComponent<MeshRenderer>();
            tr.sharedMaterial = font.material;
            tr.shadowCastingMode = ShadowCastingMode.Off;
            tr.receiveShadows = false;

            var plate = GameObject.CreatePrimitive(PrimitiveType.Quad);
            plate.name = "Tlo";
            UnityEngine.Object.DestroyImmediate(plate.GetComponent<Collider>());
            plate.transform.SetParent(root.transform, false);
            plate.transform.localScale = new Vector3(width + lineHeight * 0.9f, height + lineHeight * 0.5f, 1f);
            var pr = plate.GetComponent<MeshRenderer>();
            pr.sharedMaterial = UnlitMat("Tabliczka_tlo", new Color(0.05f, 0.07f, 0.1f));
            pr.shadowCastingMode = ShadowCastingMode.Off;
            pr.receiveShadows = false;

            s_Signs.Add(root.transform);
            return root;
        }

        /// <summary>Tabliczka nad obiektem.</summary>
        public static GameObject SignAbove(GameObject go, string text, float lineHeight = 0.16f, float gap = 0.3f)
        {
            var r = go.GetComponent<Renderer>();
            Vector3 top = r != null ? new Vector3(r.bounds.center.x, r.bounds.max.y, r.bounds.center.z) : go.transform.position;
            int lines = text.Split('\n').Length;
            return Sign(text, top + Vector3.up * (gap + lines * lineHeight * 0.6f), lineHeight);
        }

        /// <summary>Obraca tabliczki w stronę kamery (pionowo) – wołane po zbudowaniu sceny.</summary>
        static void FinishSigns()
        {
            if (s_Camera == null) return;
            Vector3 cam = s_Camera.transform.position;
            foreach (var t in s_Signs)
            {
                if (t == null) continue;
                Vector3 dir = t.position - cam;
                dir.y = 0f;
                if (dir.sqrMagnitude < 1e-4f) dir = Vector3.forward;
                t.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
            }
            s_Signs.Clear();
        }

        // =====================================================================
        //  TRYB PLAY – parametry materiałów
        // =====================================================================

        public static MaterialParamDemo.Param P(string label, string property, float min, float max, float step, string format = "0.00")
            => new MaterialParamDemo.Param { label = label, property = property, min = min, max = max, step = step, format = format };

        public static MaterialParamDemo.Param O(string label, string property, params string[] options)
            => new MaterialParamDemo.Param { label = label, property = property, min = 0, max = options.Length - 1, step = 1, options = options };

        public static MaterialParamDemo PlayParams(Renderer[] targets, string note, params MaterialParamDemo.Param[] parameters)
        {
            var d = Manager<MaterialParamDemo>();
            d.targets = targets;
            d.parameters = parameters;
            d.statusNote = SafeRichText(note);
            return d;
        }

        public static void PlayAnimation(MaterialParamDemo d, string property, float min, float max, float period, bool startOn)
        {
            d.animatedProperty = property;
            d.animMin = min;
            d.animMax = max;
            d.animPeriod = period;
            d.animate = startOn;
        }

        public static Spinner Spin(GameObject go, float degreesPerSecond, Vector3? axis = null)
        {
            var s = go.AddComponent<Spinner>();
            s.degreesPerSecond = degreesPerSecond;
            s.axis = axis ?? Vector3.up;
            return s;
        }

        // =====================================================================
        //  ŚWIATŁA
        // =====================================================================

        public static Light PointLight(string name, Vector3 pos, Color color, float range, float intensity, bool shadows = false)
        {
            var go = new GameObject(name);
            go.transform.position = pos;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.range = range;
            l.intensity = intensity;
            l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            // mała "żarówka" – materiał Unlit, bez cienia
            var bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bulb.name = "Zarowka";
            UnityEngine.Object.DestroyImmediate(bulb.GetComponent<Collider>());
            bulb.transform.SetParent(go.transform, false);
            bulb.transform.localScale = Vector3.one * 0.18f;
            var br = bulb.GetComponent<MeshRenderer>();
            br.sharedMaterial = UnlitMat("Zarowka_" + ColorUtility.ToHtmlStringRGB(color), color);
            br.shadowCastingMode = ShadowCastingMode.Off;
            return l;
        }

        // =====================================================================
        //  TEKSTURY TWORZONE KODEM
        // =====================================================================

        delegate Color PixelFunc(int x, int y, int size);

        static Texture2D MakeTexture(string file, int size, bool srgb, PixelFunc f, TextureImporterType type = TextureImporterType.Default)
        {
            string path = $"{TexDir}/{file}.png";
            if (!File.Exists(path))
            {
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false, !srgb);
                var px = new Color[size * size];
                for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    px[y * size + x] = f(x, y, size);
                tex.SetPixels(px);
                tex.Apply();
                File.WriteAllBytes(path, tex.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(path);
                var imp = (TextureImporter)AssetImporter.GetAtPath(path);
                imp.textureType = type;
                if (type == TextureImporterType.Default)
                    imp.sRGBTexture = srgb;
                imp.wrapMode = TextureWrapMode.Repeat;
                imp.filterMode = FilterMode.Trilinear;
                imp.anisoLevel = 4;
                imp.mipmapEnabled = true;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        /// <summary>Siatka 8 × 8 kolorowych pól – do oglądania współrzędnych UV.</summary>
        public static Texture2D UvGridTexture() => MakeTexture("UV_siatka", 512, true, (x, y, s) =>
        {
            int cell = s / 8;
            int cx = x / cell, cy = y / cell;
            bool border = x % cell < 3 || y % cell < 3;
            if (border) return new Color(0.95f, 0.95f, 0.95f);
            Color c = Color.HSVToRGB(cx / 8f, 0.55f, 0.45f + 0.5f * cy / 7f);
            // znacznik w lewym dolnym rogu każdego pola – widać orientację UV
            if (x % cell < cell / 4 && y % cell < cell / 4) c = Color.Lerp(c, Color.black, 0.6f);
            return c;
        });

        // --- szum kafelkowalny (wartości na siatce z okresem) ---
        static float Hash(int x, int y)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263;
                h = (h ^ (h >> 13)) * 1274126177;
                return ((h ^ (h >> 16)) & 0xffff) / 65535f;
            }
        }

        static float TileNoise(float x, float y, int period)
        {
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            float fx = x - x0, fy = y - y0;
            fx = fx * fx * (3f - 2f * fx);
            fy = fy * fy * (3f - 2f * fy);
            int ax = ((x0 % period) + period) % period, ay = ((y0 % period) + period) % period;
            int bx = (ax + 1) % period, by = (ay + 1) % period;
            float a = Hash(ax, ay), b = Hash(bx, ay), c = Hash(ax, by), d = Hash(bx, by);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
        }

        static float TileFbm(float u, float v, int basePeriod)
        {
            float sum = 0f, amp = 0.5f, norm = 0f;
            int period = basePeriod;
            for (int o = 0; o < 5; o++)
            {
                sum += TileNoise(u * period, v * period, period) * amp;
                norm += amp;
                amp *= 0.5f;
                period *= 2;
            }
            return sum / norm;
        }

        /// <summary>Szum fBm w skali szarości (dane liniowe, sRGB wyłączone) – do rozpuszczania.</summary>
        public static Texture2D NoiseTexture() => MakeTexture("Szum", 256, false, (x, y, s) =>
        {
            float n = TileFbm(x / (float)s, y / (float)s, 6);
            n = Mathf.Clamp01((n - 0.5f) * 1.8f + 0.5f);   // większy kontrast
            return new Color(n, n, n, 1f);
        });

        /// <summary>Gradient pionowy 0 (dół) → 1 (góra) – rozpuszczanie "od dołu".</summary>
        public static Texture2D VerticalGradientTexture() => MakeTexture("Gradient_pionowy", 128, false, (x, y, s) =>
        {
            float v = y / (float)(s - 1);
            return new Color(v, v, v, 1f);
        });

        // --- cegły: wysokość → albedo i mapa normalnych ---
        static float BrickHeight(float u, float v, out int brickId)
        {
            const int rows = 8, cols = 4;
            float fy = v * rows;
            int row = Mathf.FloorToInt(fy);
            float fx = u * cols + (row % 2 == 0 ? 0f : 0.5f);
            int col = Mathf.FloorToInt(fx);
            brickId = row * 31 + ((col % cols) + cols) % cols;
            float lx = fx - col, ly = fy - row;
            const float mortar = 0.06f;
            float ex = Mathf.Min(lx, 1f - lx) / (mortar * 0.5f);
            float ey = Mathf.Min(ly, 1f - ly) / mortar;
            float edge = Mathf.Clamp01(Mathf.Min(ex, ey));
            float bevel = Mathf.SmoothStep(0f, 1f, edge);
            float rough = TileFbm(u, v, 16) * 0.15f;
            return bevel * (0.85f + rough);
        }

        public static Texture2D BrickAlbedo() => MakeTexture("Cegly_albedo", 512, true, (x, y, s) =>
        {
            float u = x / (float)s, v = y / (float)s;
            float h = BrickHeight(u, v, out int id);
            if (h < 0.2f) return new Color(0.62f, 0.6f, 0.56f);          // fuga
            float tint = Hash(id, 7) * 0.25f;
            float n = TileFbm(u, v, 32) * 0.2f;
            return new Color(0.55f + tint + n, 0.25f + tint * 0.5f + n * 0.5f, 0.18f + n * 0.4f);
        });

        static Color HeightToNormal(Func<float, float, float> height, float u, float v, float texel, float strength)
        {
            float hl = height(u - texel, v), hr = height(u + texel, v);
            float hd = height(u, v - texel), hu = height(u, v + texel);
            Vector3 n = new Vector3((hl - hr) * strength, (hd - hu) * strength, 1f).normalized;
            return new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
        }

        public static Texture2D BrickNormal() => MakeTexture("Cegly_normal", 512, false, (x, y, s) =>
            HeightToNormal((u, v) => BrickHeight(Mathf.Repeat(u, 1f), Mathf.Repeat(v, 1f), out _), x / (float)s, y / (float)s, 1f / s, 6f),
            TextureImporterType.NormalMap);

        public static Texture2D WavesNormal() => MakeTexture("Fale_normal", 256, false, (x, y, s) =>
            HeightToNormal((u, v) => TileFbm(Mathf.Repeat(u, 1f), Mathf.Repeat(v, 1f), 4), x / (float)s, y / (float)s, 1f / s, 3f),
            TextureImporterType.NormalMap);

        // =====================================================================
        //  SIATKA – gęsta płaszczyzna dla animacji wierzchołków
        // =====================================================================

        public static Mesh GridMesh(int segments, float size)
        {
            string path = $"{MeshDir}/Siatka_{segments}x{segments}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null) return existing;

            int n = segments + 1;
            var verts = new Vector3[n * n];
            var uvs = new Vector2[n * n];
            var normals = new Vector3[n * n];
            for (int z = 0; z < n; z++)
            for (int x = 0; x < n; x++)
            {
                int i = z * n + x;
                float u = x / (float)segments, v = z / (float)segments;
                verts[i] = new Vector3((u - 0.5f) * size, 0f, (v - 0.5f) * size);
                uvs[i] = new Vector2(u, v);
                normals[i] = Vector3.up;
            }
            var tris = new int[segments * segments * 6];
            int t = 0;
            for (int z = 0; z < segments; z++)
            for (int x = 0; x < segments; x++)
            {
                int i = z * n + x;
                tris[t++] = i; tris[t++] = i + n; tris[t++] = i + 1;
                tris[t++] = i + 1; tris[t++] = i + n; tris[t++] = i + n + 1;
            }
            var mesh = new Mesh { name = $"Siatka_{segments}x{segments}" };
            mesh.vertices = verts;
            mesh.uv = uvs;
            mesh.normals = normals;
            mesh.triangles = tris;
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            // margines w pionie – fala wychodzi poza płaską siatkę (inaczej obiekt mógłby znikać przy krawędzi kadru)
            var b = mesh.bounds;
            b.Expand(new Vector3(0f, 2f, 0f));
            mesh.bounds = b;
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        public static GameObject MeshObject(string name, Mesh mesh, Material mat, Vector3 pos)
        {
            var go = new GameObject(name);
            go.transform.position = pos;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }
    }
}
