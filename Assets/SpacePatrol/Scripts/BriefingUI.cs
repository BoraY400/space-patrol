using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using static SpacePatrol.UiKit;

namespace SpacePatrol
{
    public class BriefingUI : MonoBehaviour
    {
        [SerializeField] GameManager game;

        VisualElement root;

        static GameTexts T => Lang.T;

        void Awake() => root = Canvas(transform, "Brifing", 5, null, "menu");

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
            if (game.State == GameState.Briefing) DrawBrief(Page(out var side), side);
        }

        VisualElement Page(out VisualElement side)
        {
            Ghost(root, "gap");
            var page = Ghost(root, "page");
            side = Box(page, "side");
            return Box(page, "main");
        }

        void DrawBrief(VisualElement main, VisualElement side)
        {
            int level = game.Shifts.Level;
            Text(side, $"{T.Shift} {level}/{GameRules.Shifts}", "head headline");
            Text(side, T.Sites[level - 1] + ".", "text");
            Text(side, string.Format(level > 1 ? T.ChecksAdded : T.ChecksStart, game.ChecksLeft), "strong text");
            if (game.Shifts.Jam > 0) Text(side, string.Format(Lang.D.JamNote, game.Shifts.Jam), "warning");
            Btn(side, T.Begin, "yes big", game.BeginShift);

            var species = GameRules.AllSpecies.First(x => x.Shift == level);
            string Names(IEnumerable<string> ids, Dictionary<string, string> by) => string.Join(", ", ids.Select(k => by[k]));
            Card(main, $"{T.NewSpecies}: {T.Species[species.Id][0]}", $"{T.Species[species.Id][1]} {T.May} {CaseText.Of(species.Signs, level)}. {T.Tell} {CaseText.Of(species.Tell)}.");
            Card(main, T.NewChecks, Names(GameRules.Checks.Where(c => !c.Manual && c.Shift == level).Select(c => c.Id), T.Check));
            Card(main, T.NewArea, Names(GameRules.Checks.Where(c => c.Manual && c.Shift == level).Select(c => c.Id), T.Check));
            Card(main, T.NewStories, Names(GameRules.Stories.Where(s => s.Shift == level && s.Id != "none").Select(s => s.Id), T.Story));
            Card(main, T.NewExcuse, Names(GameRules.Excuses.Where(e => e.Shift == level).Select(e => e.Id), T.Excuse));
        }
    }
}
