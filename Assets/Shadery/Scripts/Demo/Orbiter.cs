using UnityEngine;

namespace Shadery
{
    /// <summary>Tryb Play: ruch po okręgu wokół punktu (światła, kula sterująca). LPM – zatrzymaj / wznów.</summary>
    public class Orbiter : DemoActionBase
    {
        public Vector3 center;
        public float radius = 3f;
        public float degreesPerSecond = 40f;
        public float bobAmplitude;
        public bool moving = true;

        float m_Angle;
        float m_Height;

        void Start()
        {
            Vector3 d = transform.position - center;
            m_Angle = Mathf.Atan2(d.z, d.x) * Mathf.Rad2Deg;
            m_Height = transform.position.y;
        }

        public override void OnSecondaryAction() => moving = !moving;

        void Update()
        {
            if (!moving) return;
            m_Angle += degreesPerSecond * Time.deltaTime;
            float a = m_Angle * Mathf.Deg2Rad;
            float y = m_Height + Mathf.Sin(Time.time * 1.7f) * bobAmplitude;
            transform.position = center + new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius) + Vector3.up * (y - center.y);
        }
    }
}
