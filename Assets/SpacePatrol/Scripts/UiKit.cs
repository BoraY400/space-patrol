using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace SpacePatrol
{
    public static class UiKit
    {
        public static VisualElement Canvas(Transform parent, string name, int order, Action<PanelSettings> setup, params string[] classes)
        {
            var panel = ScriptableObject.CreateInstance<PanelSettings>();
            panel.themeStyleSheet = Resources.Load<ThemeStyleSheet>("SpacePatrol/SpacePatrolTheme");
            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(1600, 900);
            panel.screenMatchMode = PanelScreenMatchMode.Expand;
            panel.sortingOrder = order;
            setup?.Invoke(panel);

            var holder = new GameObject(name);
            holder.SetActive(false);
            holder.transform.SetParent(parent, false);
            var document = holder.AddComponent<UIDocument>();
            document.panelSettings = panel;
            holder.SetActive(true);

            var canvas = document.rootVisualElement;
            foreach (var sheet in new[] { "SpacePatrol", "SpacePatrolCinematic", "SpacePatrolCheckpoint" })
                canvas.styleSheets.Add(Resources.Load<StyleSheet>("SpacePatrol/" + sheet));
            canvas.pickingMode = PickingMode.Ignore;
            var root = Box(canvas, "sp cinematic");
            root.pickingMode = PickingMode.Ignore;
            CursorSensor.Watch(root);
            foreach (var c in classes) root.AddToClassList(c);
            return root;
        }

        public static E Add<E>(VisualElement parent, E child, string classes) where E : VisualElement
        {
            foreach (var c in classes.Split(' ')) if (c != "") child.AddToClassList(c);
            parent.Add(child);
            return child;
        }

        public static VisualElement Box(VisualElement parent, string classes) => Add(parent, new VisualElement(), classes);

        public static VisualElement Ghost(VisualElement parent, string classes)
        {
            var box = Box(parent, classes);
            box.pickingMode = PickingMode.Ignore;
            return box;
        }

        public static Label Text(VisualElement parent, string text, string classes = "")
        {
            var l = Add(parent, new Label(text), classes);
            l.pickingMode = PickingMode.Ignore;
            l.enableRichText = false;
            return l;
        }

        public static Button Btn(VisualElement parent, string text, string classes, Action onClick)
        {
            var b = Add(parent, new Button(onClick) { text = text }, "btn " + classes);
            b.RemoveFromClassList(Button.ussClassName);
            return b;
        }

        public static Button Row(VisualElement parent, string classes, Action onClick)
        {
            var b = Btn(parent, "", classes, onClick);
            b.RemoveFromClassList("btn");
            return b;
        }

        public static ScrollView Scroll(VisualElement parent, string classes)
        {
            var s = Add(parent, new ScrollView(ScrollViewMode.Vertical), "scroll " + classes);
            s.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            return s;
        }

        public static void Card(VisualElement parent, string title, string text)
        {
            var c = Box(parent, "card");
            if (title != null) Text(c, title, "head name");
            Text(c, text);
        }
    }

    public class HeartIcon : VisualElement
    {
        static readonly Color Full = new Color(1f, 0.33f, 0.27f), Empty = new Color(0.35f, 0.45f, 0.5f);
        readonly bool full;

        public HeartIcon(bool isFull)
        {
            full = isFull;
            pickingMode = PickingMode.Ignore;
            AddToClassList("heart");
            generateVisualContent += Draw;
        }

        void Draw(MeshGenerationContext context)
        {
            float w = contentRect.width, h = contentRect.height;
            if (w <= 0 || h <= 0) return;
            Vector2 P(float x, float y) => new Vector2(x * w, y * h);
            var pen = context.painter2D;
            pen.BeginPath();
            pen.MoveTo(P(0.5f, 0.92f));
            pen.BezierCurveTo(P(0.1f, 0.62f), P(0.04f, 0.44f), P(0.04f, 0.31f));
            pen.BezierCurveTo(P(0.04f, 0.04f), P(0.4f, 0.0f), P(0.5f, 0.27f));
            pen.BezierCurveTo(P(0.6f, 0.0f), P(0.96f, 0.04f), P(0.96f, 0.31f));
            pen.BezierCurveTo(P(0.96f, 0.44f), P(0.9f, 0.62f), P(0.5f, 0.92f));
            pen.ClosePath();
            pen.fillColor = Full;
            pen.strokeColor = full ? Full : Empty;
            pen.lineWidth = 2;
            if (full) pen.Fill();
            pen.Stroke();
        }
    }
}
