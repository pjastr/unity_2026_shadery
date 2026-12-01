using UnityEngine;
using UnityEngine.Rendering;

namespace Shadery.EditorTools
{
    /// <summary>
    /// Definicje 17 scen-lekcji. Każda scena jest gotowa do oglądania w trybie edycji:
    /// materiały z własnych shaderów, tabliczki z opisem, podpowiedzi (ShaderHint) przy obiektach.
    /// W trybie Play dochodzą: sterowanie parametrami (A/D, W/S), animacje (Spacja), ruch (LPM).
    /// </summary>
    public static partial class SceneBuilder
    {
        public static readonly SceneDef[] Scenes =
        {
            new SceneDef("01_Pierwszy_shader_kolor", S01_Kolor),
            new SceneDef("02_Tekstura_i_UV", S02_TeksturaUV),
            new SceneDef("03_Podglad_danych_debug", S03_Debug),
            new SceneDef("04_Lambert_i_Blinn_Phong", S04_Lambert),
            new SceneDef("05_Cienie_i_wiele_swiatel", S05_Oswietlenie),
            new SceneDef("06_Fresnel_poswiata", S06_Fresnel),
            new SceneDef("07_Animacja_wierzcholkow", S07_Fala),
            new SceneDef("08_Przezroczystosc_i_blending", S08_Przezroczystosc),
            new SceneDef("09_Rozpuszczanie_alpha_clip", S09_Rozpuszczanie),
            new SceneDef("10_Toon_i_kontur", S10_Toon),
            new SceneDef("11_Wzory_proceduralne", S11_Wzory),
            new SceneDef("12_Mapa_normalnych", S12_NormalMap),
            new SceneDef("13_Slowa_kluczowe_warianty", S13_Keywords),
            new SceneDef("14_Stencil_portal", S14_Stencil),
            new SceneDef("15_Glebia_i_obraz_sceny", S15_Glebia),
            new SceneDef("16_Skrypt_steruje_shaderem", S16_Skrypt),
            new SceneDef("17_Shader_Graph_cwiczenie", S17_ShaderGraph),
            new SceneDef("18_SG_Tekstura_UV_czas", S18_SG_Tekstura),
            new SceneDef("19_SG_Lit_i_Fresnel", S19_SG_Fresnel),
            new SceneDef("20_SG_Animacja_wierzcholkow", S20_SG_Fala),
            new SceneDef("21_SG_Rozpuszczanie", S21_SG_Rozpuszczanie),
            new SceneDef("22_SG_Przezroczystosc_i_glebia", S22_SG_Pole),
            new SceneDef("23_SG_Custom_Function_i_Keywords", S23_SG_CustomFunction),
            new SceneDef("24_SG_Skrypt_steruje_grafem", S24_SG_Skrypt),
        };

        static void CreateSharedAssets()
        {
            UvGridTexture();
            NoiseTexture();
            VerticalGradientTexture();
            BrickAlbedo();
            BrickNormal();
            WavesNormal();
            GridMesh(100, 8f);
        }

        static readonly string[] BlendNames =
        {
            "Zero", "One", "DstColor", "SrcColor", "OneMinusDstColor", "SrcAlpha",
            "OneMinusSrcColor", "DstAlpha", "OneMinusDstAlpha", "SrcAlphaSaturate", "OneMinusSrcAlpha",
        };

        // =====================================================================
        //  01 – pierwszy shader
        // =====================================================================
        static void S01_Kolor()
        {
            BeginLesson("01_Pierwszy_shader_kolor", "<b>Spacja</b> – animacja jasności (pomarańczowa kula)");
            Cam(new Vector3(0f, 2.6f, -8f), new Vector3(0f, 0.9f, 0f));

            var mOrange = ShaderMat("M01_Pomaranczowy", "01_Kolor", m => { m.SetColor("_BaseColor", new Color(1f, 0.55f, 0.2f)); m.SetFloat("_Intensity", 1f); });
            var mBlue = ShaderMat("M01_Niebieski", "01_Kolor", m => { m.SetColor("_BaseColor", new Color(0.25f, 0.5f, 1f)); m.SetFloat("_Intensity", 1f); });
            var mGreen = ShaderMat("M01_Zielony_jasny", "01_Kolor", m => { m.SetColor("_BaseColor", new Color(0.3f, 0.85f, 0.4f)); m.SetFloat("_Intensity", 1.6f); });

            var ball = Ball("Kolor_pomaranczowy", new Vector3(-3.3f, 0.65f, 0f), 1.3f, mOrange);
            var cube = Box("Kolor_niebieski", new Vector3(-1.1f, 0.6f, 0f), Vector3.one * 1.1f, mBlue, null, Quaternion.Euler(0f, 35f, 0f));
            var caps = Prim(PrimitiveType.Capsule, "Kolor_zielony_jasnosc_1_6", new Vector3(1.1f, 1f, 0f), new Vector3(0.9f, 1f, 0.9f), mGreen);
            var lit = Ball("URP_Lit_porownanie", new Vector3(3.3f, 0.65f, 0f), 1.3f, Mat("Lit_pomaranczowy", new Color(1f, 0.55f, 0.2f), 0.5f));

            Hint(ball, "Shader 01 – Kolor (Unlit)", "Zmień Kolor i Jasność. Brak światła i cienia – każdy piksel ma ten sam kolor.", "_BaseColor", "_Intensity");
            Hint(cube, "Ten sam shader, inny materiał", "Sześcian wygląda płasko: bez oświetlenia nie widać jego ścian.", "_BaseColor", "_Intensity");
            Hint(caps, "Jasność 1.6 (HDR)", "Kolor × Jasność > 1 – wartość HDR (przyda się do efektu Bloom).", "_BaseColor", "_Intensity");
            Hint(lit, "URP Lit (porównanie)", "Shader Lit z URP: oświetlenie PBR, odbiera i rzuca cień.");

            SignAbove(ball, "Shader 01\nkolor");
            SignAbove(cube, "Shader 01\ninny materiał");
            SignAbove(caps, "Shader 01\njasność 1.6");
            SignAbove(lit, "URP Lit\n(dla porównania)");
            Sign("<b>Krok 1</b>: pierwszy shader – kolor bez oświetlenia", new Vector3(0f, 3.1f, 2.5f), 0.26f, ColTitle);

            LessonMaterials(mOrange, mBlue, mGreen);
            var d = PlayParams(new[] { R(ball) }, "Pomarańczowa kula – materiał M01_Pomaranczowy (kopia w trybie Play).",
                P("Jasność (_Intensity)", "_Intensity", 0f, 3f, 0.1f),
                P("Kolor R (_BaseColor.r)", "_BaseColor.r", 0f, 1f, 0.05f),
                P("Kolor G (_BaseColor.g)", "_BaseColor.g", 0f, 1f, 0.05f),
                P("Kolor B (_BaseColor.b)", "_BaseColor.b", 0f, 1f, 0.05f));
            PlayAnimation(d, "_Intensity", 0.2f, 2f, 3f, false);
        }

        // =====================================================================
        //  02 – tekstura i UV
        // =====================================================================
        static void S02_TeksturaUV()
        {
            BeginLesson("02_Tekstura_i_UV", "<b>Spacja</b> – animacja „Pokaż UV”");
            Cam(new Vector3(0f, 3f, -8.5f), new Vector3(0f, 0.8f, 0f));
            var tex = UvGridTexture();

            var mUv = ShaderMat("M02_Pokaz_UV", "02_Tekstura_UV", m => { m.SetTexture("_BaseMap", tex); m.SetFloat("_UVDebug", 1f); });
            var mGrid = ShaderMat("M02_Siatka_UV", "02_Tekstura_UV", m => m.SetTexture("_BaseMap", tex));
            var mTiles = ShaderMat("M02_Kafelki", "02_Tekstura_UV", m => { m.SetTexture("_BaseMap", tex); m.SetTextureScale("_BaseMap", new Vector2(3f, 3f)); });
            var mBelt = ShaderMat("M02_Tasma", "02_Tekstura_UV", m =>
            {
                m.SetTexture("_BaseMap", tex);
                m.SetTextureScale("_BaseMap", new Vector2(5f, 1f));
                m.SetVector("_ScrollSpeed", new Vector4(0.6f, 0f, 0f, 0f));
            });

            var uvBall = Ball("UV_podglad", new Vector3(-4.2f, 0.75f, 0f), 1.5f, mUv);
            var cube = Box("Szescian_UV", new Vector3(-1.6f, 0.7f, 0f), Vector3.one * 1.3f, mGrid, null, Quaternion.Euler(0f, 35f, 0f));
            var ball = Ball("Kula_UV", new Vector3(0.9f, 0.75f, 0f), 1.5f, mGrid);
            var wall = Prim(PrimitiveType.Quad, "Plaszczyzna_kafelki", new Vector3(3.9f, 1.3f, 0.3f), new Vector3(2.4f, 2.4f, 1f), mTiles);
            var belt = Prim(PrimitiveType.Quad, "Tasma_przesuwana", new Vector3(0f, 0.02f, -2.3f), new Vector3(8f, 1.2f, 1f), mBelt, null, Quaternion.Euler(90f, 0f, 0f));

            Hint(uvBall, "Pokaż UV = 1", "Czerwony = U, zielony = V. Na kuli U biegnie dookoła, V od bieguna do bieguna.", "_UVDebug");
            Hint(cube, "Sześcian – UV na każdej ścianie", "Każda ściana ma osobne UV 0…1 (osobne wierzchołki).", "_UVDebug");
            Hint(ball, "Kula – tekstura ściśnięta na biegunach", "Zwiększ „Pokaż UV”, by zobaczyć, gdzie UV się zbiega.", "_UVDebug");
            Hint(wall, "Tiling 3 × 3", "Tiling/Offset z Inspektora = _BaseMap_ST w shaderze.", "_BaseMap", "_UVDebug");
            Hint(belt, "Przesuwanie UV w czasie", "_ScrollSpeed × _Time.y. Ruch bez Play: włącz Always Refresh.", "_ScrollSpeed");

            SignAbove(uvBall, "UV jako kolor");
            SignAbove(cube, "sześcian");
            SignAbove(ball, "kula");
            SignAbove(wall, "Tiling 3 × 3");
            Sign("taśma: przesuwanie UV (_Time)", new Vector3(0f, 0.35f, -3.3f), 0.16f);

            LessonMaterials(mUv, mGrid, mTiles, mBelt);
            var d = PlayParams(new[] { R(cube), R(ball) }, "Sześcian i kula – wspólny materiał M02_Siatka_UV.",
                P("Pokaż UV (_UVDebug)", "_UVDebug", 0f, 1f, 0.05f));
            PlayAnimation(d, "_UVDebug", 0f, 1f, 4f, false);
        }

