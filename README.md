# Shadery w Unity (URP) – kurs krok po kroku

Projekt Unity **6.3 LTS (6000.3.24f1)** do wykładu 8a „Shadery w Unity”. Zawiera **19 shaderów HLSL pisanych ręcznie** dla URP (od najprostszego koloru po stencil, tekstury kamery i komunikację skrypt → shader) oraz **24 sceny-lekcje**: 16 lekcji pisania shaderów w HLSL i 8 lekcji **Shader Graph krok po kroku** (te same efekty budowane z węzłów).

**Najważniejsze: wszystko widać bez trybu Play.** Materiały, światła, etykiety i podpowiedzi działają w trybie edycji – zmieniasz suwak w Inspektorze i od razu widzisz efekt w oknach Scene i Game. Tryb Play jest dodatkiem (sterowanie parametrami z klawiatury, animacje).

- Render pipeline: **URP** (ścieżka renderowania **Forward+**, Depth Texture i Opaque Texture włączone w `Assets/Settings/PC_RPAsset`)
- Pakiety: **Input System**, **uGUI** – bez dodatkowych pakietów (Shader Graph jest częścią URP)
- Tekstury (siatka UV, szum, cegły i ich mapa normalnych, fale), siatka 100 × 100 i materiały tworzy generator scen – projekt nie zawiera zewnętrznych grafik

---

## 1. Szybki start

1. Otwórz projekt w Unity Hub (wersja **6000.3.24f1**) albo uruchom `Narzedzia/Otworz_projekt_w_Unity.bat`.
2. Przy pierwszym otwarciu pojawi się pytanie „Wygenerować teraz 24 scen?” – wybierz **Generuj** (ok. 1 minuty, Unity kompiluje shadery). Potem otworzy się scena 01 i okno **Przewodnik**.
3. Pracuj w oknie **Scene** – w lewym dolnym rogu jest **panel przewodnika** z instrukcją bieżącego kroku.
4. Następna lekcja: przycisk **Następny krok ▶** w oknie Przewodnik, potem **Otwórz scenę**.

> Animacje zależne od czasu (`_Time`: fale, przesuwanie UV, hologram) poruszają się w oknie Scene po włączeniu **Always Refresh** – przycisk w panelu przewodnika lub w oknie Przewodnik (to samo co menu efektów nad widokiem Scene).
> Obiekt różowy (magenta) = błąd kompilacji shadera. Okno Przewodnik pokazuje wtedy numer linii i komunikat; pełna lista – Inspektor pliku `.shader` i okno Console.

### Build Windows (opcjonalnie)
`Narzedzia/Generuj_sceny_i_zbuduj_Windows.bat` (edytor z tym projektem musi być zamknięty) – generuje sceny i buduje `Builds/Windows/ShaderyDemo.exe`.

---

## 2. Narzędzia w edytorze (tryb edycji)

| Narzędzie | Gdzie | Co robi |
|---|---|---|
| **Przewodnik krok po kroku** | menu **Shadery → Przewodnik krok po kroku** | lista 24 kroków; dla kroku: opis, najważniejszy kod, instrukcja z polami do odhaczania (zapamiętywane), podpowiedzi odsłaniane po jednej, ćwiczenie; przyciski *Otwórz scenę*, *Otwórz shader*, *Kopia do ćwiczeń*, *Zaznacz obiekt z materiałem*, *Always Refresh* |
| **Panel w oknie Scene** | lewy dolny róg okna Scene (zwijany ▼) | bieżąca instrukcja (◀ ▶), podpowiedź, Always Refresh, otwórz shader, zaznacz materiał |
| **Etykiety przy obiektach** | okno Scene | tytuł + **bieżące wartości** najważniejszych właściwości materiału – zmieniają się razem z suwakami; wyłączanie: **Shadery → Etykiety w oknie Scene** |
| **Komponent Shader Hint** | Inspektor zaznaczonego obiektu | podpowiedź i suwaki tylko tych właściwości, które warto zmienić w danym kroku |
| **Kopia do ćwiczeń** | okno Przewodnik | kopiuje shader do `Assets/Shadery/Moje` (nazwa w menu `Moje/…`), tworzy materiał i przypisuje go do zaznaczonego obiektu albo nowej kuli – gotowe do edycji |
| **Tabliczki** | w scenie (okna Scene i Game) | opisy obiektów widoczne bez trybu Play |

