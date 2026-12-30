using System;
using UnityEngine;
using UnityEngine.UIElements;
using static SpacePatrol.UiKit;

namespace SpacePatrol
{
    public class MainMenuController : MonoBehaviour
    {
        enum Page { Home, HowTo, Settings }

        VisualElement root;
        Page page;

        static CheckpointTexts C => Lang.C;

        void Awake()
        {
            GameSession.Clear();
            Lang.Load();
            root = Canvas(transform, "Ana Menü", 5, null, "main-menu");
        }

        void OnEnable() => Lang.Changed += Draw;
        void OnDisable() => Lang.Changed -= Draw;
        void Start() => Draw();

        public void Play() => SceneLoader.Load(SceneLoader.Game);

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        void Open(Page next)
        {
            page = next;
            Draw();
        }

        void Draw()
        {
            root.Clear();
            var column = Box(root, "menu-column");
            Text(column, "SPACE PATROL", "title menu-title");
            Text(column, Lang.T.Pitch, "menu-pitch");
            if (page == Page.Home) DrawHome(column);
            if (page == Page.HowTo) DrawHowTo(column);
            if (page == Page.Settings) DrawSettings(column);
        }

        void DrawHome(VisualElement column)
        {
            Btn(column, C.Play, "yes menu-button", Play);
            Btn(column, C.HowTo, "menu-button", () => Open(Page.HowTo));
            Btn(column, C.Settings, "menu-button", () => Open(Page.Settings));
            Btn(column, C.Quit, "menu-button", Quit);
        }

        void DrawHowTo(VisualElement column)
        {
            foreach (var step in C.Steps) Card(column, step[0], step[1]);
            Btn(column, C.Back, "menu-button", () => Open(Page.Home));
        }

        void DrawSettings(VisualElement column)
        {
            var volume = Option(column, C.Volume);
            int level = Mathf.RoundToInt(GameSession.Volume * 10);
            Btn(volume, "−", "step", () => SetVolume(level - 1));
            var bar = Box(volume, "volume");
            for (int i = 1; i <= 10; i++) Box(bar, i <= level ? "cell on" : "cell");
            Btn(volume, "+", "step", () => SetVolume(level + 1));

            Switch(column, C.FullScreen, GameSession.FullScreen ? C.On : C.Off, () => GameSession.FullScreen = !GameSession.FullScreen);
            var language = Option(column, C.Language);
            Btn(language, Lang.Turkish ? "Türkçe" : "English", "choice", Lang.Switch);
            Btn(column, C.Back, "menu-button", () => Open(Page.Home));
        }

        void SetVolume(int level)
        {
            GameSession.Volume = level / 10f;
            Draw();
        }

        void Switch(VisualElement column, string label, string value, Action change)
        {
            Btn(Option(column, label), value, "choice", () =>
            {
                change();
                Draw();
            });
        }

        static VisualElement Option(VisualElement column, string label)
        {
            var row = Box(column, "option");
            Text(row, label, "head");
            Box(row, "grow");
            return row;
        }
    }
}