        // =====================================================================
        //  03 – podgląd danych
        // =====================================================================
        static void S03_Debug()
        {
            BeginLesson("03_Podglad_danych_debug", "<b>LPM</b> – zatrzymaj / wznów obrót sześcianów");
            Cam(new Vector3(0f, 3.8f, -9f), new Vector3(0f, 0.8f, 1f));
            string[] modes = { "UV", "Normal Object Space", "Normal World Space", "Position World Space", "View Direction", "N dot V" };
            string[] files = { "UV", "Normalna_obiekt", "Normalna_swiat", "Pozycja_swiat", "Kierunek_kamery", "N_dot_V" };
            var mats = new Material[modes.Length];
            var cubes = new Renderer[modes.Length];
            for (int i = 0; i < modes.Length; i++)
            {
                int mode = i;
                mats[i] = ShaderMat("M03_" + files[i], "03_Podglad_danych", m => m.SetFloat("_Mode", mode));
                float x = -5.5f + i * 2.2f;
                var ball = Ball(files[i] + "_kula", new Vector3(x, 0.7f, 0f), 1.3f, mats[i]);
                var cube = Box(files[i] + "_szescian", new Vector3(x, 0.75f, 2f), Vector3.one * 1.0f, mats[i], null, Quaternion.Euler(25f, 35f, 10f));
                cubes[i] = R(cube);
                Spin(cube, 30f, new Vector3(0.3f, 1f, 0.2f));
                Hint(ball, modes[i], "Ten sam shader 03 – właściwość „Co pokazać” = " + i + ".", "_Mode");
                Hint(cube, modes[i], "Obróć sześcian (narzędzie Rotate, klawisz E).", "_Mode");
                Sign(modes[i].Replace(" Space", "\nSpace"), new Vector3(x, 2.25f, 2f), 0.15f);
            }
            Sign("<b>Krok 3</b>: dane geometrii pokazane jako kolor", new Vector3(0f, 3.4f, 3.5f), 0.24f, ColTitle);

            LessonMaterials(mats);
            PlayParams(new[] { R(GameObject.Find("Pozycja_swiat_kula")) }, "Sześciany obracają się (LPM): porównaj kolumny Object Space i World Space.",
                P("Skala pozycji (_PositionScale)", "_PositionScale", 0.1f, 4f, 0.1f));
        }

        // =====================================================================
        //  04 – Lambert i Blinn-Phong
        // =====================================================================
        static void S04_Lambert()
        {
            BeginLesson("04_Lambert_i_Blinn_Phong", "<b>LPM</b> – zatrzymaj / wznów obrót słońca   <b>Spacja</b> – animacja połysku n");
            Cam(new Vector3(0f, 3f, -8.5f), new Vector3(0f, 0.8f, 0.6f));
            var red = new Color(0.85f, 0.3f, 0.25f);

            var mLambert = ShaderMat("M04_Lambert", "04_Lambert_BlinnPhong", m => { m.SetColor("_BaseColor", red); m.SetFloat("_SpecStrength", 0f); });
            var m8 = ShaderMat("M04_Polysk_8", "04_Lambert_BlinnPhong", m => { m.SetColor("_BaseColor", red); m.SetFloat("_Shininess", 8f); });
            var m32 = ShaderMat("M04_Polysk_32", "04_Lambert_BlinnPhong", m => { m.SetColor("_BaseColor", red); m.SetFloat("_Shininess", 32f); });
            var m128 = ShaderMat("M04_Polysk_128", "04_Lambert_BlinnPhong", m => { m.SetColor("_BaseColor", red); m.SetFloat("_Shininess", 128f); });
            var mHalf = ShaderMat("M04_Half_Lambert", "04_Lambert_BlinnPhong", m => { m.SetColor("_BaseColor", red); m.SetFloat("_Wrap", 1f); m.SetFloat("_SpecStrength", 0.5f); });

            var names = new[] { "Lambert", "Polysk_n_8", "Polysk_n_32", "Polysk_n_128", "Half_Lambert" };
            var labels = new[] { "Lambert\n(bez odbłysku)", "Blinn-Phong\nn = 8", "Blinn-Phong\nn = 32", "Blinn-Phong\nn = 128", "half-Lambert\n(zawinięcie 1)" };
            var matsArr = new[] { mLambert, m8, m32, m128, mHalf };
            GameObject focus = null;
            for (int i = 0; i < 5; i++)
            {
                var b = Ball(names[i], new Vector3(-4.6f + i * 2.3f, 0.8f, 0f), 1.5f, matsArr[i]);
                Hint(b, labels[i].Replace("\n", " "), "Obróć Directional Light (E) – oświetlenie zmienia się bez trybu Play.", "_SpecStrength", "_Shininess", "_Wrap", "_AmbientStrength");
                SignAbove(b, labels[i]);
                if (i == 2) focus = b;
            }
            var lit = Ball("URP_Lit", new Vector3(0f, 0.8f, 2.6f), 1.5f, Mat("Lit_czerwony_gladki", red, 0.7f));
            Hint(lit, "URP Lit (PBR)", "Model PBR z wykładu 8 – dla porównania z Blinn-Phongiem.");
            SignAbove(lit, "URP Lit (PBR)");
            Sign("<b>Krok 4</b>: własne oświetlenie w shaderze", new Vector3(0f, 3.3f, 4f), 0.26f, ColTitle);

            var sunSpin = Spin(Sun.gameObject, 25f);
            sunSpin.spinning = false;
            LessonMaterials(matsArr);
            var d = PlayParams(new[] { R(focus) }, "Kula „Polysk_n_32” (środkowa).",
                P("Siła odbłysku", "_SpecStrength", 0f, 2f, 0.05f),
                P("Połysk n (_Shininess)", "_Shininess", 1f, 256f, 2f, "0"),
                P("Zawinięcie (_Wrap)", "_Wrap", 0f, 1f, 0.05f),
                P("Ambient (_AmbientStrength)", "_AmbientStrength", 0f, 1f, 0.05f));
            PlayAnimation(d, "_Shininess", 2f, 128f, 6f, false);
        }

        // =====================================================================
        //  05 – cienie, światła dodatkowe, mgła
        // =====================================================================
        static void S05_Oswietlenie()
        {
            BeginLesson("05_Cienie_i_wiele_swiatel", "<b>LPM</b> – zatrzymaj / wznów ruch świateł");
            Cam(new Vector3(0f, 3.4f, -8.5f), new Vector3(0f, 0.8f, 0.3f));

            var mFull = ShaderMat("M05_Pelne_oswietlenie", "05_Oswietlenie_pelne", m => m.SetColor("_BaseColor", new Color(0.85f, 0.85f, 0.85f)));
            var mNoShadow = ShaderMat("M05_Bez_odbierania_cieni", "05_Oswietlenie_pelne", m => { m.SetColor("_BaseColor", new Color(0.85f, 0.85f, 0.85f)); m.SetFloat("_ShadowStrength", 0f); });
            var mBlue = ShaderMat("M05_Niebieski", "05_Oswietlenie_pelne", m => { m.SetColor("_BaseColor", new Color(0.3f, 0.5f, 0.95f)); m.SetFloat("_Shininess", 96f); });
            var mGlow = ShaderMat("M05_Emisja", "05_Oswietlenie_pelne", m => { m.SetColor("_BaseColor", new Color(0.2f, 0.2f, 0.2f)); m.SetColor("_EmissionColor", new Color(1.2f, 0.7f, 0.2f)); });
            var mPost = Mat("Lit_szary_slupek", new Color(0.5f, 0.52f, 0.55f));

            var full = Ball("Pelne_oswietlenie", new Vector3(0.8f, 0.9f, 0f), 1.6f, mFull);
            var noSh = Ball("Bez_odbierania_cieni", new Vector3(-3.2f, 0.9f, 0f), 1.6f, mNoShadow);
            // słupki rzucają cień na kule (słońce świeci od strony +x, −z)
            Box("Slupek_A", new Vector3(0.8f + 0.75f, 1.5f, -1.05f), new Vector3(0.3f, 3f, 0.3f), mPost);
            Box("Slupek_B", new Vector3(-3.2f + 0.75f, 1.5f, -1.05f), new Vector3(0.3f, 3f, 0.3f), mPost);
            var cube = Box("Szescian_niebieski", new Vector3(3.8f, 0.6f, 1f), Vector3.one * 1.2f, mBlue, null, Quaternion.Euler(0f, 30f, 0f));
            var emis = Prim(PrimitiveType.Capsule, "Emisja", new Vector3(-0.9f, 1f, 2.2f), new Vector3(0.8f, 1f, 0.8f), mGlow);

            Hint(full, "Odbiera cień i światła", "Cień słupka A pada na kulę. Przesuń kolorowe światła (W).", "_ShadowStrength", "_AdditionalLightsStrength", "_Shininess");
            Hint(noSh, "Odbieranie cieni = 0", "Ten sam shader – cień słupka B nie pada na kulę.", "_ShadowStrength");
            Hint(cube, "Błyszczący (n = 96)", "Odbłyski od każdego światła Point.", "_Shininess", "_SpecStrength");
            Hint(emis, "Emisja", "Kolor emisji dodawany na końcu – nie oświetla innych obiektów.", "_EmissionColor");
            SignAbove(full, "odbiera cienie");
            SignAbove(noSh, "nie odbiera cieni");
            Sign("<b>Krok 5</b>: cienie + światła Point + mgła", new Vector3(0f, 3.6f, 3.6f), 0.26f, ColTitle);

            var center = new Vector3(0f, 0f, 0.5f);
            var lights = new[]
            {
                PointLight("Swiatlo_czerwone", new Vector3(-1.5f, 1.4f, -1.4f), new Color(1f, 0.25f, 0.2f), 5f, 4f),
                PointLight("Swiatlo_niebieskie", new Vector3(2.5f, 1.3f, 1.8f), new Color(0.25f, 0.45f, 1f), 5f, 4f),
                PointLight("Swiatlo_zielone", new Vector3(-2f, 2f, 2.4f), new Color(0.3f, 1f, 0.35f), 5f, 3f),
            };
            float[] speeds = { 35f, -45f, 25f };
            for (int i = 0; i < lights.Length; i++)
            {
                var o = lights[i].gameObject.AddComponent<Orbiter>();
                o.center = center;
                Vector3 d = lights[i].transform.position - center;
                o.radius = new Vector2(d.x, d.z).magnitude;
                o.degreesPerSecond = speeds[i];
                o.bobAmplitude = 0.3f;
            }

            LessonMaterials(mFull, mNoShadow, mBlue, mGlow);
            PlayParams(new[] { R(full) }, "Kula „Pelne_oswietlenie”.",
                P("Odbieranie cieni", "_ShadowStrength", 0f, 1f, 0.1f),
                P("Światła dodatkowe", "_AdditionalLightsStrength", 0f, 1f, 0.1f),
                P("Siła odbłysku", "_SpecStrength", 0f, 2f, 0.05f),
                P("Połysk n", "_Shininess", 1f, 256f, 2f, "0"));
        }

