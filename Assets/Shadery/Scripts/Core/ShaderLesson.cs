using UnityEngine;

namespace Shadery
{
    /// <summary>
    /// Znacznik sceny-lekcji (na obiekcie DemoManager). Narzędzia edytora (panel w oknie Scene,
    /// okno Shadery > Przewodnik krok po kroku) czytają z niego, który to krok kursu
    /// i które materiały pokazać przyciskiem „Zaznacz materiał”.
    /// </summary>
    [DisallowMultipleComponent]
    public class ShaderLesson : MonoBehaviour
    {
        [Tooltip("Nazwa sceny = klucz lekcji w Lessons.All")]
        public string lessonScene;
        [Tooltip("Materiały tej lekcji – kolejno zaznaczane przyciskiem w panelu")]
        public Material[] materials;
        [Tooltip("Gdzie postawić obiekt z kopią shadera (przycisk „Kopia do ćwiczeń”)")]
        public Vector3 exerciseSpot = new Vector3(0f, 0.6f, -2.5f);

        public Lesson Lesson => Lessons.Find(lessonScene);
    }
}
