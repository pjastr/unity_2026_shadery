namespace Shadery
{
    public enum GraphCheckKind
    {
        Assigned,      // graf (.shadergraph) przypisany do obiektu-miejsca w scenie
        Property,      // graf ma właściwość o podanej nazwie referencyjnej i typie
        HdrColor,      // właściwość koloru ma tryb HDR
        Keyword,       // graf ma słowo kluczowe zawierające podany tekst
        Transparent,   // graf jest przezroczysty (kolejka Transparent)
        Manual,        // do sprawdzenia "na oko" – odhaczane przez ucznia
    }

    /// <summary>Jeden punkt sprawdzenia grafu ucznia.</summary>
    public class GraphCheck
    {
        public GraphCheckKind kind;
        public string name;          // Reference właściwości / fragment nazwy słowa kluczowego
        public string propertyType;  // Color, Float, Vector, Texture
        public string label;         // co sprawdzamy (po polsku)
        public string hint;          // co zrobić, gdy sprawdzenie nie przechodzi

        public static GraphCheck Assigned() => new GraphCheck
        {
            kind = GraphCheckKind.Assigned,
            label = "Graf zapisany i przypisany do obiektu „Twoj_graf_tutaj”",
            hint = "Zapisz graf (Save Asset w oknie Shader Graph), potem kliknij „Przypisz graf do obiektu”.",
        };

        public static GraphCheck Prop(string reference, string type, string label, string hint) => new GraphCheck
            { kind = GraphCheckKind.Property, name = reference, propertyType = type, label = label, hint = hint };

        public static GraphCheck Hdr(string reference, string label) => new GraphCheck
        {
            kind = GraphCheckKind.HdrColor, name = reference, label = label,
            hint = "Zaznacz właściwość w Blackboard i w Graph Inspector › Node Settings ustaw Mode = HDR.",
        };

        public static GraphCheck Keyword(string part, string label, string hint) => new GraphCheck
            { kind = GraphCheckKind.Keyword, name = part, label = label, hint = hint };

        public static GraphCheck Transparent() => new GraphCheck
        {
            kind = GraphCheckKind.Transparent, label = "Surface Type = Transparent",
            hint = "Graph Inspector › Graph Settings › Surface Type = Transparent, potem Save Asset.",
        };

        public static GraphCheck Manual(string label, string hint) => new GraphCheck
            { kind = GraphCheckKind.Manual, label = label, hint = hint };
    }

    /// <summary>Graf Shader Graph budowany w lekcji.</summary>
    public class GraphTask
    {
        public string fileName;               // proponowana nazwa pliku, np. SG_17_Kolor
        public bool lit;                       // Lit (PBR) czy Unlit Shader Graph
        public string placeholder = "Twoj_graf_tutaj";
        public GraphCheck[] checks;
    }
}