        // =====================================================================
        //  06 – Fresnel
        // =====================================================================
        static void S06_Fresnel()
        {
            BeginLesson("06_Fresnel_poswiata", "<b>Spacja</b> – pulsowanie poświaty   <b>LPM</b> – obrót słońca");
            Cam(new Vector3(0f, 2.6f, -8.5f), new Vector3(0f, 0.8f, 0.5f));

            float[] powers = { 1f, 3f, 6f };
            var mats = new Material[5];
            var objs = new GameObject[5];
            for (int i = 0; i < 3; i++)
            {
                float p = powers[i];
                mats[i] = ShaderMat("M06_Potega_" + p, "06_Fresnel_Rim", m => m.SetFloat("_RimPower", p));
                objs[i] = Ball("Potega_p_" + p, new Vector3(-4.6f + i * 2.3f, 0.8f, 0f), 1.5f, mats[i]);
                Hint(objs[i], "Fresnel p = " + p, "Większe p = węższa poświata.", "_RimPower", "_RimIntensity", "_RimColor");
                SignAbove(objs[i], "p = " + p);
            }
            mats[3] = ShaderMat("M06_Od_strony_swiatla", "06_Fresnel_Rim", m => { m.SetFloat("_RimLitSideOnly", 1f); m.SetColor("_RimColor", new Color(1.8f, 1.2f, 0.5f)); });
            objs[3] = Ball("Od_strony_swiatla", new Vector3(2.3f, 0.8f, 0f), 1.5f, mats[3]);
            Hint(objs[3], "Poświata od strony światła", "Obróć Directional Light – poświata wędruje.", "_RimLitSideOnly", "_RimPower");
            SignAbove(objs[3], "tylko od\nstrony światła");
            mats[4] = ShaderMat("M06_Sam_Fresnel", "06_Fresnel_Rim", m => m.SetFloat("_ShowFresnel", 1f));
            objs[4] = Ball("Sam_Fresnel", new Vector3(4.6f, 0.8f, 0f), 1.5f, mats[4]);
            Hint(objs[4], "Sam czynnik Fresnela", "(1 − N·V)^p jako kolor: biało na krawędziach.", "_ShowFresnel", "_RimPower");
            SignAbove(objs[4], "sam czynnik\n(1 − N·V)^p");

            var cube = Box("Szescian_Fresnel", new Vector3(-1.2f, 0.65f, 2.4f), Vector3.one * 1.3f, mats[1], null, Quaternion.Euler(0f, 35f, 0f));
            Hint(cube, "Sześcian: płaskie ściany", "N·V stałe na całej ścianie → jednolita poświata.", "_RimPower");
            var caps = Prim(PrimitiveType.Capsule, "Kapsula_Fresnel", new Vector3(1.4f, 1f, 2.4f), new Vector3(0.9f, 1f, 0.9f), mats[1]);
            Hint(caps, "Kapsuła", "Gładka bryła – poświata wzdłuż całej sylwetki.", "_RimPower");
            Sign("<b>Krok 6</b>: Fresnel – poświata krawędzi", new Vector3(0f, 3.1f, 4f), 0.26f, ColTitle);

            Spin(Sun.gameObject, 25f).spinning = false;
            LessonMaterials(mats);
            var d = PlayParams(new[] { R(objs[1]), R(cube), R(caps) }, "Materiał M06_Potega_3 (kula p = 3, sześcian, kapsuła).",
                P("Potęga p", "_RimPower", 0.5f, 10f, 0.25f),
                P("Siła poświaty", "_RimIntensity", 0f, 4f, 0.1f),
                P("Tylko od strony światła", "_RimLitSideOnly", 0f, 1f, 0.1f),
                P("Pokaż sam Fresnel", "_ShowFresnel", 0f, 1f, 0.1f));
            PlayAnimation(d, "_RimIntensity", 0.2f, 3f, 1.5f, false);
        }

        // =====================================================================
        //  07 – animacja wierzchołków
        // =====================================================================
        static void S07_Fala()
        {
            BeginLesson("07_Animacja_wierzcholkow", "<b>Spacja</b> – animacja amplitudy");
            Cam(new Vector3(0.5f, 5.2f, -9.5f), new Vector3(0.5f, 0.4f, 1f));

            var mWater = ShaderMat("M07_Woda", "07_Fala_wierzcholki", m =>
            {
                m.SetFloat("_Mode", 0f);
                m.SetFloat("_Amplitude", 0.3f);
                m.SetFloat("_Frequency", 2f);
                m.SetFloat("_Speed", 2f);
                m.SetVector("_Direction", new Vector4(1f, 0f, 0.4f, 0f));
            });
            var mPulse = ShaderMat("M07_Pulsowanie", "07_Fala_wierzcholki", m =>
            {
                m.SetFloat("_Mode", 1f);
                m.SetFloat("_Amplitude", 0.2f);
                m.SetFloat("_Frequency", 2f);
                m.SetFloat("_Speed", 3f);
                m.SetFloat("_Cull", 2f);
                m.SetColor("_ColorLow", new Color(0.6f, 0.15f, 0.35f));
                m.SetColor("_ColorHigh", new Color(1f, 0.6f, 0.4f));
            });

            var water = MeshObject("Fala_woda", GridMesh(100, 8f), mWater, new Vector3(-1.6f, 0.35f, 1f));
            var pulse = Ball("Pulsowanie", new Vector3(4.6f, 1.1f, 0.2f), 1.4f, mPulse);
            Box("Brzeg", new Vector3(-1.6f, 0.15f, 1f), new Vector3(8.4f, 0.3f, 8.4f), Mat("Lit_piasek", new Color(0.76f, 0.7f, 0.55f)));

            Hint(water, "Fala na siatce 100 × 100", "Amplituda, częstotliwość, prędkość, kierunek. Ruch bez Play: Always Refresh.", "_Amplitude", "_Frequency", "_Speed", "_Direction");
            Hint(pulse, "Pulsowanie wzdłuż normalnej", "Zobacz cień kuli – też pulsuje (ShadowCaster).", "_Amplitude", "_Frequency", "_Speed");
            SignAbove(pulse, "pulsowanie\n(normalna)");
            Sign("<b>Krok 7</b>: vertex shader przesuwa wierzchołki", new Vector3(0f, 3.2f, 5.6f), 0.3f, ColTitle);

            LessonMaterials(mWater, mPulse);
            var d = PlayParams(new[] { water.GetComponent<Renderer>() }, "Płaszczyzna „Fala_woda”.",
                P("Amplituda A", "_Amplitude", 0f, 1f, 0.02f),
                P("Częstotliwość k", "_Frequency", 0f, 10f, 0.1f),
                P("Prędkość", "_Speed", 0f, 10f, 0.1f),
                P("Kierunek x", "_Direction.r", -1f, 1f, 0.05f),
                P("Kierunek z", "_Direction.b", -1f, 1f, 0.05f));
            PlayAnimation(d, "_Amplitude", 0f, 0.6f, 5f, false);
        }

