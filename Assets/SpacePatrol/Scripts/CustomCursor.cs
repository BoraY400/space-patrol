using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

namespace SpacePatrol
{
    [DefaultExecutionOrder(1000)]
    public class CustomCursor : MonoBehaviour
    {
        [SerializeField] Texture2D normal;
        [SerializeField] Texture2D hover;
        [SerializeField] Texture2D press;
        [SerializeField] Vector2 hotspot = new Vector2(11, 8);
        [SerializeField] float size = 60;

        VisualElement layer, pointer;

        void OnEnable()
        {
            Cursor.visible = false;
            if (layer == null)
            {
                layer = UiKit.Canvas(transform, "İmleç", 1000, null);
                pointer = UiKit.Ghost(layer, "cursor");
                pointer.usageHints = UsageHints.DynamicTransform;
            }
            pointer.style.display = DisplayStyle.Flex;
        }

        void OnDisable()
        {
            Cursor.visible = true;
            if (pointer != null) pointer.style.display = DisplayStyle.None;
        }

        void OnApplicationFocus(bool focused)
        {
            if (focused && enabled) Cursor.visible = false;
        }

        void LateUpdate()
        {
            var mouse = Mouse.current;
            if (mouse == null || layer.panel == null) return;
            var state = CursorSensor.Read();
            var texture = state == CursorState.Press ? press : state == CursorState.Hover ? hover : normal;
            if (!texture) texture = normal;
            Vector2 screen = mouse.position.ReadValue();
            screen.y = Screen.height - screen.y;
            Vector2 point = RuntimePanelUtils.ScreenToPanel(layer.panel, screen) - hotspot * (size / normal.width);
            pointer.style.width = pointer.style.height = size;
            pointer.style.backgroundImage = texture;
            pointer.style.translate = new Translate(point.x, point.y);
        }
    }
}