Pozostałe polecenia menu **Shadery**: *Generuj wszystkie sceny*, *Panel scen* (otwórz / ▶ / wygeneruj jedną scenę), *Otwórz pierwszą scenę i uruchom Play*, *Zbuduj wersję Windows (x64)*, *Napraw ustawienia projektu*, *Otwórz instrukcję (README.md)*.

> **Ponowne generowanie** sceny lub wszystkich scen przywraca domyślne wartości materiałów `Assets/Shadery/Materials`. Własne eksperymenty rób w kopiach (`Assets/Shadery/Moje`) – generator ich nie dotyka.

---

## 3. Sterowanie w trybie Play

| Klawisz / mysz | Działanie |
|---|---|
| **A / D** | wybór parametru materiału (panel stanu, prawy górny róg) |
| **W / S** | zmiana wartości (przytrzymanie przyspiesza) |
| **Spacja** | animacja parametru (np. postęp rozpuszczania) / akcja sceny |
| **LPM** | zatrzymaj / wznów ruch (obrót słońca, światła, pudełko, kula) |
| **PPM** | scena 13: tekstura / poświata obiektu testowego |
| **C** | pokaż / ukryj panel opisu |
| **przytrzymaj E** | reset sceny |
| **1 / 2** | poprzednia / następna scena |
| **Esc** | wyjście (w buildzie) |

W trybie Play skrypt `MaterialParamDemo` pracuje na **kopiach** materiałów – zmiany nie zapisują się w plikach.

---

## 4. Kroki kursu (sceny i shadery)

| Scena | Shader (`Assets/Shadery/Shaders`) | Zagadnienie |
|---|---|---|
| 01_Pierwszy_shader_kolor | `01_Kolor` | budowa pliku .shader: Properties, Tags, Pass, vertex / fragment, CBUFFER, SRP Batcher |
| 02_Tekstura_i_UV | `02_Tekstura_UV` | TEXTURE2D / SAMPLER, UV, Tiling/Offset (`_ST`), `_Time` – przesuwanie UV |
| 03_Podglad_danych_debug | `03_Podglad_danych` | „debugowanie kolorem”: normalne Object / World Space, pozycja, kierunek kamery, N·V |
| 04_Lambert_i_Blinn_Phong | `04_Lambert_BlinnPhong` | Lambert, Blinn-Phong, half-Lambert, ambient (SampleSH), przebieg ShadowCaster |
| 05_Cienie_i_wiele_swiatel | `05_Oswietlenie_pelne` | odbieranie cieni, światła Point (Forward+: `_CLUSTER_LIGHT_LOOP`), mgła, emisja – szablon shadera oświetlanego |
| 06_Fresnel_poswiata | `06_Fresnel_Rim` | efekt Fresnela, poświata krawędzi |
| 07_Animacja_wierzcholkow | `07_Fala_wierzcholki` | fala i pulsowanie w vertex shaderze, normalne z pochodnej, cień z przesunięciem |
| 08_Przezroczystosc_i_blending | `08_Przezroczystosc`, `08b_Hologram` | Blend Src/Dst, ZWrite, Cull, kolejka Transparent; hologram |
| 09_Rozpuszczanie_alpha_clip | `09_Rozpuszczanie` | `clip()`, szum, świecąca krawędź, dziury w cieniu |
| 10_Toon_i_kontur | `10_Toon` | cel shading (progi), kontur „inverted hull” – dwa przebiegi |
| 11_Wzory_proceduralne | `11_Wzory_proceduralne` | frac, floor, step, smoothstep, length, atan2, szum, fBm, plazma |
| 12_Mapa_normalnych | `12_Mapa_normalnych` | normal mapping w przestrzeni stycznej, macierz TBN |
| 13_Slowa_kluczowe_warianty | `13_Slowa_kluczowe` | `[Toggle]`, `[KeywordEnum]`, shader_feature vs multi_compile, warianty |
| 14_Stencil_portal | `14a_Stencil_maska`, `14b_Stencil_obiekt` | bufor stencil – magiczne pudełko z czterema światami |
| 15_Glebia_i_obraz_sceny | `15a_Pole_silowe`, `15b_Szklo_znieksztalcenie` | `_CameraDepthTexture` (przecięcia), `_CameraOpaqueTexture` (szkło, żar) |
| 16_Skrypt_steruje_shaderem | `16_Interakcja_ze_skryptem` | Shader.SetGlobalVector, MaterialPropertyBlock, `[ExecuteAlways]` |
| 17_Shader_Graph_cwiczenie | graf `SG_17_Kolor` (wzór: `01_Kolor`) | Shader Graph: interfejs, Blackboard, Reference, pierwszy graf Unlit |
| 18_SG_Tekstura_UV_czas | `SG_18_Tekstura` (wzór: `02`) | Sample Texture 2D, Tiling And Offset, Time |
| 19_SG_Lit_i_Fresnel | `SG_19_Fresnel` (wzór: `06`) | Lit Shader Graph (PBR), Fresnel Effect, kolor HDR → Emission |
| 20_SG_Animacja_wierzcholkow | `SG_20_Fala` (wzór: `07`) | Vertex › Position: Position, Normal Vector, Sine |
| 21_SG_Rozpuszczanie | `SG_21_Rozpuszczanie` (wzór: `09`) | Alpha Clipping, Alpha Clip Threshold, świecąca krawędź |
| 22_SG_Przezroczystosc_i_glebia | `SG_22_Pole` (wzór: `15a`) | Surface Type Transparent, Scene Depth, Screen Position |
| 23_SG_Custom_Function_i_Keywords | `SG_23_Szum` (wzór: `11`, `13`) | Custom Function (plik HLSL), Boolean Keyword, Sub Graph |
| 24_SG_Skrypt_steruje_grafem | `SG_24_Interakcja` (wzór: `16`) | Reference w skrypcie (MaterialPropertyBlock), właściwość globalna (Scope = Global) |

