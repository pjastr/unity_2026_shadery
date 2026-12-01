using UnityEngine;

namespace Shadery
{
    /// <summary>
    /// Ustawia zmienną GLOBALNĄ shaderów: _Shadery_InteractorPos = (pozycja, promień).
    /// [ExecuteAlways] – działa także w trybie edycji: przesuń obiekt w oknie Scene,
    /// a shadery (krok 16) zareagują od razu.
    /// </summary>
    [ExecuteAlways]
    public class GlobalInteractor : MonoBehaviour
    {
        static readonly int InteractorId = Shader.PropertyToID("_Shadery_InteractorPos");

        [Tooltip("Zasięg działania w metrach (składowa w wektora)")]
        public float radius = 2.5f;

        void OnEnable() => Apply();
        void OnValidate() => Apply();
        void Update() => Apply();

        void OnDisable()
        {
            Shader.SetGlobalVector(InteractorId, new Vector4(0f, -1000f, 0f, 0f));
        }

        void Apply()
        {
            Vector3 p = transform.position;
            Shader.SetGlobalVector(InteractorId, new Vector4(p.x, p.y, p.z, radius));
        }

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.8f, 0.2f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
