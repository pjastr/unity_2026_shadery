namespace Shadery
{
    /// <summary>Jeden krok kursu: scena, shadery, instrukcja krok po kroku, podpowiedzi i ćwiczenie.</summary>
    public class Lesson
    {
        public string scene;      // nazwa pliku sceny (bez .unity)
        public string title;
        public string summary;    // krótki opis (panel opisu w grze, panel w oknie Scene)
        public string[] shaders;  // pliki w Assets/Shadery/Shaders (bez rozszerzenia)
        public string code;       // najważniejsze linie kodu
        public string[] steps;    // co zrobić w edytorze – krok po kroku
        public string[] hints;    // podpowiedzi odsłaniane po kolei
        public string exercise;   // zadanie do samodzielnego wykonania
    }

    /// <summary>
    /// Treść kursu – jedno źródło dla panelu opisu (HUD), panelu w oknie Scene
    /// i okna Shadery > Przewodnik krok po kroku.
    /// </summary>
    public static class Lessons
    {
        public static Lesson Find(string sceneName)
        {
            foreach (var l in All)
                if (l.scene == sceneName)
                    return l;
            return null;
        }

        public static int IndexOf(string sceneName)
        {
            for (int i = 0; i < All.Length; i++)
                if (All[i].scene == sceneName)
                    return i;
            return -1;
        }

        public static readonly Lesson[] All =
        {
            // ------------------------------------------------------------------ 1
            new Lesson
            {
                scene = "01_Pierwszy_shader_kolor",
                title = "Krok 1 – pierwszy shader: kolor (Unlit)",
                summary =
                    "Najprostszy shader URP: każdy piksel obiektu ma ten sam kolor.\n" +
                    "• <b>Properties</b> – parametry widoczne w Inspektorze materiału,\n" +
                    "• <b>Tags</b> – shader dla URP (RenderPipeline = UniversalPipeline),\n" +
                    "• <b>vertex shader</b> – pozycja wierzchołka: TransformObjectToHClip,\n" +
                    "• <b>fragment shader</b> – kolor piksela: return _BaseColor,\n" +
                    "• <b>CBUFFER UnityPerMaterial</b> – zgodność z SRP Batcherem.\n" +
                    "Materiał = shader + konkretne wartości właściwości.\n" +
                    "Brak oświetlenia i cienia – obiekt wygląda płasko (porównaj z URP Lit).",
                shaders = new[] { "01_Kolor" },
                code =
                    "Properties { _BaseColor (\"Kolor\", Color) = (1, 0.55, 0.2, 1) }\n" +
                    "Tags { \"RenderPipeline\" = \"UniversalPipeline\" \"RenderType\" = \"Opaque\" }\n" +
                    "CBUFFER_START(UnityPerMaterial)  half4 _BaseColor;  CBUFFER_END\n\n" +
                    "Varyings vert (Attributes input) {\n" +
                    "    output.positionCS = TransformObjectToHClip(input.positionOS.xyz); }\n" +
                    "half4 frag (Varyings input) : SV_Target { return _BaseColor; }",
                steps = new[]
                {
                    "Kliknij „Otwórz shader” i znajdź w pliku bloki: Properties, SubShader (Tags), Pass, HLSLPROGRAM … ENDHLSL.",
                    "Zaznacz kulę „Kolor_pomaranczowy”. W Inspektorze, w sekcji materiału, zmień Kolor i Jasność – zmiana jest widoczna od razu, bez trybu Play.",
                    "Zauważ: trzy obiekty mają ten sam shader, ale różne materiały (Materials/M01_*). Zmiana materiału zmienia wszystkie obiekty, które go używają.",
                    "Kliknij „Kopia do ćwiczeń” – powstanie Twój shader w Assets/Shadery/Moje i materiał przypisany do obiektu „Twoj_obiekt”.",
                    "W kopii zmień funkcję frag, np. return half4(1, 0, 0, 1); i zapisz plik (Ctrl+S). Unity skompiluje shader i odświeży widok.",
                    "Celowo zrób błąd (usuń średnik) i zapisz – obiekt zrobi się różowy, a błąd z numerem linii pojawi się w Console i w Inspektorze shadera.",
                },
                hints = new[]
                {
                    "Różowy (magenta) obiekt = błąd kompilacji shadera albo shader niezgodny z URP. Zaznacz plik .shader – lista błędów jest w Inspektorze.",
                    "Nazwy w CBUFFER muszą być identyczne jak w Properties (wielkość liter ma znaczenie).",
                    "Kolory w shaderze to liczby 0…1, nie 0…255. Wartości > 1 mają sens w HDR (np. dla efektu Bloom).",
                    "Brak cienia to nie błąd: shader nie ma przebiegu ShadowCaster – dodaje go krok 4.",
                },
                exercise = "Dodaj właściwość _Pulse (Range 0–5) i spraw, by jasność pulsowała: _Intensity * (0.75 + 0.25 * sin(_Time.y * _Pulse)).",
            },

            // ------------------------------------------------------------------ 2
            new Lesson
            {
                scene = "02_Tekstura_i_UV",
                title = "Krok 2 – tekstura i współrzędne UV",
                summary =
                    "Tekstura nakładana według współrzędnych UV zapisanych w wierzchołkach.\n" +
                    "• <b>TEXTURE2D / SAMPLER</b> – deklaracja, <b>SAMPLE_TEXTURE2D</b> – odczyt koloru,\n" +
                    "• Tiling i Offset z Inspektora → wektor <b>_BaseMap_ST</b>, makro TRANSFORM_TEX,\n" +
                    "• <b>_Time.y</b> – czas w sekundach; przesuwanie UV = animowana tekstura,\n" +
                    "• suwak „Pokaż UV” zamienia teksturę na kolor: U = czerwony, V = zielony.\n" +
                    "Porównaj UV kuli, sześcianu i płaszczyzny.",
                shaders = new[] { "02_Tekstura_UV" },
                code =
                    "TEXTURE2D(_BaseMap);  SAMPLER(sampler_BaseMap);\n" +
                    "CBUFFER_START(UnityPerMaterial)  float4 _BaseMap_ST; …  CBUFFER_END\n\n" +
                    "output.uv = TRANSFORM_TEX(input.uv, _BaseMap) + _ScrollSpeed.xy * _Time.y;\n" +
                    "half4 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv) * _BaseColor;\n" +
                    "return lerp(c, half4(frac(input.uv), 0, 1), _UVDebug);",
                steps = new[]
                {
                    "Zaznacz obiekt „UV_podglad” i przesuń suwak „Pokaż UV jako kolor” – czerwony rośnie wzdłuż U, zielony wzdłuż V.",
                    "Na materiale „M02_Kafelki” zmień Tiling (np. 3, 3) i Offset – w shaderze to wektor _BaseMap_ST.",
                    "Obiekt „Tasma_przesuwana” ma ustawione Przesuwanie UV. Włącz „Always Refresh” (przycisk w panelu) – tekstura przesuwa się bez trybu Play.",
                    "Porównaj kulę i sześcian: na kuli UV zbiega się na biegunach (ściśnięta tekstura), sześcian ma osobne UV na każdej ścianie.",
                    "W swojej kopii shadera pomnóż UV: SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv * 2) – co się stanie?",
                },
                hints = new[]
                {
                    "Tekstury i samplery deklaruje się poza CBUFFER; w CBUFFER jest tylko _BaseMap_ST.",
                    "Import Settings tekstury: Wrap Mode = Repeat pozwala kafelkować, Clamp rozciąga brzegowy piksel.",
                    "[MainTexture] i [MainColor] mówią Unity, która właściwość to material.mainTexture i material.color.",
                },
                exercise = "Dodaj drugą teksturę _DetailMap z własnym Tiling (_DetailMap_ST) i pomnóż obie tekstury.",
            },

            // ------------------------------------------------------------------ 3
            new Lesson
            {
                scene = "03_Podglad_danych_debug",
                title = "Krok 3 – podgląd danych: normalne, pozycje, kierunki",
                summary =
                    "Shader nie ma debuggera – wartości pokazuje się jako kolor piksela.\n" +
                    "Wektor −1…1 przeskalowany do 0…1: kolor = v · 0.5 + 0.5.\n" +
                    "• normalna w przestrzeni <b>obiektu</b> – kolor obraca się razem z obiektem,\n" +
                    "• normalna w przestrzeni <b>świata</b> – kolor zależy od kierunku (góra = zielony),\n" +
                    "• pozycja w świecie (frac – siatka 1 m), kierunek do kamery,\n" +
                    "• <b>N·V</b> – biało na środku, czarno na krawędziach (podstawa Fresnela).\n" +
                    "Kolumny: ten sam shader, inne ustawienie „Co pokazać”.",
                shaders = new[] { "03_Podglad_danych" },
                code =
                    "output.positionWS = TransformObjectToWorld(input.positionOS.xyz);\n" +
                    "output.positionCS = TransformWorldToHClip(output.positionWS);\n" +
                    "output.normalWS   = TransformObjectToWorldNormal(input.normalOS);\n\n" +
                    "float3 n = normalize(input.normalWS);\n" +
                    "float3 v = GetWorldSpaceNormalizeViewDir(input.positionWS);\n" +
                    "return half4(n * 0.5 + 0.5, 1);",
                steps = new[]
                {
                    "Zaznacz sześcian w kolumnie „Normal Object Space” i obracaj go narzędziem Rotate (E) – kolory obracają się razem z nim.",
                    "To samo w kolumnie „Normal World Space” – kolory zostają przypięte do kierunków świata (ściana skierowana w górę zawsze zielona).",
                    "Przesuń obiekt w kolumnie „Position World Space” (W) – wzór przesuwa się po obiekcie.",
                    "Obejrzyj kulę „N dot V” z różnych stron w oknie Scene – jasna plama jest zawsze od strony kamery.",
                    "Zmień „Co pokazać” na dowolnym obiekcie w Inspektorze – to jeden materiał z listą [Enum].",
                },
                hints = new[]
                {
                    "Po interpolacji między wierzchołkami normalna jest krótsza niż 1 – w fragment shaderze zawsze normalize.",
                    "Normalne przelicza się inną macierzą niż pozycje (odwrotna transponowana) – stąd osobna funkcja TransformObjectToWorldNormal.",
                    "Sześcian ma 24 wierzchołki (po 4 na ścianę) – osobne normalne dają ostre krawędzie.",
                },
                exercise = "Dodaj tryb 6: wysokość w świecie jako gradient – saturate(positionWS.y / 2).",
            },

            // ------------------------------------------------------------------ 4
            new Lesson
            {
                scene = "04_Lambert_i_Blinn_Phong",
                title = "Krok 4 – własne oświetlenie: Lambert i Blinn-Phong",
                summary =
                    "Model oświetlenia z wykładu 8 zapisany w shaderze:\n" +
                    "• rozproszenie (Lambert): albedo · max(0, <b>N·L</b>),\n" +
                    "• odbłysk (Blinn-Phong): max(0, <b>N·H</b>)^n, H = normalize(L + V),\n" +
                    "• otoczenie: <b>SampleSH(N)</b> – światło nieba z okna Lighting,\n" +
                    "• <b>GetMainLight()</b> – kierunek i kolor słońca (Directional Light).\n" +
                    "Kule: sam Lambert, połysk n = 8, 32, 128, half-Lambert.\n" +
                    "Obiekty rzucają cień (przebieg ShadowCaster), ale go nie odbierają – krok 5.",
                shaders = new[] { "04_Lambert_BlinnPhong" },
                code =
                    "Light mainLight = GetMainLight();\n" +
                    "half3 L = mainLight.direction;\n" +
                    "half diffuse = saturate(dot(N, L));                       // Lambert\n" +
                    "half3 H = SafeNormalize(L + V);\n" +
                    "half specular = pow(saturate(dot(N, H)), _Shininess);    // Blinn-Phong\n" +
                    "half3 color = (albedo * diffuse + _SpecularColor.rgb * specular) * mainLight.color\n" +
                    "            + SampleSH(N) * albedo;                      // ambient",
                steps = new[]
                {
                    "Zaznacz Directional Light i obracaj go (E) – oświetlenie kul zmienia się w trybie edycji.",
                    "Na kuli „Lambert” zwiększ Siłę odbłysku – pojawia się odbłysk; większy wykładnik n zmniejsza go i wyostrza.",
                    "Na kuli „Half_Lambert” zmieniaj Zawinięcie światła 0…1 – cień własny łagodnieje (technika Valve z Half-Life 2).",
                    "Ustaw Światło otoczenia na 0 – ciemna strona kuli staje się czarna: ambient przybliża światło odbite.",
                    "Obracaj widok w oknie Scene: rozproszenie nie zależy od kamery, odbłysk przesuwa się razem z nią.",
                    "Porównaj z kulą „URP_Lit” (model PBR z wykładu 8).",
                },
                hints = new[]
                {
                    "Wektory w iloczynach skalarnych muszą być znormalizowane i w tej samej przestrzeni (tu: świata).",
                    "step(0, N·L) usuwa odbłysk po ciemnej stronie – bez tego pojawia się „przeciekający” błysk.",
                    "Przebiegi ShadowCaster i DepthOnly są dołączone z pliku Include/ShaderyPasses.hlsl – wspólny kod wielu shaderów.",
                },
                exercise = "Zastąp Blinn-Phong klasycznym Phongiem: R = reflect(-L, N); spec = pow(saturate(dot(R, V)), n). Porównaj kształt odbłysku.",
            },

            // ------------------------------------------------------------------ 5
            new Lesson
            {
                scene = "05_Cienie_i_wiele_swiatel",
                title = "Krok 5 – cienie, światła dodatkowe i mgła (szablon shadera oświetlanego)",
                summary =
                    "Pełny shader oświetlany – szablon do własnych shaderów:\n" +
                    "• cienie słońca: <b>_MAIN_LIGHT_SHADOWS</b> + TransformWorldToShadowCoord,\n" +
                    "• światła Point / Spot: pętla <b>LIGHT_LOOP</b> (Forward i Forward+),\n" +
                    "• mgła: ComputeFogFactor + MixFog,\n" +
                    "• przebiegi ShadowCaster, DepthOnly, DepthNormals.\n" +
                    "#pragma multi_compile deklaruje słowa kluczowe – URP włącza je wg ustawień.\n" +
                    "Funkcje oświetlenia: Shaders/Include/ShaderyLighting.hlsl.",
                shaders = new[] { "05_Oswietlenie_pelne" },
                code =
                    "#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE\n" +
                    "#pragma multi_compile _ _ADDITIONAL_LIGHTS\n" +
                    "#pragma multi_compile _ _CLUSTER_LIGHT_LOOP          // Forward+\n\n" +
                    "Light mainLight = GetMainLight(TransformWorldToShadowCoord(positionWS));\n" +
                    "LIGHT_LOOP_BEGIN(pixelLightCount)\n" +
                    "    Light light = GetAdditionalLight(lightIndex, positionWS, half4(1,1,1,1));\n" +
                    "    color += ShaderyBlinnPhong(light, N, V, albedo, specColor, n, 0);\n" +
                    "LIGHT_LOOP_END",
                steps = new[]
                {
                    "Na kuli „Pelne_oswietlenie” ustaw Odbieranie cieni = 0, potem 1 – porównaj z cieniem słupka.",
                    "Przesuń kolorowe światła Point w oknie Scene – oświetlają obiekty z shaderem w trybie edycji.",
                    "Ustaw Światła dodatkowe = 0 – zostaje tylko słońce i otoczenie.",
                    "Włącz mgłę: Window > Rendering > Lighting > Environment > Fog – obiekty wtapiają się w mgłę (MixFog).",
                    "Otwórz Include/ShaderyLighting.hlsl i znajdź pętlę LIGHT_LOOP_BEGIN … LIGHT_LOOP_END.",
                    "Zrób „Kopię do ćwiczeń” – to dobry początek własnego shadera oświetlanego.",
                },
                hints = new[]
                {
                    "Brak #pragma multi_compile _ _MAIN_LIGHT_SHADOWS… = brak cieni, chociaż światło je rzuca.",
                    "Forward+ (ustawienie projektu) wymaga słowa _CLUSTER_LIGHT_LOOP – bez niego światła Point i Spot nie działają.",
                    "Każde słowo kluczowe w multi_compile mnoży liczbę wariantów – deklaruj tylko potrzebne.",
                    "Frame Debugger (Window > Analysis) pokazuje, który przebieg i które słowa kluczowe narysowały obiekt.",
                },
                exercise = "Dodaj właściwość _ToonSteps i skwantyzuj natężenie światła (floor) – połączenie kroków 5 i 10.",
            },

            // ------------------------------------------------------------------ 6
            new Lesson
            {
                scene = "06_Fresnel_poswiata",
                title = "Krok 6 – efekt Fresnela: poświata krawędzi",
                summary =
                    "Poświata na krawędziach sylwetki:  fresnel = (1 − saturate(<b>N·V</b>))^p.\n" +
                    "• N·V = 1 na środku obiektu (patrzymy prostopadle), → 0 na krawędziach,\n" +
                    "• potęga p zwęża poświatę; kolor HDR + Bloom daje świecenie,\n" +
                    "• zastosowania: zaznaczenie obiektu, tarcza energetyczna, duch, atmosfera planety.\n" +
                    "Kule od lewej: p = 1, 3, 6; kula „tylko od światła”; podgląd samego czynnika.",
                shaders = new[] { "06_Fresnel_Rim" },
                code =
                    "half NdotV = saturate(dot(N, V));\n" +
                    "half fresnel = pow(1.0 - NdotV, _RimPower);\n" +
                    "color += _RimColor.rgb * fresnel * _RimIntensity;",
                steps = new[]
                {
                    "Zaznacz kulę „Sam_Fresnel” – biel tam, gdzie poświata jest najsilniejsza.",
                    "Zmieniaj Potęgę p na pozostałych kulach – od szerokiej mgiełki do cienkiej obwódki.",
                    "Na kuli „Od_strony_swiatla” obracaj Directional Light – poświata jest tylko po oświetlonej stronie.",
                    "Porównaj kulę i sześcian: płaska ściana ma stałe N·V, więc poświata jest jednolita na całej ścianie.",
                },
                hints = new[]
                {
                    "Fresnel zależy od kamery – obracaj widok w oknie Scene, a poświata trzyma się krawędzi.",
                    "Kolor [HDR] z jasnością > 1 jest potrzebny, by post-processing Bloom dał efekt świecenia.",
                },
                exercise = "Pulsuj siłą poświaty: _RimIntensity * (0.5 + 0.5 * sin(_Time.y * 4)) – przedmiot do podniesienia.",
            },

            // ------------------------------------------------------------------ 7
            new Lesson
            {
                scene = "07_Animacja_wierzcholkow",
                title = "Krok 7 – animacja wierzchołków: fala i pulsowanie",
                summary =
                    "Vertex shader przesuwa wierzchołki – geometria zmienia się tylko na GPU:\n" +
                    "• fala: y += A · sin(k · (pozycja · kierunek) + czas · v),\n" +
                    "• pulsowanie: pozycja += normalna · A · sin(…),\n" +
                    "• nowa normalna z pochodnej sinusa (inaczej oświetlenie byłoby płaskie),\n" +
                    "• ta sama funkcja w ShadowCaster / DepthOnly – cień faluje razem z siatką.\n" +
                    "Siatka 100 × 100 kwadratów – wierzchołków musi być dość dla gładkiej fali.\n" +
                    "W oknie Scene włącz Always Refresh, by zobaczyć ruch bez trybu Play.",
                shaders = new[] { "07_Fala_wierzcholki" },
                code =
                    "#define SHADERY_USE_VERTEX_OFFSET 1          // także dla cienia i głębi\n" +
                    "float3 ShaderyVertexOffset(float3 positionOS, float3 normalOS) {\n" +
                    "    float phase = dot(positionOS.xz, dir) * _Frequency + _Time.y * _Speed;\n" +
                    "    positionOS.y += sin(phase) * _Amplitude;\n" +
                    "    return positionOS; }\n" +
                    "float slope = cos(phase) * _Amplitude * _Frequency;   // nachylenie\n" +
                    "normalOS = normalize(float3(-dir.x * slope, 1, -dir.y * slope));",
                steps = new[]
                {
                    "Włącz „Always Refresh” (przycisk w panelu) – fala porusza się bez trybu Play.",
                    "Na materiale „M07_Woda” zmieniaj Amplitudę, Częstotliwość, Prędkość i Kierunek fali.",
                    "Ustaw dużą Częstotliwość – grzbiety stają się kanciaste: siatka ma skończoną liczbę wierzchołków.",
                    "Na kuli „Pulsowanie” zwiększ Amplitudę – kula „oddycha”; collider pozostaje bez zmian.",
                    "Obserwuj cień kuli – pulsuje, bo ShadowCaster używa tej samej funkcji ShaderyVertexOffset.",
                },
                hints = new[]
                {
                    "Przesunięcia w przestrzeni obiektu skalują się razem z obiektem (Transform › Scale).",
                    "Prostopadłościan otaczający (bounds) renderera się nie zmienia – zbyt duża amplituda może powodować znikanie obiektu przy krawędzi kadru.",
                    "_Time = (t/20, t, 2t, 3t), gdzie t – czas w sekundach.",
                },
                exercise = "Dodaj drugą falę o innym kierunku i częstotliwości (suma dwóch sinusów) – woda wygląda naturalniej.",
            },

            // ------------------------------------------------------------------ 8
            new Lesson
            {
                scene = "08_Przezroczystosc_i_blending",
                title = "Krok 8 – przezroczystość, mieszanie i hologram",
                summary =
                    "Mieszanie koloru shadera z tym, co już jest na ekranie:  wynik = kolor · Src + ekran · Dst.\n" +
                    "• <b>Alpha Blend</b> (SrcAlpha, OneMinusSrcAlpha) – szkło, dym,\n" +
                    "• <b>Additive</b> (SrcAlpha, One) – ogień, światło, hologram,\n" +
                    "• <b>Multiply</b> (DstColor, Zero) – przyciemnianie,\n" +
                    "• kolejka Transparent (3000), ZWrite Off, sortowanie od najdalszych.\n" +
                    "Hologram (8b): Fresnel + pozycja w świecie + czas + mieszanie addytywne.",
                shaders = new[] { "08_Przezroczystosc", "08b_Hologram" },
                code =
                    "Tags { \"Queue\" = \"Transparent\" \"RenderType\" = \"Transparent\" }\n" +
                    "Blend [_SrcBlend] [_DstBlend]     // np. SrcAlpha OneMinusSrcAlpha\n" +
                    "ZWrite [_ZWrite]                  // zwykle Off\n" +
                    "Cull [_Cull]\n" +
                    "…\n" +
                    "return half4(color, _BaseColor.a);   // alfa trafia do równania mieszania",
                steps = new[]
                {
                    "Zaznacz płytę „Alpha_Blend” i zmień kanał A koloru – krycie od 0 do 1.",
                    "Zmień Blend Src / Dst na dowolnej płycie – porównaj z płytami Additive i Multiply.",
                    "Na kuli „Kula_ZWrite_Cull” ustaw ZWrite = On i obejrzyj ją z różnych stron – obiekty za nią mogą znikać.",
                    "Na tej samej kuli ustaw Cull = Off – widać tylne ścianki (wnętrze kuli).",
                    "Włącz „Always Refresh” i obejrzyj hologram – linie skanowania i migotanie.",
                },
                hints = new[]
                {
                    "URP sortuje obiekty przezroczyste według odległości ich środka – przecinające się obiekty mogą „przeskakiwać”.",
                    "Additive tylko rozjaśnia: na białym tle niewidoczny, na ciemnym świeci.",
                    "Obiekty przezroczyste zwykle nie rzucają cieni i nie zapisują głębi (nie ma ich w _CameraDepthTexture).",
                },
                exercise = "Dodaj do hologramu zakłócenia (glitch): co pewien czas przesuń wierzchołki w osi X o losową wartość.",
            },

            // ------------------------------------------------------------------ 9
            new Lesson
            {
                scene = "09_Rozpuszczanie_alpha_clip",
                title = "Krok 9 – alpha clipping: rozpuszczanie (dissolve)",
                summary =
                    "<b>clip(x)</b> odrzuca piksel, gdy x < 0.  Rozpuszczanie: clip(szum − postęp).\n" +
                    "• tekstura szumu (Textures/Szum.png) decyduje, które piksele znikają najpierw,\n" +
                    "• krawędź dziury świeci – emisja HDR, gdy szum jest tuż nad progiem,\n" +
                    "• ta sama funkcja w ShadowCaster – dziury są także w cieniu,\n" +
                    "• obiekt pozostaje nieprzezroczysty (kolejka AlphaTest) – bez sortowania.\n" +
                    "Obiekty od lewej: postęp 0, 0.25, 0.5, 0.75.",
                shaders = new[] { "09_Rozpuszczanie" },
                code =
                    "#define SHADERY_USE_CLIP 1\n" +
                    "void ShaderyClip(float2 uv) {\n" +
                    "    clip(SAMPLE_TEXTURE2D(_NoiseMap, sampler_NoiseMap, uv).r - _Progress); }\n\n" +
                    "half edge = 1 - smoothstep(0, _EdgeWidth, noise - _Progress);\n" +
                    "color += _EdgeColor.rgb * edge;",
                steps = new[]
                {
                    "Zaznacz dowolny obiekt i przesuwaj Postęp rozpuszczania od 0 do 1.",
                    "Zmień Szerokość krawędzi i Kolor krawędzi (HDR, jasność > 1).",
                    "Zmień Skalę szumu – drobniejszy lub większy wzór dziur.",
                    "Obserwuj cień na podłodze – ma te same dziury.",
                    "Przypisz jako Szum teksturę Textures/Gradient_pionowy – obiekt znika od dołu do góry.",
                },
                hints = new[]
                {
                    "clip wyłącza na części kart wczesny test głębi (early-Z) – stosuj tylko tam, gdzie potrzeba.",
                    "Cull Off pokazuje wnętrze przez dziury; normalna tylnych ścianek jest odwracana (SV_IsFrontFace).",
                    "Tekstura szumu jest liniowa (sRGB wyłączone) – to dane, nie kolor.",
                },
                exercise = "Zamiast tekstury użyj szumu proceduralnego z kroku 11 liczonego z pozycji w świecie (positionWS).",
            },

            // ------------------------------------------------------------------ 10
            new Lesson
            {
                scene = "10_Toon_i_kontur",
                title = "Krok 10 – cieniowanie kreskówkowe (toon) i kontur",
                summary =
                    "Cel shading:\n" +
                    "• natężenie światła podzielone na progi: floor(N·L · liczbaProgów),\n" +
                    "• ostry odbłysk i poświata krawędzi – smoothstep w wąskim zakresie,\n" +
                    "• kontur: drugi przebieg (LightMode = <b>SRPDefaultUnlit</b>) rysuje obiekt\n" +
                    "  powiększony wzdłuż normalnych, tylko tylne ścianki (<b>Cull Front</b>).\n" +
                    "Uwaga na sześcian: osobne normalne ścian rozrywają kontur w narożnikach.",
                shaders = new[] { "10_Toon" },
                code =
                    "half scaled = light01 * steps;\n" +
                    "half toon = (floor(scaled) + smoothstep(0.5 - s, 0.5 + s, frac(scaled))) / steps;\n" +
                    "color = lerp(_ShadowColor.rgb, _BaseColor.rgb, toon);\n\n" +
                    "Pass { Tags { \"LightMode\" = \"SRPDefaultUnlit\" }  Cull Front\n" +
                    "    positionWS += normalWS * _OutlineWidth;  … return _OutlineColor; }",
                steps = new[]
                {
                    "Zmieniaj Liczbę progów jasności (1–5) i Miękkość progu.",
                    "Zmień Grubość konturu i Kolor konturu – grubość jest w metrach (dalej = cieńszy na ekranie).",
                    "Obejrzyj sześcian z bliska – kontur rozpada się w narożnikach.",
                    "Obracaj Directional Light – progi przesuwają się po bryle; cień rzucany też jest progowany.",
                },
                hints = new[]
                {
                    "URP rysuje w kolejce nieprzezroczystej przebiegi UniversalForward i SRPDefaultUnlit – stąd dwa przebiegi kolorowe w jednym shaderze.",
                    "Profesjonalne kontury: wygładzone normalne zapisane w dodatkowym kanale siatki albo wykrywanie krawędzi w post-processingu.",
                },
                exercise = "Zastąp progi teksturą gradientu (ramp): kolor = SAMPLE_TEXTURE2D(_Ramp, sampler_Ramp, float2(N·L · 0.5 + 0.5, 0.5)).",
            },

            // ------------------------------------------------------------------ 11
            new Lesson
            {
                scene = "11_Wzory_proceduralne",
                title = "Krok 11 – wzory proceduralne (matematyka zamiast tekstur)",
                summary =
                    "Obraz liczony z UV – bez tekstur, w dowolnej rozdzielczości:\n" +
                    "• <b>frac</b> – powtarzanie, <b>floor</b> – numer kafelka,\n" +
                    "• <b>step / smoothstep</b> – ostra lub miękka krawędź,\n" +
                    "• <b>length</b> – koła, <b>atan2</b> – kąt (spirala),\n" +
                    "• hash + interpolacja – szum wartości, fBm – suma oktaw,\n" +
                    "• suma sinusów – plazma.\n" +
                    "Wszystkie tablice: jeden shader, inne ustawienie „Wzór”.",
                shaders = new[] { "11_Wzory_proceduralne" },
                code =
                    "float2 p = frac(uv * _Scale) - 0.5;                 // środek kafelka\n" +
                    "float v = 1 - smoothstep(r - s, r + s, length(p));  // koło\n\n" +
                    "float angle = atan2(p.y, p.x) / TWO_PI + 0.5;      // 0…1\n" +
                    "float n = ShaderyFbm(uv * _Scale + _Time.y);        // szum\n" +
                    "return half4(lerp(_ColorA.rgb, _ColorB.rgb, v), 1);",
                steps = new[]
                {
                    "Włącz „Always Refresh” – wzory się animują.",
                    "Zaznacz tablicę i zmień Wzór w Inspektorze – ten sam shader pokazuje kolejne funkcje.",
                    "Zmieniaj Skalę i Miękkość krawędzi (smoothstep: od ostrej 0.001 do rozmytej).",
                    "W kodzie znajdź ShaderyValueNoise – losowe wartości w narożnikach siatki, płynnie interpolowane.",
                },
                hints = new[]
                {
                    "if zależne od właściwości materiału jest tanie (każdy piksel wybiera tę samą gałąź). Wiele osobnych wzorów lepiej rozdzielić słowami kluczowymi (krok 13).",
                    "Szum proceduralny kosztuje więcej niż odczyt tekstury – w grach często zapisuje się go do tekstury.",
                },
                exercise = "Połącz dwa wzory: koła maskowane szumem (v = kola * step(0.5, szum)).",
            },

            // ------------------------------------------------------------------ 12
            new Lesson
            {
                scene = "12_Mapa_normalnych",
                title = "Krok 12 – mapa normalnych (tangent space)",
                summary =
                    "Detal powierzchni bez dodatkowej geometrii:\n" +
                    "• tekstura RGB = normalna w przestrzeni stycznej (<b>UnpackNormalScale</b>),\n" +
                    "• macierz <b>TBN</b> (styczna, bistyczna, normalna) przelicza ją do świata,\n" +
                    "• import tekstury: Texture Type = Normal map,\n" +
                    "• siatka potrzebuje stycznych (TANGENT) – prymitywy Unity je mają.\n" +
                    "Ściany: siła 0 (płasko), 0.5, 1, 2; kula z podglądem normalnych jako koloru.",
                shaders = new[] { "12_Mapa_normalnych" },
                code =
                    "half3 normalTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, …, uv), _BumpScale);\n" +
                    "float3 bitangentWS = tangentWS.w * cross(normalWS, tangentWS.xyz);\n" +
                    "half3x3 TBN = half3x3(tangentWS.xyz, bitangentWS, normalWS);\n" +
                    "half3 N = normalize(TransformTangentToWorld(normalTS, TBN));",
                steps = new[]
                {
                    "Obracaj Directional Light – cegły na płaskich ścianach mają światło i cień.",
                    "Zmieniaj Siłę mapy normalnych (0 = płasko).",
                    "Na kuli ustaw Pokaż normalne jako kolor = 1 – kolor zmienia się w obrębie cegły.",
                    "Zaznacz teksturę Textures/Cegly_normal: Texture Type = Normal map. Zmień na Default i Apply – shader źle odczyta normalne (cofnij zmianę).",
                    "Spójrz na ścianę pod ostrym kątem – płaska sylwetka zdradza brak prawdziwej geometrii.",
                },
                hints = new[]
                {
                    "Unity używa normal map w konwencji OpenGL (Y+). Mapy z silników DirectX (Y−) wymagają odwrócenia kanału G.",
                    "Normal mapę zwykle wypieka się z modelu high-poly (Blender, Substance) albo liczy z mapy wysokości – tak powstała tu tekstura cegieł.",
                },
                exercise = "Dodaj drugą mapę normalnych (detal) z innym Tiling i połącz: normalize(float3(n1.xy + n2.xy, n1.z * n2.z)).",
            },

            // ------------------------------------------------------------------ 13
            new Lesson
            {
                scene = "13_Slowa_kluczowe_warianty",
                title = "Krok 13 – słowa kluczowe i warianty shadera",
                summary =
                    "Jeden plik shadera – wiele skompilowanych wariantów:\n" +
                    "• <b>[Toggle(_USE_TEXTURE)]</b>, <b>[KeywordEnum(Flat, Lambert, Toon)]</b> w Properties,\n" +
                    "• <b>#pragma shader_feature_local</b> – warianty tylko dla słów użytych w materiałach,\n" +
                    "• <b>#pragma multi_compile</b> – zawsze wszystkie (słowa URP: cienie, mgła),\n" +
                    "• #if defined(_USE_RIM) … #endif – kod tylko w wybranych wariantach.\n" +
                    "Siatka 3 × 4 = 12 wariantów: wiersze – cieniowanie, kolumny – tekstura / poświata.",
                shaders = new[] { "13_Slowa_kluczowe" },
                code =
                    "[Toggle(_USE_RIM)] _UseRim (\"Poświata\", Float) = 0\n" +
                    "[KeywordEnum(Flat, Lambert, Toon)] _Shading (\"Cieniowanie\", Float) = 1\n\n" +
                    "#pragma shader_feature_local_fragment _USE_RIM\n" +
                    "#pragma shader_feature_local_fragment _SHADING_FLAT _SHADING_LAMBERT _SHADING_TOON\n\n" +
                    "#if defined(_USE_RIM)\n    color += _RimColor.rgb * pow(1 - saturate(dot(N, V)), 3);\n#endif",
                steps = new[]
                {
                    "Zaznacz kulę i przełącz „Użyj tekstury” – Inspektor włącza słowo _USE_TEXTURE.",
                    "W Inspektorze materiału kliknij ⋮ > Debug – pole Shader Keywords pokazuje włączone słowa.",
                    "Zaznacz plik shadera 13 w Project – Inspektor pokazuje liczbę wariantów (Compile and show code › Variants).",
                    "Porównaj #pragma shader_feature_local_fragment z #pragma multi_compile w shaderze 05.",
                },
                hints = new[]
                {
                    "shader_feature: wariant nieużyty przez żaden materiał nie trafi do buildu – włączenie słowa skryptem w grze nie zadziała.",
                    "Skrypt: material.EnableKeyword(\"_USE_RIM\") / DisableKeyword; nowsze API: LocalKeyword i material.SetKeyword.",
                    "Każde słowo w multi_compile podwaja liczbę wariantów – czas kompilacji i rozmiar buildu.",
                },
                exercise = "Dodaj [Toggle(_USE_PULSE)] z pulsującą jasnością i sprawdź, jak zmieniła się liczba wariantów.",
            },

            // ------------------------------------------------------------------ 14
            new Lesson
            {
                scene = "14_Stencil_portal",
                title = "Krok 14 – bufor szablonu (stencil): magiczne pudełko",
                summary =
                    "Stencil – liczba 0–255 dla każdego piksela ekranu:\n" +
                    "• maska (14a): ColorMask 0, ZWrite Off,\n" +
                    "  Stencil { Ref n  Comp Always  Pass Replace },\n" +
                    "• obiekt (14b): Stencil { Ref n  Comp Equal } – rysowany tylko w oknie z wartością n,\n" +
                    "• maska w kolejce Geometry-10 – rysowana przed obiektami.\n" +
                    "Każda ściana pudełka to okno do innego świata (Ref 1–4).",
                shaders = new[] { "14a_Stencil_maska", "14b_Stencil_obiekt" },
                code =
                    "// maska\n" +
                    "ColorMask 0  ZWrite Off\n" +
                    "Stencil { Ref [_StencilRef]  Comp Always  Pass Replace }\n\n" +
                    "// obiekt za oknem\n" +
                    "Stencil { Ref [_StencilRef]  Comp Equal }",
                steps = new[]
                {
                    "Obejdź pudełko w oknie Scene – przez każdą ścianę widać inny świat.",
                    "Zaznacz „Okno_1” i zmień Stencil Ref na 2 – okno pokazuje świat drugiej ściany.",
                    "Na obiekcie z jednego ze światów zmień Stencil Comp na NotEqual – obiekt widać wszędzie poza oknem.",
                    "Wyłącz obiekt „Okno_1” (checkbox w Inspektorze) – świat 1 znika.",
                },
                hints = new[]
                {
                    "Okno ma Cull Back – od tyłu nie działa, dlatego światy nie „wyciekają” z pudełka.",
                    "Stencil ma też ReadMask, WriteMask i operacje Fail / ZFail – np. sylwetka postaci za ścianą (X-ray).",
                    "Renderer URP ma funkcję Render Objects, która ustawia stencil bez pisania shadera.",
                },
                exercise = "Zrób efekt X-ray: drugi przebieg z ZTest Greater rysuje jednolity kolor tylko tam, gdzie obiekt jest zasłonięty.",
            },

            // ------------------------------------------------------------------ 15
            new Lesson
            {
                scene = "15_Glebia_i_obraz_sceny",
                title = "Krok 15 – tekstury kamery: głębia (pole siłowe) i obraz sceny (szkło)",
                summary =
                    "Tekstury kamery URP (URP Asset: Depth Texture i Opaque Texture włączone):\n" +
                    "• <b>_CameraDepthTexture</b>: SampleSceneDepth + LinearEyeDepth,\n" +
                    "• pole siłowe świeci, gdzie głębia sceny ≈ głębia powierzchni (przecięcia),\n" +
                    "• <b>_CameraOpaqueTexture</b>: SampleSceneColor(screenUV + przesunięcie),\n" +
                    "• szkło i żar: przesunięcie z mapy normalnych przewijanej w czasie.\n" +
                    "Współrzędne ekranu: GetNormalizedScreenSpaceUV(positionCS).",
                shaders = new[] { "15a_Pole_silowe", "15b_Szklo_znieksztalcenie" },
                code =
                    "float2 screenUV = GetNormalizedScreenSpaceUV(input.positionCS);\n" +
                    "float sceneDepth = LinearEyeDepth(SampleSceneDepth(screenUV), _ZBufferParams);\n" +
                    "half intersect = 1 - saturate((sceneDepth - input.eyeDepth) / _IntersectWidth);\n\n" +
                    "half3 behind = SampleSceneColor(screenUV + normalTS.xy * _Distortion);",
                steps = new[]
                {
                    "Przesuń kulę „Pole_silowe” tak, by przecinała podłogę i sześciany – linia przecięcia świeci.",
                    "Zmień Szerokość przecięcia (metry).",
                    "Włącz „Always Refresh” – szkło faluje, pole siłowe ma przesuwające się pasy.",
                    "Zmień Siłę zniekształcenia szkła; przy 0 szkło tylko zabarwia tło.",
                    "Otwórz Assets/Settings/PC_RPAsset i wyłącz Depth Texture – pole traci przecięcia (potem włącz z powrotem).",
                },
                hints = new[]
                {
                    "Tekstury kamery kosztują pamięć i czas kopiowania – włączaj je tylko wtedy, gdy shadery ich używają.",
                    "Obiekty przezroczyste nie trafiają do tekstur kamery – są rysowane później.",
                },
                exercise = "Zrób wodę: płaszczyzna z falą z kroku 7, zniekształceniem z 15b i pianą przy brzegu z 15a.",
            },

            // ------------------------------------------------------------------ 16
            new Lesson
            {
                scene = "16_Skrypt_steruje_shaderem",
                title = "Krok 16 – skrypt C# steruje shaderem",
                summary =
                    "Trzy sposoby przekazania danych ze skryptu:\n" +
                    "• <b>materiał</b> (sharedMaterial) – zmiana dla wszystkich obiektów z materiałem,\n" +
                    "• <b>MaterialPropertyBlock</b> – wartość dla jednego renderera, bez kopii materiału,\n" +
                    "• <b>zmienna globalna</b> – Shader.SetGlobalVector – widzą ją wszystkie shadery.\n" +
                    "Kula ustawia globalną pozycję – słupki odginają się i świecą.\n" +
                    "Skrypty mają [ExecuteAlways] – przesuń kulę w oknie Scene (bez Play).",
                shaders = new[] { "16_Interakcja_ze_skryptem" },
                code =
                    "// C#\n" +
                    "Shader.SetGlobalVector(\"_Shadery_InteractorPos\", new Vector4(p.x, p.y, p.z, radius));\n" +
                    "block.SetColor(\"_BaseColor\", color);  renderer.SetPropertyBlock(block);\n\n" +
                    "// HLSL – zmienna globalna poza CBUFFER materiału\n" +
                    "float4 _Shadery_InteractorPos;",
                steps = new[]
                {
                    "Zaznacz „Kula_sterujaca” i przesuwaj ją (W) – słupki odginają się w trybie edycji.",
                    "Na komponencie Global Interactor zmień Radius – zasięg działania.",
                    "Zaznacz słupek z komponentem Property Block Color i zmień kolor – zmienia się tylko ten obiekt.",
                    "Frame Debugger: obiekty z MaterialPropertyBlock nie są łączone przez SRP Batcher.",
                },
                hints = new[]
                {
                    "renderer.material tworzy KOPIĘ materiału (trzeba ją potem zniszczyć), renderer.sharedMaterial zmienia zasób dla wszystkich.",
                    "Shader.PropertyToID(\"_Nazwa\") obliczony raz jest szybszy niż tekst w każdej klatce.",
                    "Zmienne globalne deklaruje się w shaderze poza CBUFFER UnityPerMaterial.",
                },
                exercise = "Obsłuż kilka kul: Shader.SetGlobalVectorArray i pętla w shaderze po wszystkich pozycjach.",
            },

            // ------------------------------------------------------------------ 17
            new Lesson
            {
                scene = "17_Shader_Graph_cwiczenie",
                title = "Krok 17 – Shader Graph: te same efekty bez pisania kodu",
                summary =
                    "Shader Graph (część URP – bez dodatkowych pakietów):\n" +
                    "• węzły zamiast funkcji: Fresnel Effect, Sample Texture 2D, Time, Step, Lerp,\n" +
                    "• Master Stack: Vertex (Position, Normal), Fragment (Base Color, Emission, Alpha),\n" +
                    "• właściwości z panelu Blackboard trafiają do materiału,\n" +
                    "• węzeł Custom Function – własny kod HLSL w grafie.\n" +
                    "Zadanie: odtwórz rozpuszczanie (krok 9) i Fresnela (krok 6) – instrukcja w Przewodniku.",
                shaders = new[] { "09_Rozpuszczanie", "06_Fresnel_Rim" },
                code =
                    "Sample Texture 2D (Szum).R ──► Step (Edge = Postep) ──► Alpha  [Alpha Clipping]\n" +
                    "Szum − Postep ──► Smoothstep(0, 0.05) ──► One Minus ──► × KolorKrawedzi ──► Emission\n" +
                    "Fresnel Effect (Power) ──► × KolorPoswiaty ──► Add ──► Emission",
                steps = new[]
                {
                    "Project › Create › Shader Graph › URP › Lit Shader Graph; nazwij „SG_Rozpuszczanie” i otwórz dwuklikiem.",
                    "W Blackboard (+) dodaj: Postep (Float, Slider 0–1), KolorKrawedzi (Color, HDR), Szum (Texture2D – przypisz Textures/Szum).",
                    "Sample Texture 2D (Szum) › R → Step (Edge = Postep) → Fragment › Alpha; w Graph Inspector zaznacz Alpha Clipping.",
                    "Krawędź: R − Postep → Smoothstep (0, 0.05) → One Minus → Multiply × KolorKrawedzi → Emission.",
                    "Dodaj Fresnel Effect (Power 3) → Multiply × kolor → Add do Emission.",
                    "Save Asset; Create › Material z grafu i przeciągnij go na obiekt „Twoj_material_tutaj”. Porównaj z obiektami obok (shadery 09 i 06).",
                },
                hints = new[]
                {
                    "Podgląd na każdym węźle to odpowiednik „debugowania kolorem” z kroku 3.",
                    "Graph Inspector › Graph Settings: Surface Type, Alpha Clipping, Render Face – odpowiedniki stanów z kroku 8.",
                    "Prawy przycisk na pliku grafu › Show Generated Code – wygenerowany HLSL; porównaj z własnymi shaderami.",
                },
                exercise = "Dodaj w grafie falowanie wierzchołków (Position + Normal · sin(Time)) – odpowiednik kroku 7.",
            },
        };
    }
}
