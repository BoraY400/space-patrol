using UnityEngine;
using UnityEngine.UIElements;

namespace SpacePatrol
{
    public class PersonView : VisualElement
    {
        static readonly string[] Skin = { "#f3cfb3", "#e2ac84", "#c58a5e", "#8f5d3d", "#6b432c" };
        static readonly string[] Shade = { "#dcb091", "#c98f67", "#a66f47", "#724730", "#50301e" };
        static readonly string[] Hair = { "#2a1c18", "#5b3420", "#a8662f", "#d9b36a", "#8c8f94" };
        static readonly string[] Suit = { "#e8eef0", "#ffb04d", "#7fb7c9", "#c6b4f5" };
        static readonly string[] Eyes = { "#4f8f6b", "#4a6fa5", "#6b4a2c", "#7a6a3a" };

        public PersonView(Visitor v)
        {
            pickingMode = PickingMode.Ignore;
            AddToClassList("person");

            int Index(int look, int count) => Mathf.Min((int)(v.Look[look] * count), count - 1);
            int tone = Index(0, Skin.Length), style = Index(3, 4);
            string skin = Skin[tone], shade = Shade[tone], hair = Hair[Index(1, Hair.Length)];

            if (style == 1 || style == 2) Layer("hair_back_" + style, hair);
            Layer("suit", Suit[Index(2, Suit.Length)]);
            Layer("suit_detail");
            Layer("neck", shade);
            Layer("collar");
            Layer("head", skin);
            Layer("head_shade", shade);
            if (v.Cond["skin"] != "ok") Layer("mark_" + v.Cond["skin"]);
            Layer("eye_white");
            Layer("iris", Eyes[Index(4, Eyes.Length)]);
            Layer("pupil_" + v.Cond["pupils"]);
            Layer("lids", shade);
            Layer("brows", hair);
            Layer("mouth_" + (v.Look[5] > .5 ? 1 : 0));
            Layer("hair_top_" + style, hair);
        }

        void Layer(string image, string color = null)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.AddToClassList("layer");
            e.style.backgroundImage = Art.Load(image);
            if (color != null && ColorUtility.TryParseHtmlString(color, out var c)) e.style.unityBackgroundImageTintColor = c;
            Add(e);
        }
    }

    public static class Art
    {
        public static Texture2D Load(string name)
        {
            var t = Resources.Load<Texture2D>("SpacePatrol/Art/" + name);
            if (t == null) Debug.LogError("Space Patrol görseli bulunamadı: " + name);
            return t;
        }
    }
}
