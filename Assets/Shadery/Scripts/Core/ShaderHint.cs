using UnityEngine;

namespace Shadery
{
    /// <summary>
    /// Podpowiedź przypięta do obiektu. W oknie Scene (także bez trybu Play) nad obiektem
    /// wyświetla się etykieta z tytułem i bieżącymi wartościami wybranych właściwości materiału;
    /// Inspektor tego komponentu pokazuje podpowiedź i suwaki tych właściwości.
    /// </summary>
    [DisallowMultipleComponent]
    public class ShaderHint : MonoBehaviour
    {
        public string title = "";
        [TextArea(2, 6)] public string hint = "";
        [Tooltip("Nazwy właściwości shadera (np. _Shininess) pokazywane na etykiecie i w Inspektorze")]
        public string[] properties = new string[0];
        public Vector3 labelOffset = new Vector3(0f, 1.1f, 0f);
        [Tooltip("Etykieta w oknie Scene")]
        public bool showLabel = true;
    }
}