        // =====================================================================
        //  08 – przezroczystość
        // =====================================================================
        static void S08_Przezroczystosc()
        {
            BeginLesson("08_Przezroczystosc_i_blending", "<b>LPM</b> – zatrzymaj / wznów obrót hologramu", Params, 600f);
            Cam(new Vector3(0.3f, 2.3f, -8.8f), new Vector3(0.3f, 1.1f, 0.5f));

            // kolorowe tło – żeby było widać mieszanie
            var pal = Palette;
            for (int i = 0; i < 12; i++)
                Box("Tlo_" + i, new Vector3(-6.05f + i * 1.1f, 1.3f, 2.6f), new Vector3(1.1f, 2.6f, 0.3f), pal[i % pal.Length]);

            var mAlpha = ShaderMat("M08_Alpha_Blend", "08_Przezroczystosc", m => { m.SetColor("_BaseColor", new Color(0.2f, 0.6f, 1f, 0.5f)); m.SetFloat("_SrcBlend", 5); m.SetFloat("_DstBlend", 10); });
            var mAdd = ShaderMat("M08_Additive", "08_Przezroczystosc", m => { m.SetColor("_BaseColor", new Color(1f, 0.5f, 0.2f, 0.8f)); m.SetFloat("_SrcBlend", 5); m.SetFloat("_DstBlend", 1); });
            var mMul = ShaderMat("M08_Multiply", "08_Przezroczystosc", m => { m.SetColor("_BaseColor", new Color(0.55f, 0.85f, 1f, 1f)); m.SetFloat("_SrcBlend", 2); m.SetFloat("_DstBlend", 0); m.SetFloat("_Shading", 0f); });
            var mOpaque = ShaderMat("M08_Bez_mieszania", "08_Przezroczystosc", m => { m.SetColor("_BaseColor", new Color(0.3f, 0.9f, 0.5f, 0.5f)); m.SetFloat("_SrcBlend", 1); m.SetFloat("_DstBlend", 0); m.SetFloat("_ZWrite", 1); });
            var mSphere = ShaderMat("M08_Kula_ZWrite_Cull", "08_Przezroczystosc", m => { m.SetColor("_BaseColor", new Color(1f, 1f, 1f, 0.3f)); m.SetFloat("_SrcBlend", 5); m.SetFloat("_DstBlend", 10); });
            var mHolo = ShaderMat("M08b_Hologram", "08b_Hologram");

            string[] names = { "Alpha_Blend", "Additive", "Multiply", "Bez_mieszania" };
            string[] labels = { "Alpha Blend\nSrcAlpha, OneMinusSrcAlpha", "Additive\nSrcAlpha, One", "Multiply\nDstColor, Zero", "bez mieszania\nOne, Zero" };
            var panesMats = new[] { mAlpha, mAdd, mMul, mOpaque };
            GameObject first = null;
            for (int i = 0; i < 4; i++)
            {
                var pane = Box(names[i], new Vector3(-5.2f + i * 2.2f, 1.15f, 0f), new Vector3(1.7f, 1.7f, 0.05f), panesMats[i]);
                NoCollider(pane);
                Hint(pane, labels[i].Replace("\n", ": "), "Zmień Blend Src / Dst i kanał A koloru.", "_SrcBlend", "_DstBlend", "_ZWrite", "_BaseColor");
                SignAbove(pane, labels[i], 0.14f);
                if (i == 0) first = pane;
            }
            var sphere = Ball("Kula_ZWrite_Cull", new Vector3(3.6f, 1.1f, 0f), 1.6f, mSphere);
            Hint(sphere, "Przezroczysta kula", "Ustaw ZWrite = On albo Cull = Off i obejrzyj z różnych stron.", "_ZWrite", "_Cull", "_BaseColor");
            SignAbove(sphere, "ZWrite / Cull", 0.14f);

            var holo = Group("Hologram");
            holo.position = new Vector3(5.8f, 0f, -0.3f);
            var body = Prim(PrimitiveType.Capsule, "Hologram_cialo", holo.position + new Vector3(0f, 1.05f, 0f), new Vector3(0.75f, 0.85f, 0.75f), mHolo, holo);
            Ball("Hologram_glowa", holo.position + new Vector3(0f, 2.15f, 0f), 0.55f, mHolo, holo);
            Prim(PrimitiveType.Cylinder, "Hologram_podstawa", holo.position + new Vector3(0f, 0.04f, 0f), new Vector3(1.3f, 0.03f, 1.3f), mHolo, holo);
            foreach (var r in holo.GetComponentsInChildren<Renderer>())
                r.shadowCastingMode = ShadowCastingMode.Off;
            Hint(body, "8b Hologram", "Blend SrcAlpha One + Fresnel + linie (pozycja Y) + migotanie (_Time).", "_LineDensity", "_LineSpeed", "_Flicker", "_RimPower");
            Spin(holo.gameObject, 40f);
            Sign("8b: hologram", holo.position + new Vector3(0f, 2.9f, 0f), 0.16f);

            LessonMaterials(mAlpha, mAdd, mMul, mOpaque, mSphere, mHolo);
            PlayParams(new[] { R(first) }, "Płyta „Alpha_Blend”.",
                P("Krycie (_BaseColor.a)", "_BaseColor.a", 0f, 1f, 0.05f),
                O("Blend Src", "_SrcBlend", BlendNames),
                O("Blend Dst", "_DstBlend", BlendNames),
                O("ZWrite", "_ZWrite", "Off", "On"));
        }

        // =====================================================================
        //  09 – rozpuszczanie
        // =====================================================================
        static void S09_Rozpuszczanie()
        {
            BeginLesson("09_Rozpuszczanie_alpha_clip", "<b>Spacja</b> – animacja rozpuszczania (pierwsza kula)");
            Cam(new Vector3(0f, 3.2f, -8f), new Vector3(0f, 0.8f, 0.9f));
            var noise = NoiseTexture();
            float[] progress = { 0f, 0.25f, 0.5f, 0.75f };
            var mats = new Material[4];
            GameObject first = null;
            for (int i = 0; i < 4; i++)
            {
                float p = progress[i];
                mats[i] = ShaderMat("M09_Postep_" + Mathf.RoundToInt(p * 100f).ToString("000"), "09_Rozpuszczanie", m =>
                {
                    m.SetTexture("_NoiseMap", noise);
                    m.SetFloat("_Progress", p);
                });
                float x = -3.45f + i * 2.3f;
                var ball = Ball("Kula_postep_" + p.ToString("0.00"), new Vector3(x, 0.8f, 0f), 1.5f, mats[i]);
                var cube = Box("Szescian_postep_" + p.ToString("0.00"), new Vector3(x, 0.65f, 2.2f), Vector3.one * 1.3f, mats[i], null, Quaternion.Euler(0f, 30f, 0f));
                Hint(ball, "Postęp = " + p.ToString("0.00"), "clip(szum − postęp): piksele z szumem poniżej progu znikają.", "_Progress", "_EdgeWidth", "_EdgeColor", "_NoiseScale");
                Hint(cube, "Postęp = " + p.ToString("0.00"), "Cień ma te same dziury.", "_Progress");
                SignAbove(ball, "postęp " + p.ToString("0.00"));
                if (i == 0) first = ball;
            }
            Sign("<b>Krok 9</b>: clip() – rozpuszczanie", new Vector3(0f, 3.2f, 4f), 0.26f, ColTitle);

            LessonMaterials(mats);
            var d = PlayParams(new[] { R(first) }, "Pierwsza kula (materiał M09_Postep_000).",
                P("Postęp", "_Progress", 0f, 1f, 0.02f),
                P("Szerokość krawędzi", "_EdgeWidth", 0f, 0.2f, 0.01f),
                P("Skala szumu", "_NoiseScale", 0.2f, 5f, 0.1f));
            PlayAnimation(d, "_Progress", 0f, 1f, 5f, true);
        }

        // =====================================================================
        //  10 – toon
        // =====================================================================
        static void S10_Toon()
        {
            BeginLesson("10_Toon_i_kontur", "<b>LPM</b> – zatrzymaj / wznów obrót słońca");
            Cam(new Vector3(0f, 3f, -8.5f), new Vector3(0f, 0.8f, 0.9f));

            var mToon = ShaderMat("M10_Toon_2_progi", "10_Toon");
            var m1 = ShaderMat("M10_Toon_1_prog", "10_Toon", m => { m.SetFloat("_Steps", 1f); m.SetColor("_BaseColor", new Color(0.4f, 0.75f, 1f)); m.SetColor("_ShadowColor", new Color(0.15f, 0.25f, 0.5f)); });
            var m3 = ShaderMat("M10_Toon_3_progi_gruby_kontur", "10_Toon", m => { m.SetFloat("_Steps", 3f); m.SetFloat("_OutlineWidth", 0.06f); m.SetColor("_BaseColor", new Color(0.55f, 0.9f, 0.45f)); m.SetColor("_ShadowColor", new Color(0.15f, 0.35f, 0.25f)); });
            var m5 = ShaderMat("M10_Toon_5_progow_bez_konturu", "10_Toon", m => { m.SetFloat("_Steps", 5f); m.SetFloat("_OutlineWidth", 0f); m.SetColor("_BaseColor", new Color(0.95f, 0.8f, 0.35f)); m.SetColor("_ShadowColor", new Color(0.45f, 0.3f, 0.2f)); });

            var row = new GameObject[4];
            row[0] = Ball("Toon_kula", new Vector3(-3.45f, 0.8f, 0f), 1.5f, mToon);
            row[1] = Prim(PrimitiveType.Capsule, "Toon_kapsula", new Vector3(-1.15f, 1f, 0f), new Vector3(0.9f, 1f, 0.9f), mToon);
            row[2] = Prim(PrimitiveType.Cylinder, "Toon_walec", new Vector3(1.15f, 0.8f, 0f), new Vector3(1.1f, 0.8f, 1.1f), mToon);
            row[3] = Box("Toon_szescian", new Vector3(3.45f, 0.65f, 0f), Vector3.one * 1.3f, mToon, null, Quaternion.Euler(0f, 35f, 0f));
            foreach (var g in row)
                Hint(g, "Toon – 2 progi", "Liczba progów, miękkość, kontur. Sześcian: kontur pęka w narożnikach.", "_Steps", "_StepSoftness", "_OutlineWidth", "_SpecSize", "_RimSize");
            SignAbove(row[3], "kontur pęka\nna krawędziach");

            var b1 = Ball("Toon_1_prog", new Vector3(-2.3f, 0.8f, 2.4f), 1.5f, m1);
            var b3 = Ball("Toon_3_progi", new Vector3(0f, 0.8f, 2.4f), 1.5f, m3);
            var b5 = Ball("Toon_5_progow", new Vector3(2.3f, 0.8f, 2.4f), 1.5f, m5);
            Hint(b1, "1 próg", "Dwa tony: światło / cień.", "_Steps");
            Hint(b3, "3 progi, gruby kontur", "_OutlineWidth = 0.06 m.", "_Steps", "_OutlineWidth");
            Hint(b5, "5 progów, bez konturu", "Coraz bliżej płynnego cieniowania.", "_Steps", "_OutlineWidth");
            SignAbove(b1, "1 próg");
            SignAbove(b3, "3 progi");
            SignAbove(b5, "5 progów");
            Sign("<b>Krok 10</b>: toon + kontur (2 przebiegi)", new Vector3(0f, 3.3f, 4.2f), 0.26f, ColTitle);

            Spin(Sun.gameObject, 25f).spinning = false;
            LessonMaterials(mToon, m1, m3, m5);
            PlayParams(new[] { R(row[0]) }, "Pierwszy rząd – materiał M10_Toon_2_progi.",
                P("Liczba progów", "_Steps", 1f, 5f, 1f, "0"),
                P("Miękkość progu", "_StepSoftness", 0.001f, 0.2f, 0.01f),
                P("Wielkość odbłysku", "_SpecSize", 0f, 0.3f, 0.01f),
                P("Grubość konturu", "_OutlineWidth", 0f, 0.1f, 0.005f, "0.000"));
        }

