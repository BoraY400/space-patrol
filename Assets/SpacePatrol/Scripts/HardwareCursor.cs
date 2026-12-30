using UnityEngine;

namespace SpacePatrol
{
    public class HardwareCursor : MonoBehaviour
    {
        [SerializeField] Texture2D normal;
        [SerializeField] Texture2D hover;
        [SerializeField] Texture2D press;
        [SerializeField] Vector2 hotspot = new Vector2(4, 3);
        [SerializeField] CursorMode mode = CursorMode.Auto;

        CursorState shown;

        void OnEnable()
        {
            Cursor.visible = true;
            Apply(CursorState.Normal);
        }

        void Update()
        {
            var state = CursorSensor.Read();
            if (state != shown) Apply(state);
        }

        void OnApplicationFocus(bool focused)
        {
            if (focused && enabled) Apply(shown);
        }

        void Apply(CursorState state)
        {
            shown = state;
            var texture = state == CursorState.Press ? press : state == CursorState.Hover ? hover : normal;
            Cursor.SetCursor(texture ? texture : normal, hotspot, mode);
        }
    }
}
