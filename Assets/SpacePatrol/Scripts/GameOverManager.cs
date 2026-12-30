using UnityEngine;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;
using static SpacePatrol.UiKit;

namespace SpacePatrol
{
    public class GameOverManager : MonoBehaviour
    {
        [SerializeField] GameManager game;

        VisualElement root;
        bool open, leaving;

        static CheckpointTexts C => Lang.C;

        void Awake() => root = Canvas(transform, "Oyun Sonu", 8, null, "game-over");

        void OnEnable()
        {
            Lang.Changed += Draw;
            game.StateChanged += OnState;
        }

        void OnDisable()
        {
            Lang.Changed -= Draw;
            game.StateChanged -= OnState;
            if (open) Time.timeScale = 1;
        }

        void OnState(GameState last, GameState next)
        {
            if (next == GameState.GameOver) Open();
        }

        void Open()
        {
            if (open) return;
            open = true;
            Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.None;
            Draw();
        }

        public void Restart() => Leave(SceneLoader.Game);
        public void MainMenu() => Leave(SceneLoader.Menu);

        void Leave(string scene)
        {
            if (!open || leaving) return;
            leaving = true;
            SceneLoader.Load(scene);
        }

        void Draw()
        {
            root.Clear();
            if (!open) return;
            bool lost = game.Lives.Dead;
            root.EnableInClassList("lost", lost);
            var totals = ShiftStats.From(game.Shifts.Log);
            totals.livesLeft = game.Lives.Lives;
            var panel = Box(Box(root, "centre blocker"), "panel");
            Text(panel, lost ? C.GameOver : C.Victory, "title over-title");
            Text(panel, lost ? C.LostText : C.WonText, "text");
            ShiftSummaryUI.Stats(panel, totals, game.Lives.MaxLives, false);
            var row = Box(panel, "over-buttons");
            Btn(row, C.Restart, "yes big", Restart);
            Btn(row, C.MainMenu, "big", MainMenu);
        }
    }
}