        // =====================================================================
        //  11 – wzory proceduralne
        // =====================================================================
        static void S11_Wzory()
        {
            BeginLesson("11_Wzory_proceduralne", "wzory animują się same – parametr Prędkość");
            Cam(new Vector3(0f, 1.6f, -9.2f), new Vector3(0f, 1.35f, 0f));
            string[] names = { "Paski", "Szachownica", "Kola", "Spirala", "Szum", "Plazma" };
            string[] labels = { "paski: sin + smoothstep", "szachownica: floor", "koła: frac + length", "spirala: atan2", "szum: hash + fBm", "plazma: suma sinusów" };
            Color[] a = { new Color(0.1f, 0.12f, 0.2f), new Color(0.15f, 0.15f, 0.15f), new Color(0.05f, 0.1f, 0.2f), new Color(0.2f, 0.05f, 0.15f), new Color(0.05f, 0.15f, 0.1f), new Color(0.1f, 0f, 0.25f) };
            Color[] b = { new Color(1f, 0.75f, 0.2f), new Color(0.9f, 0.9f, 0.9f), new Color(0.3f, 0.85f, 1f), new Color(1f, 0.45f, 0.7f), new Color(0.6f, 1f, 0.5f), new Color(1f, 0.55f, 0.2f) };
            float[] scale = { 8f, 8f, 5f, 14f, 6f, 12f };
            var mats = new Material[6];
            var rends = new Renderer[6];
            for (int i = 0; i < 6; i++)
            {
                int idx = i;
                mats[i] = ShaderMat("M11_" + names[i], "11_Wzory_proceduralne", m =>
                {
                    m.SetFloat("_Pattern", idx);
                    m.SetColor("_ColorA", a[idx]);
                    m.SetColor("_ColorB", b[idx]);
                    m.SetFloat("_Scale", scale[idx]);
                });
                var board = Prim(PrimitiveType.Quad, "Tablica_" + names[i], new Vector3(-5.5f + i * 2.2f, 1.35f, 0f), new Vector3(2f, 2f, 1f), mats[i]);
                rends[i] = R(board);
                Hint(board, labels[i], "Wzór, Skala, Prędkość, Miękkość krawędzi – w Inspektorze materiału.", "_Pattern", "_Scale", "_Speed", "_Softness");
                Sign(labels[i], new Vector3(-5.5f + i * 2.2f, 2.65f, 0f), 0.13f);
            }
            Sign("<b>Krok 11</b>: wzory liczone z UV – bez tekstur", new Vector3(0f, 3.25f, 0.5f), 0.24f, ColTitle);

            LessonMaterials(mats);
            PlayParams(rends, "Wszystkie tablice naraz (każda ma swój wzór).",
                P("Skala", "_Scale", 1f, 40f, 0.5f, "0.0"),
                P("Prędkość", "_Speed", 0f, 5f, 0.1f),
                P("Miękkość krawędzi", "_Softness", 0.001f, 0.5f, 0.01f, "0.000"));
        }

        // =====================================================================
        //  12 – mapa normalnych
        // =====================================================================
        static void S12_NormalMap()
        {
            BeginLesson("12_Mapa_normalnych", "<b>LPM</b> – zatrzymaj / wznów obrót słońca");
            Cam(new Vector3(0.6f, 2.2f, -7.5f), new Vector3(0.6f, 1.2f, 0.5f));
            Sun.transform.rotation = Quaternion.Euler(28f, -55f, 0f);     // niskie słońce – wyraźny relief
            var albedo = BrickAlbedo();
            var normal = BrickNormal();
            float[] strength = { 0f, 0.5f, 1f, 2f };
            var mats = new Material[5];
            GameObject focus = null;
            for (int i = 0; i < 4; i++)
            {
                float s = strength[i];
                mats[i] = ShaderMat("M12_Sila_" + s.ToString("0.0").Replace(',', '_').Replace('.', '_'), "12_Mapa_normalnych", m =>
                {
                    m.SetTexture("_BaseMap", albedo);
                    m.SetTexture("_BumpMap", normal);
                    m.SetFloat("_BumpScale", s);
                });
                var wall = Box("Sciana_sila_" + s.ToString("0.0"), new Vector3(-3.6f + i * 2.4f, 1.2f, 0f), new Vector3(2.2f, 2.2f, 0.1f), mats[i]);
                Hint(wall, "Siła mapy normalnych = " + s.ToString("0.0"), "Siła 0 = płaska ściana. Obróć Directional Light.", "_BumpScale", "_ShowNormals", "_Shininess");
                SignAbove(wall, s == 0f ? "siła 0 (płasko)" : "siła " + s.ToString("0.0"));
                if (i == 2) focus = wall;
            }
            mats[4] = ShaderMat("M12_Kula_normalne", "12_Mapa_normalnych", m =>
            {
                m.SetTexture("_BaseMap", albedo);
                m.SetTexture("_BumpMap", normal);
                m.SetFloat("_ShowNormals", 1f);
                m.SetTextureScale("_BaseMap", new Vector2(2f, 1f));
            });
            var ball = Ball("Kula_normalne_jako_kolor", new Vector3(5.8f, 0.9f, 0.3f), 1.6f, mats[4]);
            Hint(ball, "Normalne po mapie jako kolor", "Zmniejsz „Pokaż normalne” do 0 – zwykły wygląd.", "_ShowNormals", "_BumpScale");
            SignAbove(ball, "normalne\njako kolor");
            Sign("<b>Krok 12</b>: mapa normalnych (TBN)", new Vector3(0.6f, 3.4f, 1.5f), 0.26f, ColTitle);

            Spin(Sun.gameObject, 20f);
            LessonMaterials(mats);
            PlayParams(new[] { R(focus) }, "Ściana z siłą 1.0.",
                P("Siła mapy (_BumpScale)", "_BumpScale", 0f, 2f, 0.05f),
                P("Pokaż normalne", "_ShowNormals", 0f, 1f, 0.1f),
                P("Połysk n", "_Shininess", 1f, 256f, 2f, "0"),
                P("Siła odbłysku", "_SpecStrength", 0f, 2f, 0.05f));
        }

        // =====================================================================
        //  13 – słowa kluczowe
        // =====================================================================
        static void S13_Keywords()
        {
            BeginLesson("13_Slowa_kluczowe_warianty", "<b>Spacja</b> – cieniowanie obiektu testowego   <b>PPM</b> – tekstura / poświata", "", 520f);
            Cam(new Vector3(0f, 4.4f, -8.2f), new Vector3(0f, 0.6f, 1.4f));
            var tex = UvGridTexture();
            string[] shading = { "Flat", "Lambert", "Toon" };
            string[] extras = { "bez dodatków", "_USE_TEXTURE", "_USE_RIM", "TEXTURE + RIM" };
            var mats = new Material[12];
            for (int row = 0; row < 3; row++)
            for (int col = 0; col < 4; col++)
            {
                int r = row, c = col;
                var m = ShaderMat($"M13_{shading[row]}_{col}", "13_Slowa_kluczowe", mm =>
                {
                    mm.SetTexture("_BaseMap", tex);
                    SetKeywordEnum(mm, "_Shading", shading, r);
                    SetToggle(mm, "_UseTexture", "_USE_TEXTURE", c == 1 || c == 3);
                    SetToggle(mm, "_UseRim", "_USE_RIM", c == 2 || c == 3);
                });
                mats[row * 4 + col] = m;
                var ball = Ball($"Wariant_{shading[row]}_{col}", new Vector3(-3.3f + col * 2.2f, 0.65f, row * 1.7f), 1.2f, m);
                Hint(ball, $"_SHADING_{shading[row].ToUpperInvariant()} + {extras[col]}", "Przełącz pola w Inspektorze – zmienia się zestaw słów kluczowych (wariant).", "_Shading", "_UseTexture", "_UseRim");
                if (row == 2) Sign(extras[col], new Vector3(-3.3f + col * 2.2f, 1.75f, row * 1.7f + 0.3f), 0.15f);
            }
            for (int row = 0; row < 3; row++)
                Sign("_SHADING_" + shading[row].ToUpperInvariant(), new Vector3(-5.6f, 0.65f, row * 1.7f), 0.15f);

            var test = ShaderMat("M13_Obiekt_testowy", "13_Slowa_kluczowe", mm =>
            {
                mm.SetTexture("_BaseMap", tex);
                SetKeywordEnum(mm, "_Shading", shading, 1);
                SetToggle(mm, "_UseTexture", "_USE_TEXTURE", false);
                SetToggle(mm, "_UseRim", "_USE_RIM", false);
            });
            var testBall = Ball("Obiekt_testowy", new Vector3(0f, 0.75f, -2.4f), 1.3f, test);
            Hint(testBall, "Obiekt testowy", "W trybie Play: Spacja / PPM włączają słowa kluczowe skryptem (EnableKeyword).", "_Shading", "_UseTexture", "_UseRim");
            Sign("<b>Krok 13</b>: 12 wariantów jednego shadera", new Vector3(0f, 2.7f, 4.6f), 0.26f, ColTitle);

            LessonMaterials(mats);
            var kd = Manager<KeywordDemo>();
            kd.target = R(testBall);
        }

