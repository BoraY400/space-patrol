using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using static SpacePatrol.UiKit;

namespace SpacePatrol
{
    public class ShiftSummaryUI : MonoBehaviour
    {
        [SerializeField] GameManager game;

        VisualElement root;

        static GameTexts T => Lang.T;
        static CheckpointTexts C => Lang.C;

        void Awake() => root = Canvas(transform, "Özet Paneli", 6, null, "summary");

        void OnEnable()
        {
            Lang.Changed += Draw;
            game.StateChanged += OnState;
        }

        void OnDisable()
        {
            Lang.Changed -= Draw;
            game.StateChanged -= OnState;
        }

        void OnState(GameState last, GameState next) => Draw();

        void Draw()
        {
            root.Clear();
            if (game.State == GameState.NextShift) DrawShift();
        }

        void DrawShift()
        {
            var panel = Box(Ghost(root, "centre"), "panel");
            Text(panel, string.Format(C.Summary, game.Shifts.Level), "head headline");
            Stats(panel, game.LastStats, game.Lives.MaxLives, true);
            News(panel);
            Btn(panel, game.Shifts.LastShift ? C.Results : C.NextShift, "yes big", game.Continue);
        }

        public static void Stats(VisualElement panel, ShiftStats stats, int maxLives, bool withGain)
        {
            var grid = Box(panel, "stats");
            Stat(grid, stats.inspected, C.Inspected, "");
            Stat(grid, stats.aliensCaught, C.Caught, "good");
            Stat(grid, stats.aliensEscaped, C.Escaped, stats.aliensEscaped > 0 ? "bad" : "");
            Stat(grid, stats.humansAccused, C.Accused, stats.humansAccused > 0 ? "bad" : "");
            var lives = Box(panel, "life-line");
            Text(lives, C.Left, "head");
            for (int i = 0; i < maxLives; i++) lives.Add(new HeartIcon(i < stats.livesLeft));
            if (withGain) Text(lives, $"{C.Gained}: +{stats.livesGained}", stats.livesGained > 0 ? "strong gain" : "strong");
        }

        static void Stat(VisualElement grid, int value, string label, string tone)
        {
            var box = Box(grid, "stat");
            Text(box, value.ToString(), "title number " + tone);
            Text(box, label);
        }

        void News(VisualElement panel)
        {
            var paper = Box(panel, "news");
            Text(paper, Lang.D.NewsTitle, "head name");
            var log = game.Shifts.ShiftLog.ToList();
            foreach (var x in log.Where(x => !x.Correct))
                Text(paper, string.Format(x.Admitted ? Lang.D.Admitted[x.Suspect.alienSpecies] : Lang.D.Refused[x.Suspect.storyId], x.Suspect.fullName), x.Admitted ? "bad" : "sad");
            int caught = log.Count(x => x.Correct && !x.Admitted);
            if (caught > 0) Text(paper, string.Format(Lang.D.NewsUnmasked, caught), "good");
            else if (log.All(x => x.Correct)) Text(paper, Lang.D.NewsCalm);
        }
    }
}
