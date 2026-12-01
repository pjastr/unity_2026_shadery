using System.Text;
using UnityEngine;

namespace Shadery
{
    /// <summary>
    /// Scena 13 (tryb Play): włączanie słów kluczowych skryptem na kopii materiału obiektu testowego.
    /// Spacja – cieniowanie (_SHADING_FLAT / _LAMBERT / _TOON), PPM – tekstura / poświata.
    /// Wszystkie 12 kombinacji używają materiały w scenie, więc warianty są też w buildzie.
    /// </summary>
    public class KeywordDemo : DemoActionBase
    {
        public Renderer target;

        static readonly string[] Shading = { "_SHADING_FLAT", "_SHADING_LAMBERT", "_SHADING_TOON" };
        static readonly string[] Extras = { "brak", "_USE_TEXTURE", "_USE_RIM", "_USE_TEXTURE + _USE_RIM" };

        Material m_Instance;
        int m_Shading = 1;
        int m_Extra;

        void Start()
        {
            if (target == null) return;
            m_Instance = new Material(target.sharedMaterial) { name = target.sharedMaterial.name + " (Play)" };
            target.sharedMaterial = m_Instance;
            Apply();
        }

        void OnDestroy()
        {
            if (m_Instance != null) Destroy(m_Instance);
        }

        public override void OnMainAction()
        {
            m_Shading = (m_Shading + 1) % Shading.Length;
            Apply();
            DemoHud.Log("EnableKeyword(\"" + Shading[m_Shading] + "\")");
        }

        public override void OnTertiaryAction()
        {
            m_Extra = (m_Extra + 1) % Extras.Length;
            Apply();
            DemoHud.Log("dodatki: " + Extras[m_Extra]);
        }

        void Apply()
        {
            if (m_Instance == null) return;
            for (int i = 0; i < Shading.Length; i++)
            {
                if (i == m_Shading) m_Instance.EnableKeyword(Shading[i]);
                else m_Instance.DisableKeyword(Shading[i]);
            }
            m_Instance.SetFloat("_Shading", m_Shading);

            bool tex = m_Extra == 1 || m_Extra == 3;
            bool rim = m_Extra == 2 || m_Extra == 3;
            SetToggle("_USE_TEXTURE", "_UseTexture", tex);
            SetToggle("_USE_RIM", "_UseRim", rim);
        }

        void SetToggle(string keyword, string property, bool on)
        {
            m_Instance.SetFloat(property, on ? 1f : 0f);   // wartość dla Inspektora
            if (on) m_Instance.EnableKeyword(keyword);      // słowo kluczowe dla shadera
            else m_Instance.DisableKeyword(keyword);
        }

        void Update()
        {
            if (m_Instance == null) return;
            var sb = new StringBuilder();
            sb.Append("<b>Obiekt testowy</b> (środek, z przodu)\n");
            sb.Append("<b>Spacja</b> – cieniowanie: ").Append(Shading[m_Shading]).Append('\n');
            sb.Append("<b>PPM</b> – dodatki: ").Append(Extras[m_Extra]).Append("\n\n");
            sb.Append("Włączone słowa kluczowe materiału:\n");
            foreach (var k in m_Instance.shaderKeywords)
                sb.Append("  • ").Append(k).Append('\n');
            sb.Append("\nKod: material.EnableKeyword(\"_USE_RIM\");\n");
            sb.Append("shader_feature – wariant musi być użyty przez jakiś materiał,\n");
            sb.Append("inaczej nie trafi do buildu.");
            DemoHud.SetStatus("keywords", sb.ToString());
        }
    }
}
