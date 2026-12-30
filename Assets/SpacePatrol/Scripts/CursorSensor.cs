using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace SpacePatrol
{
    public enum CursorState { Normal, Hover, Press }

    public static class CursorSensor
    {
        static readonly List<VisualElement> roots = new List<VisualElement>();
        static CursorState state;
        static int frame = -1;

        public static bool OverWorldItem { get; set; }

        public static void Watch(VisualElement root) => roots.Add(root);

        public static void Clear()
        {
            OverWorldItem = false;
            frame = -1;
        }

        public static CursorState Read()
        {
            if (frame == Time.frameCount) return state;
            frame = Time.frameCount;
            var mouse = Mouse.current;
            if (mouse == null) return state = CursorState.Normal;
            if (mouse.leftButton.isPressed) return state = CursorState.Press;
            return state = OverWorldItem || OverButton(mouse.position.ReadValue()) ? CursorState.Hover : CursorState.Normal;
        }

        static bool OverButton(Vector2 screen)
        {
            screen.y = Screen.height - screen.y;
            roots.RemoveAll(r => r.panel == null);
            foreach (var root in roots)
            {
                Vector2 point = RuntimePanelUtils.ScreenToPanel(root.panel, screen);
                if (float.IsNaN(point.x) || float.IsNaN(point.y)) continue;
                for (var item = root.panel.Pick(point); item != null; item = item.parent)
                    if (item is Button || item is TextField) return item.enabledInHierarchy;
            }
            return false;
        }
    }
}