### Lekcje Shader Graph (17–24)

W każdej scenie jest obiekt **„Twoj_graf_tutaj”** (miejsce na Twój graf) i obok **wzór** – ten sam efekt napisany wcześniej w HLSL. W oknie Przewodnik (i w panelu okna Scene) lekcja ma przyciski:

1. **Utwórz graf** – nowy Lit / Unlit Shader Graph w `Assets/Shadery/Moje` (wpisz proponowaną nazwę, np. `SG_17_Kolor`),
2. **Otwórz graf** – okno Shader Graph,
3. **Przypisz graf do obiektu** – tworzy materiał z grafu (puste tekstury: siatka UV albo szum) i przypisuje go do „Twoj_graf_tutaj”,
4. **Sprawdź** – automatyczna lista kontrolna: czy graf jest przypisany, czy ma właściwości o właściwych nazwach referencyjnych (Reference) i typach, tryb HDR koloru, słowo kluczowe, tryb przezroczysty; punkty „sprawdź sam” odhacza się ręcznie.

Po każdej zmianie w grafie kliknij **Save Asset** w oknie Shader Graph – wynik sprawdzenia odświeża się sam. Plik `Shaders/Include/ShaderyGraphFunctions.hlsl` zawiera funkcje dla węzła **Custom Function** (krok 23), a komponent **Graph Property Driver** pokazuje sterowanie właściwością grafu ze skryptu (krok 24).

Dodatkowe przykłady: Package Manager › Shader Graph › zakładka **Samples** (przykłady dołączone do pakietu, bez instalowania nowych pakietów).

Wspólny kod shaderów:
- `Shaders/Include/ShaderyLighting.hlsl` – Blinn-Phong dla światła głównego i świateł dodatkowych (Forward / Forward+), ambient,
- `Shaders/Include/ShaderyPasses.hlsl` – przebiegi ShadowCaster, DepthOnly, DepthNormals z opcjonalnym przesunięciem wierzchołków i wycinaniem.

---

## 5. Struktura projektu

```
Assets/Shadery/
  Shaders/            19 shaderów .shader + Include/*.hlsl (w tym funkcje dla Custom Function)
  Scripts/Core/       Lessons.cs (treść kursu), ShaderLesson, ShaderHint, HUD, wejście, ParamPanel
  Scripts/Demo/       MaterialParamDemo, KeywordDemo, GlobalInteractor, PropertyBlockColor, GraphPropertyDriver, Spinner, Orbiter
  Editor/             generator scen, Przewodnik, panel w oknie Scene, etykiety, inspektor ShaderHint,
                      ShaderGraphTools (tworzenie, przypisywanie i sprawdzanie grafów)
  Materials/ Textures/ Meshes/ Scenes/ Data/   – tworzone przez generator
  Moje/               Twoje kopie shaderów („Kopia do ćwiczeń”) i Twoje grafy Shader Graph z materiałami
Narzedzia/            pliki .bat: otwarcie projektu, generowanie scen, build Windows
```

Treść lekcji (opis, instrukcje, podpowiedzi, ćwiczenia) jest w jednym pliku `Scripts/Core/Lessons.cs` – z niego korzystają panel opisu w grze, panel w oknie Scene i okno Przewodnik.
