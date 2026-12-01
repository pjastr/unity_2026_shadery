using UnityEngine;

namespace Shadery
{
    /// <summary>
    /// Zmienia jedną właściwość koloru TYLKO dla tego renderera – MaterialPropertyBlock,
    /// bez tworzenia kopii materiału. [ExecuteAlways] – widoczne w trybie edycji.
    /// Uwaga: renderer z MaterialPropertyBlock nie jest łączony przez SRP Batcher.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(Renderer))]
    public class PropertyBlockColor : MonoBehaviour
    {
        public string property = "_BaseColor";
        public Color color = Color.red;

        MaterialPropertyBlock m_Block;

        void OnEnable() => Apply();
        void OnValidate() => Apply();

        void OnDisable()
        {
            var r = GetComponent<Renderer>();
            if (r != null) r.SetPropertyBlock(null);
        }

        public void Apply()
        {
            var r = GetComponent<Renderer>();
            if (r == null) return;
            if (m_Block == null) m_Block = new MaterialPropertyBlock();
            r.GetPropertyBlock(m_Block);
            m_Block.SetColor(property, color);
            r.SetPropertyBlock(m_Block);
        }
    }
}