        // =====================================================================
        //  14 – stencil
        // =====================================================================
        static void S14_Stencil()
        {
            BeginLesson("14_Stencil_portal", "<b>LPM</b> – zatrzymaj / wznów obrót pudełka");
            Cam(new Vector3(3.6f, 3.3f, -5.8f), new Vector3(0f, 1.1f, 0f));

            var box = Group("Magiczne_pudelko");
            Vector3 c = new Vector3(0f, 1.25f, 0f);
            box.position = c;
            const float size = 2.4f, half = size * 0.5f;

            // rama (krawędzie) i pokrywa
            var frameMat = Mat("Lit_rama", new Color(0.15f, 0.15f, 0.17f), 0.6f);
            for (int i = 0; i < 4; i++)
            {
                float sx = (i & 1) == 0 ? -half : half, sz = (i & 2) == 0 ? -half : half;
                Box("Rama_pion_" + i, c + new Vector3(sx, 0f, sz), new Vector3(0.12f, size + 0.12f, 0.12f), frameMat, box);
                Box("Rama_dol_" + i, c + (i < 2 ? new Vector3(0f, -half, i == 0 ? -half : half) : new Vector3(i == 2 ? -half : half, -half, 0f)),
                    i < 2 ? new Vector3(size, 0.12f, 0.12f) : new Vector3(0.12f, 0.12f, size), frameMat, box);
            }
            Box("Pokrywa", c + new Vector3(0f, half + 0.03f, 0f), new Vector3(size + 0.12f, 0.06f, size + 0.12f), frameMat, box);

            // okna (maski) – Quad patrzy w −Z lokalnie
            var faces = new[]
            {
                new { name = "1", pos = new Vector3(0f, 0f, -half), rot = Quaternion.identity },
                new { name = "2", pos = new Vector3(half, 0f, 0f), rot = Quaternion.Euler(0f, -90f, 0f) },
                new { name = "3", pos = new Vector3(0f, 0f, half), rot = Quaternion.Euler(0f, 180f, 0f) },
                new { name = "4", pos = new Vector3(-half, 0f, 0f), rot = Quaternion.Euler(0f, 90f, 0f) },
            };
            Color[] worldColors = { new Color(1f, 0.55f, 0.2f), new Color(0.3f, 0.55f, 1f), new Color(0.35f, 0.85f, 0.4f), new Color(0.75f, 0.4f, 0.95f) };
            var maskMats = new Material[4];
            Material firstObjMat = null;
            GameObject window1 = null;
            for (int i = 0; i < 4; i++)
            {
                int stencil = i + 1;
                maskMats[i] = ShaderMat("M14a_Okno_" + stencil, "14a_Stencil_maska", m => m.SetFloat("_StencilRef", stencil));
                var window = Prim(PrimitiveType.Quad, "Okno_" + stencil, c + faces[i].pos * 1.002f, new Vector3(size, size, 1f), maskMats[i], box, faces[i].rot);
                NoCollider(window);
                window.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
                Hint(window, "Okno " + stencil + " (maska, Ref " + stencil + ")", "Zmień Stencil Ref – okno pokaże inny świat.", "_StencilRef");
                if (i == 0) window1 = window;

                // świat i: pokój (od środka) + obiekty – Stencil Comp Equal, Ref i
                Color col = worldColors[i];
                var roomMat = ShaderMat("M14b_Pokoj_" + stencil, "14b_Stencil_obiekt", m =>
                {
                    m.SetColor("_BaseColor", Color.Lerp(col, Color.black, 0.55f));
                    m.SetFloat("_StencilRef", stencil);
                    m.SetFloat("_Cull", 1f);    // Front – widać wnętrze sześcianu
                });
                var objMat = ShaderMat("M14b_Obiekty_" + stencil, "14b_Stencil_obiekt", m =>
                {
                    m.SetColor("_BaseColor", col);
                    m.SetFloat("_StencilRef", stencil);
                });
                if (i == 0) firstObjMat = objMat;
                var world = Group("Swiat_" + stencil, box);
                var room = Box("Pokoj_" + stencil, c, Vector3.one * (size - 0.1f), roomMat, world);
                NoCollider(room);
                room.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
                for (int k = 0; k < 5; k++)
                {
                    float a = k * 72f * Mathf.Deg2Rad + i;
                    Vector3 p = c + new Vector3(Mathf.Cos(a) * 0.65f, -0.55f + (k % 3) * 0.45f, Mathf.Sin(a) * 0.65f);
                    GameObject o;
                    switch (i)
                    {
                        case 0: o = Ball("Swiat1_kula_" + k, p, 0.4f + 0.08f * k, objMat, world); break;
                        case 1: o = Prim(PrimitiveType.Cylinder, "Swiat2_walec_" + k, p, new Vector3(0.3f, 0.2f + 0.1f * k, 0.3f), objMat, world); break;
                        case 2: o = Prim(PrimitiveType.Capsule, "Swiat3_kapsula_" + k, p, new Vector3(0.3f, 0.25f, 0.3f), objMat, world); break;
                        default: o = Box("Swiat4_szescian_" + k, p, Vector3.one * (0.3f + 0.05f * k), objMat, world, Quaternion.Euler(k * 20f, k * 35f, 0f)); break;
                    }
                    NoCollider(o);
                    o.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
                    if (k == 0) Hint(o, "Świat " + stencil + " (Ref " + stencil + ", Equal)", "Zmień Stencil Comp na NotEqual.", "_StencilRef", "_StencilComp");
                }
            }

            var outside = Ball("Zwykla_kula_poza_pudelkiem", new Vector3(-3f, 0.6f, -1.2f), 1.2f, Mat("Lit_bialy", new Color(0.9f, 0.9f, 0.9f), 0.5f));
            Hint(outside, "Zwykły obiekt", "Shader URP Lit – nie używa stencila.");
            Sign("<b>Krok 14</b>: stencil – każda ściana to inny świat", new Vector3(0f, 3.4f, 2.5f), 0.24f, ColTitle);

            var spin = Spin(box.gameObject, 20f);
            spin.spinning = true;
            LessonMaterials(maskMats[0], maskMats[1], maskMats[2], maskMats[3], firstObjMat);
            PlayParams(new[] { R(window1) }, "Okno 1 – materiał M14a_Okno_1.",
                P("Stencil Ref okna 1", "_StencilRef", 0f, 4f, 1f, "0"));
        }

        // =====================================================================
        //  15 – głębia i obraz sceny
        // =====================================================================
        static void S15_Glebia()
        {
            BeginLesson("15_Glebia_i_obraz_sceny", "<b>LPM</b> – zatrzymaj / wznów ruch pola siłowego");
            Cam(new Vector3(0.6f, 2.8f, -8.4f), new Vector3(0.6f, 1f, 0.6f));
            var waves = WavesNormal();

            var mField = ShaderMat("M15a_Pole_silowe", "15a_Pole_silowe");
            var mGlass = ShaderMat("M15b_Szklo", "15b_Szklo_znieksztalcenie", m => m.SetTexture("_BumpMap", waves));
            var mHeat = ShaderMat("M15b_Zar", "15b_Szklo_znieksztalcenie", m =>
            {
                m.SetTexture("_BumpMap", waves);
                m.SetColor("_Tint", Color.white);
                m.SetVector("_ScrollSpeed", new Vector4(0f, -0.35f, 0f, 0f));
                m.SetFloat("_Distortion", 0.02f);
                m.SetColor("_RimColor", Color.black);
            });

            // pole siłowe przecina podłogę i sześciany
            var field = Ball("Pole_silowe", new Vector3(-3f, 0.7f, 0.3f), 3f, mField);
            NoCollider(field);
            field.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            Box("Szescian_w_polu_1", new Vector3(-4.1f, 0.5f, 0.8f), Vector3.one, M_Gray, null, Quaternion.Euler(0f, 25f, 0f));
            Box("Szescian_w_polu_2", new Vector3(-2.2f, 0.4f, -0.4f), Vector3.one * 0.8f, M_Teal, null, Quaternion.Euler(0f, 50f, 0f));
            Hint(field, "15a Pole siłowe", "Linia przecięcia z podłogą i sześcianami świeci (_CameraDepthTexture).", "_IntersectWidth", "_RimPower", "_PatternScale");
            SignAbove(field, "15a: głębia sceny\n(przecięcia)", 0.15f, 0.1f);

            // szkło przed kolorowymi obiektami
            var pal = Palette;
            for (int i = 0; i < 6; i++)
                Box("Za_szklem_" + i, new Vector3(0.6f + i * 0.55f, 0.9f + (i % 2) * 0.4f, 1.8f), new Vector3(0.45f, 1.8f + (i % 3) * 0.4f, 0.45f), pal[i]);
            var glass = Box("Szklo", new Vector3(2f, 1.2f, 0f), new Vector3(2.6f, 2.2f, 0.06f), mGlass);
            NoCollider(glass);
            glass.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            Hint(glass, "15b Szkło", "Obraz sceny z przesuniętymi współrzędnymi (_CameraOpaqueTexture).", "_Distortion", "_BumpTiling", "_ScrollSpeed", "_Tint");
            SignAbove(glass, "15b: obraz sceny\n(zniekształcenie)", 0.15f);

            // żar nad "ogniskiem"
            var fire = Box("Ognisko", new Vector3(5.6f, 0.2f, 0.5f), new Vector3(0.9f, 0.4f, 0.9f),
                ShaderMat("M15_Ognisko", "01_Kolor", m => { m.SetColor("_BaseColor", new Color(1f, 0.45f, 0.1f)); m.SetFloat("_Intensity", 2f); }));
            var heat = Prim(PrimitiveType.Quad, "Zar_nad_ogniskiem", new Vector3(5.6f, 1.5f, 0.5f), new Vector3(1.6f, 2.2f, 1f), mHeat);
            NoCollider(heat);
            heat.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            Box("Tlo_za_ogniskiem", new Vector3(5.6f, 1.4f, 1.8f), new Vector3(2.2f, 2.8f, 0.2f), Mat("Lit_cegla", new Color(0.6f, 0.3f, 0.2f)));
            Hint(heat, "15b Żar (falujące powietrze)", "Ten sam shader co szkło: białe zabarwienie, ruch fal w górę.", "_Distortion", "_ScrollSpeed");
            Hint(fire, "Ognisko", "Shader 01 – kolor z jasnością 2.", "_Intensity");
            Sign("żar", new Vector3(5.6f, 2.9f, 0.5f), 0.15f);
            Sign("<b>Krok 15</b>: tekstury kamery – głębia i obraz sceny", new Vector3(0.6f, 3.6f, 3f), 0.24f, ColTitle);

            var bob = field.AddComponent<Orbiter>();
            bob.center = field.transform.position;
            bob.radius = 0f;
            bob.degreesPerSecond = 0f;
            bob.bobAmplitude = 0.6f;
            LessonMaterials(mField, mGlass, mHeat);
            PlayParams(new[] { R(field), R(glass) }, "Pole siłowe i szkło.",
                P("Szerokość przecięcia", "_IntersectWidth", 0.01f, 2f, 0.05f),
                P("Prędkość pasów", "_PatternSpeed", -3f, 3f, 0.1f),
                P("Zniekształcenie szkła", "_Distortion", 0f, 0.15f, 0.005f, "0.000"));
        }

