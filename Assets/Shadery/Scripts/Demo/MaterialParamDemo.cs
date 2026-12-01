using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Shadery
{
    /// <summary>
    /// Tryb Play: właściwości materiału sterowane klawiaturą (A / D – wybór, W / S – wartość),
    /// Spacja – automatyczna animacja jednej właściwości.
    /// Na starcie materiały obiektów są kopiowane (instancje) – zmiany w Play nie trafiają do plików materiałów.
    /// W trybie edycji te same właściwości zmienia się w Inspektorze materiału.
    /// </summary>
    public class MaterialParamDemo : DemoActionBase
    {
        [Serializable]
        public class Param
        {
            public string label;
            public string property;
            public float min;
            public float max = 1f;
            public float step = 0.05f;
            public string format = "0.00";
            [Tooltip("Właściwość wyliczeniowa [Enum] – nazwy kolejnych wartości 0, 1, 2…")]
            public string[] options;
        }

        [Tooltip("Renderery, których materiały są zmieniane")]
        public Renderer[] targets;
        public Param[] parameters;

        [Header("Animacja (Spacja)")]
        public string animatedProperty = "";
        public float animMin;
        public float animMax = 1f;
        public float animPeriod = 4f;
        public bool animate;

        [TextArea(2, 8)] public string statusNote = "";

        readonly Dictionary<Material, Material> m_Instances = new Dictionary<Material, Material>();
        readonly List<Material> m_InstanceList = new List<Material>();
        ParamPanel m_Panel;
        float m_AnimTime;

        void Start()
        {
            foreach (var r in targets)
            {
                if (r == null) continue;
                var mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    if (mats[i] == null) continue;
                    if (!m_Instances.TryGetValue(mats[i], out var inst))
                    {
                        inst = new Material(mats[i]) { name = mats[i].name + " (Play)" };
                        m_Instances.Add(mats[i], inst);
                        m_InstanceList.Add(inst);
                    }
                    mats[i] = inst;
                }
                r.sharedMaterials = mats;
            }

            m_Panel = new ParamPanel();
            if (parameters != null)
            {
                foreach (var p in parameters)
                {
                    var pp = p;
                    if (pp.options != null && pp.options.Length > 0)
                        m_Panel.AddOptions(pp.label, () => Mathf.RoundToInt(Get(pp.property)), v => Set(pp.property, v), pp.options);
                    else
                        m_Panel.Add(pp.label, () => Get(pp.property), v => Set(pp.property, v), pp.step, pp.min, pp.max,
                            v => v.ToString(string.IsNullOrEmpty(pp.format) ? "0.00" : pp.format));
                }
            }
        }

        void OnDestroy()
        {
            foreach (var m in m_InstanceList)
                if (m != null) Destroy(m);
        }

        /// <summary>Właściwość float albo składowa koloru: "_BaseColor.a" (r, g, b, a).</summary>
        public float Get(string property)
        {
            int channel = SplitChannel(ref property);
            foreach (var m in m_InstanceList)
                if (m.HasProperty(property))
                    return channel < 0 ? m.GetFloat(property) : m.GetColor(property)[channel];
            return 0f;
        }

        public void Set(string property, float value)
        {
            int channel = SplitChannel(ref property);
            foreach (var m in m_InstanceList)
            {
                if (!m.HasProperty(property)) continue;
                if (channel < 0)
                {
                    m.SetFloat(property, value);
                }
                else
                {
                    Color c = m.GetColor(property);
                    c[channel] = value;
                    m.SetColor(property, c);
                }
            }
        }

        static int SplitChannel(ref string property)
        {
            int dot = property.LastIndexOf('.');
            if (dot < 0 || dot != property.Length - 2) return -1;
            int channel = "rgba".IndexOf(property[dot + 1]);
            if (channel >= 0) property = property.Substring(0, dot);
            return channel;
        }

        public override void OnMainAction()
        {
            if (string.IsNullOrEmpty(animatedProperty)) return;
            animate = !animate;
            DemoHud.Log((animate ? "animacja włączona: " : "animacja zatrzymana: ") + animatedProperty);
        }

        void Update()
        {
            if (m_Panel == null) return;
            m_Panel.Update();

            if (animate && !string.IsNullOrEmpty(animatedProperty))
            {
                m_AnimTime += Time.deltaTime;
                float k = 0.5f - 0.5f * Mathf.Cos(m_AnimTime / Mathf.Max(0.1f, animPeriod) * 2f * Mathf.PI);
                Set(animatedProperty, Mathf.Lerp(animMin, animMax, k));
            }

            var sb = new StringBuilder();
            if (!string.IsNullOrEmpty(statusNote))
                sb.Append(statusNote).Append("\n\n");
            if (m_Panel.Count > 0)
                sb.Append(m_Panel.Describe());
            if (!string.IsNullOrEmpty(animatedProperty))
                sb.Append("\n<b>Spacja</b> – animacja ").Append(animatedProperty).Append(": ").Append(animate ? "wł." : "wył.");
            DemoHud.SetStatus("params", sb.ToString());
        }
    }
}
