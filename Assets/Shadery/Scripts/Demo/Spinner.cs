using UnityEngine;

namespace Shadery
{
    /// <summary>Tryb Play: obrót obiektu (LPM – zatrzymaj / wznów).</summary>
    public class Spinner : DemoActionBase
    {
        public Vector3 axis = Vector3.up;
        public float degreesPerSecond = 30f;
        public Space space = Space.World;
        public bool spinning = true;

        public override void OnSecondaryAction() => spinning = !spinning;

        void Update()
        {
            if (spinning)
                transform.Rotate(axis, degreesPerSecond * Time.deltaTime, space);
        }
    }
}