        // =====================================================================
        //  16 – skrypt steruje shaderem
        // =====================================================================
        static void S16_Skrypt()
        {
            BeginLesson("16_Skrypt_steruje_shaderem", "<b>LPM</b> – zatrzymaj / wznów ruch kuli");
            Cam(new Vector3(0f, 5f, -7f), new Vector3(0f, 0.3f, 0.6f));

            var mat = ShaderMat("M16_Slupki", "16_Interakcja_ze_skryptem");
            var root = Group("Slupki");
            var rends = new System.Collections.Generic.List<Renderer>();
            int n = 0;
            for (int z = 0; z < 9; z++)
            for (int x = 0; x < 11; x++)
            {
                var p = new Vector3((x - 5) * 0.65f, 0.6f, (z - 4) * 0.65f + 0.6f);
                var post = Box($"Slupek_{x}_{z}", p, new Vector3(0.22f, 1.2f, 0.22f), mat, root);
                NoCollider(post);
                rends.Add(R(post));
                // co kilka słupków – własny kolor przez MaterialPropertyBlock
                if ((x * 7 + z * 3) % 11 == 0)
                {
                    var pb = post.AddComponent<PropertyBlockColor>();
                    pb.color = Color.HSVToRGB((n++ * 0.13f) % 1f, 0.65f, 0.95f);
                    post.name += "_PropertyBlock";
                    Hint(post, "MaterialPropertyBlock", "Kolor tylko tego słupka – materiał bez zmian.");
                }
            }
            var ball = Ball("Kula_sterujaca", new Vector3(0.65f, 0.45f, 0.3f), 0.6f,
                ShaderMat("M16_Kula", "01_Kolor", m => { m.SetColor("_BaseColor", new Color(1f, 0.8f, 0.25f)); m.SetFloat("_Intensity", 1.5f); }));
            NoCollider(ball);
            var gi = ball.AddComponent<GlobalInteractor>();
            gi.radius = 2f;
            Hint(ball, "Kula sterująca – Shader.SetGlobalVector", "Przesuń kulę (W) – słupki reagują bez trybu Play ([ExecuteAlways]).");
            var o = ball.AddComponent<Orbiter>();
            o.center = new Vector3(0f, 0.45f, 0.6f);
            o.radius = 1.9f;
            o.degreesPerSecond = 45f;

            Sign("<b>Krok 16</b>: skrypt → shader (globalnie i per obiekt)", new Vector3(0f, 2.6f, 4.2f), 0.24f, ColTitle);

            s_Lesson.exerciseSpot = new Vector3(4.5f, 0.6f, -1.5f);
            LessonMaterials(mat);
            PlayParams(rends.ToArray(), "Wszystkie słupki – materiał M16_Slupki.",
                P("Siła odgięcia", "_BendStrength", 0f, 2f, 0.05f));
        }

        // =====================================================================
        //  17–24 – Shader Graph krok po kroku
        //  W każdej scenie: obiekt "Twoj_graf_tutaj" (tu trafia graf ucznia – Przewodnik › Przypisz)
        //  i obiekt-wzór z tym samym efektem napisanym w HLSL.
        // =====================================================================

        const string GraphHint = "<b>Przewodnik</b> (menu Shadery): 1. Utwórz graf  2. Otwórz  3. Przypisz  4. Sprawdź";

        static ShaderLesson BeginGraphLesson(string scene, Vector3 placeholderSpot)
        {
            var l = BeginLesson(scene, GraphHint);
            l.exerciseSpot = placeholderSpot + new Vector3(0f, 0f, -2f);
            return l;
        }

        static GameObject GraphPlaceholder(PrimitiveType type, Vector3 pos, Vector3 scale, Quaternion? rot = null, string signText = "Twój graf\n(Shader Graph)")
        {
            var go = Prim(type, "Twoj_graf_tutaj", pos, scale, Mat("Lit_szary_twoj_graf", new Color(0.7f, 0.7f, 0.72f), 0.3f), null, rot);
            Hint(go, "Tu przypisz swój graf", "Przewodnik › „3. Przypisz graf do obiektu” (albo przeciągnij materiał grafu na ten obiekt).");
            if (signText != null) SignAbove(go, signText);
            return go;
        }

        static void GraphTitle(string text, Vector3 pos)
        {
            Sign(text, pos, 0.26f, ColTitle);
        }

        static void S17_ShaderGraph()
        {
            BeginGraphLesson("17_Shader_Graph_cwiczenie", new Vector3(-1.7f, 0.8f, 0f));
            Cam(new Vector3(0f, 2.4f, -6.5f), new Vector3(0f, 0.9f, 0f));
            var mine = GraphPlaceholder(PrimitiveType.Sphere, new Vector3(-1.7f, 0.8f, 0f), Vector3.one * 1.5f);
            var mRef = ShaderMat("M17_Wzor_kolor", "01_Kolor", m => { m.SetColor("_BaseColor", new Color(1f, 0.55f, 0.2f)); m.SetFloat("_Intensity", 1.2f); });
            var reference = Ball("Wzor_HLSL_kolor", new Vector3(1.7f, 0.8f, 0f), 1.5f, mRef);
            Hint(reference, "Wzór: shader 01 (HLSL)", "Ten sam efekt w kodzie: _BaseColor × _Intensity.", "_BaseColor", "_Intensity");
            SignAbove(reference, "wzór: krok 1\n(kod HLSL)");
            GraphTitle("<b>Krok 17</b>: Shader Graph – pierwszy graf", new Vector3(0f, 3f, 2f));

            LessonMaterials(mRef);
            var d = PlayParams(new[] { R(mine), R(reference) }, "Twój graf: _Jasnosc; wzór HLSL: _Intensity.",
                P("Twój graf: Jasnosc", "_Jasnosc", 0f, 3f, 0.1f),
                P("Wzór: Intensity", "_Intensity", 0f, 3f, 0.1f));
            PlayAnimation(d, "_Jasnosc", 0.2f, 2f, 3f, false);
        }

        static void S18_SG_Tekstura()
        {
            BeginGraphLesson("18_SG_Tekstura_UV_czas", new Vector3(0f, 0.6f, -1.4f));
            Cam(new Vector3(0f, 3.2f, -6.5f), new Vector3(0f, 0f, 0f));
            var tex = UvGridTexture();
            var mine = GraphPlaceholder(PrimitiveType.Quad, new Vector3(0f, 0.02f, -1.4f), new Vector3(8f, 1.4f, 1f), Quaternion.Euler(90f, 0f, 0f), null);
            Sign("Twój graf – taśma (Shader Graph)", new Vector3(0f, 0.45f, -2.4f), 0.16f);
            var mRef = ShaderMat("M18_Wzor_tasma", "02_Tekstura_UV", m =>
            {
                m.SetTexture("_BaseMap", tex);
                m.SetTextureScale("_BaseMap", new Vector2(3f, 1f));
                m.SetVector("_ScrollSpeed", new Vector4(0.5f, 0f, 0f, 0f));
            });
            var reference = Prim(PrimitiveType.Quad, "Wzor_HLSL_tasma", new Vector3(0f, 0.02f, 0.6f), new Vector3(8f, 1.4f, 1f), mRef, null, Quaternion.Euler(90f, 0f, 0f));
            Hint(reference, "Wzór: shader 02 (HLSL)", "TRANSFORM_TEX + _ScrollSpeed × _Time.y.", "_ScrollSpeed", "_BaseMap");
            Sign("wzór: krok 2 (kod HLSL)", new Vector3(0f, 0.45f, 1.6f), 0.16f);
            GraphTitle("<b>Krok 18</b>: tekstura, UV i czas w grafie", new Vector3(0f, 2.2f, 3f));

            LessonMaterials(mRef);
            PlayParams(new[] { R(mine), R(reference) }, "Twój graf: _Predkosc (Vector2) – zmieniaj w Inspektorze materiału.",
                P("Twój graf: Predkosc x", "_Predkosc.r", -2f, 2f, 0.1f),
                P("Wzór: ScrollSpeed x", "_ScrollSpeed.r", -2f, 2f, 0.1f));
        }

