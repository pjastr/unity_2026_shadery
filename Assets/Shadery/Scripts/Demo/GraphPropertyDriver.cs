using UnityEngine;

namespace Shadery
{
    /// <summary>
    /// Skrypt ustawia właściwość materiału (np. grafu Shader Graph) po nazwie referencyjnej (Reference)
    /// przez MaterialPropertyBlock – bez zmiany pliku materiału. [ExecuteAlways]: suwak działa w trybie edycji.
    /// W trybie Play wartość może pulsować (animate).
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(Renderer))]
    public class GraphPropertyDriver : MonoBehaviour
    {
        [Tooltip("Reference właściwości z Blackboard, np. _Jasnosc")]
        public string reference = "_Jasnosc";
        [Range(0f, 4f)] public float value = 1f;
        [Tooltip("Tryb Play: wartość pulsuje między 0 a Value")]
        public bool animate = true;
        public float period = 2f;

        MaterialPropertyBlock m_Block;

        void OnEnable() => Apply(value);
        void OnValidate() => Apply(value);

        void OnDisable()
        {
            var r = GetComponent<Renderer>();
            if (r != null) r.SetPropertyBlock(null);
        }

        void Update()
        {
            if (Application.isPlaying && animate)
                Apply(value * (0.5f + 0.5f * Mathf.Sin(Time.time * 2f * Mathf.PI / Mathf.Max(0.1f, period))));
        }

        void Apply(float v)
        {
            var r = GetComponent<Renderer>();
            if (r == null || string.IsNullOrEmpty(reference)) return;
            if (m_Block == null) m_Block = new MaterialPropertyBlock();
            r.GetPropertyBlock(m_Block);
            m_Block.SetFloat(reference, v);
            r.SetPropertyBlock(m_Block);
        }
    }
}
