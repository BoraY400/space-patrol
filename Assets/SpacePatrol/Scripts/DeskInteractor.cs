using UnityEngine;
using UnityEngine.InputSystem;

namespace SpacePatrol
{
    public class DeskInteractor : MonoBehaviour
    {
        [SerializeField] GameManager game;
        [SerializeField] Camera view;
        [SerializeField] HudUI hud;
        [SerializeField] TabletController tablet;
        [SerializeField] DeskButton[] buttons;

        void Update()
        {
            var mouse = Mouse.current;
            CursorSensor.OverWorldItem = false;
            if (mouse == null || Time.timeScale == 0 || SceneLoader.Loading) return;
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.tabKey.wasPressedThisFrame && game.CanInspect) tablet.Toggle();

            Vector2 position = mouse.position.ReadValue();
            bool click = mouse.leftButton.wasPressedThisFrame;
            Ray ray = view.ScreenPointToRay(position);
            bool blocked = hud.Covers(position) || (tablet.Raised && tablet.Trace(ray, out _, 0.024f));
            foreach (var button in buttons)
            {
                button.Hovered = !blocked && button.Interactable && button.Hit(ray);
                if (button.Hovered) CursorSensor.OverWorldItem = true;
                if (click && button.Hovered)
                {
                    button.Press();
                    return;
                }
            }
            bool overTablet = !blocked && game.CanInspect && !tablet.Raised && tablet.Trace(ray, out _, 0.024f);
            if (overTablet) CursorSensor.OverWorldItem = true;
            if (!click || blocked) return;
            if (!game.CanInspect) game.SkipScene();
            else if (overTablet) tablet.Raise();
        }
    }
}