        static void S19_SG_Fresnel()
        {
            BeginGraphLesson("19_SG_Lit_i_Fresnel", new Vector3(-1.7f, 0.8f, 0f));
            Cam(new Vector3(0f, 2.4f, -6.5f), new Vector3(0f, 0.9f, 0f));
            var mine = GraphPlaceholder(PrimitiveType.Sphere, new Vector3(-1.7f, 0.8f, 0f), Vector3.one * 1.5f);
            var mRef = ShaderMat("M19_Wzor_fresnel", "06_Fresnel_Rim", m => m.SetFloat("_RimPower", 3f));
            var reference = Ball("Wzor_HLSL_fresnel", new Vector3(1.7f, 0.8f, 0f), 1.5f, mRef);
            Hint(reference, "Wzór: shader 06 (HLSL)", "Fresnel + własne oświetlenie Blinn-Phong.", "_RimPower", "_RimColor");
            SignAbove(reference, "wzór: krok 6\n(kod HLSL)");
            GraphTitle("<b>Krok 19</b>: Lit Shader Graph + Fresnel", new Vector3(0f, 3f, 2f));

            Spin(Sun.gameObject, 25f).spinning = false;
            LessonMaterials(mRef);
            PlayParams(new[] { R(mine), R(reference) }, "LPM – obrót słońca.",
                P("Twój graf: Moc", "_Moc", 0.5f, 8f, 0.25f),
                P("Wzór: RimPower", "_RimPower", 0.5f, 8f, 0.25f));
        }

        static void S20_SG_Fala()
        {
            BeginGraphLesson("20_SG_Animacja_wierzcholkow", new Vector3(-1.7f, 0.9f, 0f));
            Cam(new Vector3(0f, 2.6f, -6.5f), new Vector3(0f, 0.9f, 0f));
            var mine = GraphPlaceholder(PrimitiveType.Sphere, new Vector3(-1.7f, 0.9f, 0f), Vector3.one * 1.4f);
            var mRef = ShaderMat("M20_Wzor_pulsowanie", "07_Fala_wierzcholki", m =>
            {
                m.SetFloat("_Mode", 1f);
                m.SetFloat("_Amplitude", 0.15f);
                m.SetFloat("_Frequency", 2f);
                m.SetFloat("_Speed", 3f);
                m.SetFloat("_Cull", 2f);
            });
            var reference = Ball("Wzor_HLSL_pulsowanie", new Vector3(1.7f, 0.9f, 0f), 1.4f, mRef);
            Hint(reference, "Wzór: shader 07 (HLSL)", "ShaderyVertexOffset – też w ShadowCaster.", "_Amplitude", "_Frequency", "_Speed");
            SignAbove(reference, "wzór: krok 7\n(kod HLSL)");
            GraphTitle("<b>Krok 20</b>: Vertex › Position w grafie", new Vector3(0f, 3.1f, 2f));

            LessonMaterials(mRef);
            var d = PlayParams(new[] { R(mine), R(reference) }, "Twój graf: _Amplituda; wzór: _Amplitude.",
                P("Twój graf: Amplituda", "_Amplituda", 0f, 0.5f, 0.02f),
                P("Wzór: Amplitude", "_Amplitude", 0f, 0.5f, 0.02f));
            PlayAnimation(d, "_Amplituda", 0f, 0.3f, 4f, false);
        }

        static void S21_SG_Rozpuszczanie()
        {
            BeginGraphLesson("21_SG_Rozpuszczanie", new Vector3(-1.7f, 0.8f, 0f));
            Cam(new Vector3(0f, 2.4f, -6.5f), new Vector3(0f, 0.9f, 0f));
            var noise = NoiseTexture();
            var mine = GraphPlaceholder(PrimitiveType.Sphere, new Vector3(-1.7f, 0.8f, 0f), Vector3.one * 1.5f);
            var mRef = ShaderMat("M21_Wzor_rozpuszczanie", "09_Rozpuszczanie", m => { m.SetTexture("_NoiseMap", noise); m.SetFloat("_Progress", 0.4f); });
            var reference = Ball("Wzor_HLSL_rozpuszczanie", new Vector3(1.7f, 0.8f, 0f), 1.5f, mRef);
            Hint(reference, "Wzór: shader 09 (HLSL)", "clip(szum − postęp) + świecąca krawędź.", "_Progress", "_EdgeWidth");
            SignAbove(reference, "wzór: krok 9\n(kod HLSL)");
            GraphTitle("<b>Krok 21</b>: Alpha Clipping w grafie", new Vector3(0f, 3f, 2f));

            LessonMaterials(mRef);
            var d = PlayParams(new[] { R(mine), R(reference) }, "Spacja – animacja postępu (Twój graf).",
                P("Twój graf: Postep", "_Postep", 0f, 1f, 0.02f),
                P("Wzór: Progress", "_Progress", 0f, 1f, 0.02f));
            PlayAnimation(d, "_Postep", 0f, 1f, 5f, true);
        }

        static void S22_SG_Pole()
        {
            BeginGraphLesson("22_SG_Przezroczystosc_i_glebia", new Vector3(-2.2f, 0.6f, 0f));
            Cam(new Vector3(0f, 3f, -7.5f), new Vector3(0f, 0.6f, 0f));
            var mine = GraphPlaceholder(PrimitiveType.Sphere, new Vector3(-2.2f, 0.6f, 0f), Vector3.one * 2.6f, null, null);
            mine.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            NoCollider(mine);
            Sign("Twój graf – pole siłowe", new Vector3(-2.2f, 2.4f, 0f), 0.16f);
            Box("Szescian_w_polu_A", new Vector3(-3f, 0.45f, 0.3f), Vector3.one * 0.9f, M_Teal, null, Quaternion.Euler(0f, 30f, 0f));

            var mRef = ShaderMat("M22_Wzor_pole", "15a_Pole_silowe");
            var reference = Ball("Wzor_HLSL_pole", new Vector3(2.2f, 0.6f, 0f), 2.6f, mRef);
            reference.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            NoCollider(reference);
            Box("Szescian_w_polu_B", new Vector3(1.4f, 0.45f, 0.3f), Vector3.one * 0.9f, M_Teal, null, Quaternion.Euler(0f, 30f, 0f));
            Hint(reference, "Wzór: shader 15a (HLSL)", "_CameraDepthTexture: SampleSceneDepth + LinearEyeDepth.", "_IntersectWidth");
            Sign("wzór: krok 15a (kod HLSL)", new Vector3(2.2f, 2.4f, 0f), 0.16f);
            GraphTitle("<b>Krok 22</b>: przezroczystość + Scene Depth", new Vector3(0f, 3.2f, 2.5f));

            LessonMaterials(mRef);
            PlayParams(new[] { R(mine), R(reference) }, "Przesuń kule w oknie Scene, by przecinały podłogę i sześciany.",
                P("Twój graf: Szerokosc", "_Szerokosc", 0.01f, 2f, 0.05f),
                P("Wzór: IntersectWidth", "_IntersectWidth", 0.01f, 2f, 0.05f));
        }

        static void S23_SG_CustomFunction()
        {
            BeginGraphLesson("23_SG_Custom_Function_i_Keywords", new Vector3(-1.6f, 1.3f, 0f));
            Cam(new Vector3(0f, 1.6f, -6.5f), new Vector3(0f, 1.3f, 0f));
            var mine = GraphPlaceholder(PrimitiveType.Quad, new Vector3(-1.6f, 1.3f, 0f), new Vector3(2.4f, 2.4f, 1f));
            var mRef = ShaderMat("M23_Wzor_szum", "11_Wzory_proceduralne", m =>
            {
                m.SetFloat("_Pattern", 4f);
                m.SetFloat("_Scale", 6f);
                m.SetColor("_ColorA", new Color(0.05f, 0.15f, 0.1f));
                m.SetColor("_ColorB", new Color(0.6f, 1f, 0.5f));
            });
            var reference = Prim(PrimitiveType.Quad, "Wzor_HLSL_szum", new Vector3(1.6f, 1.3f, 0f), new Vector3(2.4f, 2.4f, 1f), mRef);
            Hint(reference, "Wzór: shader 11 (HLSL)", "ShaderyFbm – ta sama funkcja jest w pliku dla Custom Function.", "_Scale", "_Speed");
            SignAbove(reference, "wzór: krok 11\n(kod HLSL)");
            GraphTitle("<b>Krok 23</b>: Custom Function, Keyword, Sub Graph", new Vector3(0f, 3.3f, 1f));

            LessonMaterials(mRef);
            PlayParams(new[] { R(mine), R(reference) }, "Twój graf: _Skala.",
                P("Twój graf: Skala", "_Skala", 1f, 20f, 0.5f, "0.0"),
                P("Wzór: Scale", "_Scale", 1f, 20f, 0.5f, "0.0"));
        }

        static void S24_SG_Skrypt()
        {
            BeginGraphLesson("24_SG_Skrypt_steruje_grafem", new Vector3(0f, 0.1f, 0.5f));
            Cam(new Vector3(0f, 4.6f, -6.5f), new Vector3(0f, 0.2f, 0.6f));
            var mine = GraphPlaceholder(PrimitiveType.Cube, new Vector3(0f, 0.1f, 0.6f), new Vector3(6f, 0.2f, 5f), null, null);
            Sign("Twój graf – platforma", new Vector3(0f, 0.6f, -2.3f), 0.16f);
            var driver = mine.AddComponent<GraphPropertyDriver>();
            driver.reference = "_Jasnosc";
            driver.value = 1.5f;

            var ball = Ball("Kula_sterujaca", new Vector3(0.8f, 0.6f, 0.4f), 0.6f,
                ShaderMat("M24_Kula", "01_Kolor", m => { m.SetColor("_BaseColor", new Color(1f, 0.8f, 0.25f)); m.SetFloat("_Intensity", 1.5f); }));
            NoCollider(ball);
            ball.AddComponent<GlobalInteractor>().radius = 1.8f;
            Hint(ball, "Kula sterująca – Shader.SetGlobalVector", "Przesuń kulę (W) – graf z właściwością globalną reaguje bez trybu Play.");
            var o = ball.AddComponent<Orbiter>();
            o.center = new Vector3(0f, 0.6f, 0.6f);
            o.radius = 1.6f;
            o.degreesPerSecond = 45f;
            GraphTitle("<b>Krok 24</b>: skrypt steruje grafem", new Vector3(0f, 2.6f, 3.6f));
        }
    }
}
