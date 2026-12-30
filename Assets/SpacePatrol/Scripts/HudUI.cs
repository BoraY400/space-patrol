using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using static SpacePatrol.UiKit;

namespace SpacePatrol
{
    public class HudUI : MonoBehaviour
    {
        [SerializeField] GameManager game;
        [SerializeField] Camera view;
        [SerializeField] DeskButton approveButton;
        [SerializeField] DeskButton alarmButton;

        VisualElement root, header, speech, lens, monster, verdict, curtain;
        Label approveLabel, alarmLabel, tabletLabel, skipLabel;
        IVisualElementScheduledItem quiet;
        string lensArea;

        static GameTexts T => Lang.T;
        static CheckpointTexts C => Lang.C;

        void Awake()
        {
            Lang.Load();
            root = Canvas(transform, "Ekran Üstü", 10, null, "hud");
            speech = Ghost(root, "speech off");
            approveLabel = Text(root, "", "head tag approve");
            alarmLabel = Text(root, "", "head tag alarm");
            tabletLabel = Text(root, "", "head tag tablet-tag");
            skipLabel = Text(root, "", "skip");
            lens = Ghost(root, "lens off");
            monster = Ghost(root, "monster off");
            verdict = Box(root, "side-verdict verdict off");
            header = Box(root, "header");
            curtain = Ghost(root, "curtain");
        }

        void OnEnable()
        {
            Lang.Changed += Redraw;
            game.StateChanged += OnState;
            game.CaseChanged += DrawHeader;
            game.SuspectSpoke += OnSpeech;
            game.AlienRevealed += OnReveal;
            game.Lives.Changed += OnLives;
            game.Inspection.Started += ShowLens;
            game.Inspection.BusyChanged += OnBusy;
            game.Tablet.RaisedChanged += OnTablet;
        }

        void OnDisable()
        {
            Lang.Changed -= Redraw;
            game.StateChanged -= OnState;
            game.CaseChanged -= DrawHeader;
            game.SuspectSpoke -= OnSpeech;
            game.AlienRevealed -= OnReveal;
            game.Lives.Changed -= OnLives;
            game.Inspection.Started -= ShowLens;
            game.Inspection.BusyChanged -= OnBusy;
            game.Tablet.RaisedChanged -= OnTablet;
        }

        public bool Covers(Vector2 screen)
        {
            screen.y = Screen.height - screen.y;
            return root.panel != null && root.panel.Pick(RuntimePanelUtils.ScreenToPanel(root.panel, screen)) != null;
        }

        static void Toggle(VisualElement item, bool visible) => item.EnableInClassList("off", !visible);

        void OnLives(int lives, int max) => DrawHeader();
        void OnBusy() => Toggle(game.Inspection.Busy ? speech : lens, false);
        void OnTablet(bool raised) => root.EnableInClassList("with-tablet", raised);

        void Redraw()
        {
            DrawHeader();
            Toggle(speech, false);
            Toggle(monster, false);
            if (!lens.ClassListContains("off")) ShowLens(lensArea);
            if (game.State == GameState.WaitingForNext && game.LastDecision != null) DrawVerdict();
        }

        void DrawHeader()
        {
            header.Clear();
            Text(header, "Space Patrol", "title name");
            var state = game.State;
            bool gate = state >= GameState.WaitingForNext && state <= GameState.AlienCaptured;
            if (gate) Text(header, $"{T.Shift} {game.Shifts.Level} · {T.Visitor} {game.Shifts.Index + 1}/{GameRules.PerShift}", "where");
            Box(header, "grow");
            if (state != GameState.Menu && state != GameState.GameOver)
            {
                if (game.Shifts.Jam > 0 && state != GameState.NextShift) Text(header, Lang.D.SabotageTag, "head sabotage");
                Text(header, C.Lives, "lamp-text");
                for (int i = 0; i < game.Lives.MaxLives; i++) header.Add(new HeartIcon(i < game.Lives.Lives));
            }
            Btn(header, T.OtherLanguage, "", Lang.Switch);
            approveLabel.text = C.Approve;
            alarmLabel.text = C.Alarm;
            tabletLabel.text = C.TabletHint;
            skipLabel.text = C.Click;
        }

        void OnState(GameState last, GameState next)
        {
            bool wasBay = last == GameState.Menu || last == GameState.Briefing || last >= GameState.NextShift;
            bool isBay = next == GameState.Menu || next == GameState.Briefing || next >= GameState.NextShift;
            if (wasBay != isBay || (isBay && last != next)) Blink();
            Toggle(speech, false);
            Toggle(monster, false);
            Toggle(lens, false);
            Toggle(verdict, next == GameState.WaitingForNext && game.LastDecision != null);
            if (next == GameState.WaitingForNext && game.LastDecision != null) DrawVerdict();
            Toggle(skipLabel, next == GameState.EscortEnter || next == GameState.ApprovedExit || next == GameState.AlienCaptured);
        }

        void Blink()
        {
            curtain.RemoveFromClassList("fading");
            curtain.AddToClassList("closed");
            curtain.schedule.Execute(() =>
            {
                curtain.AddToClassList("fading");
                curtain.RemoveFromClassList("closed");
            }).StartingIn(140);
        }

        void OnSpeech(string line)
        {
            speech.Clear();
            Text(speech, game.Suspect.fullName, "head who");
            Text(speech, line);
            Toggle(speech, true);
            quiet?.Pause();
            quiet = speech.schedule.Execute(() => Toggle(speech, false)).StartingIn((long)((CaseText.Length(line) + 3.5f) * 1000));
        }

        void OnReveal(string line)
        {
            monster.Clear();
            Text(monster, T.Species[game.Suspect.alienSpecies][0], "title");
            Text(monster, line, "strong");
            Toggle(monster, true);
        }

        void ShowLens(string area)
        {
            lensArea = area;
            var cond = game.Suspect.Case.Cond[area];
            lens.Clear();
            Text(lens, C.Exams[area], "head caption");
            Ghost(lens, "photo").style.backgroundImage = Art.Load($"exam_{area}_{cond}");
            Text(lens, $"{T.ExamTitle[area]}: {CaseText.Word(area, cond)}", "strong");
            Toggle(lens, true);
        }

        void DrawVerdict()
        {
            var decision = game.LastDecision;
            var v = decision.Suspect.Case;
            verdict.Clear();
            Text(verdict, decision.Correct ? T.Right : T.Wrong, "title stamp " + (decision.Correct ? "good" : "bad"));
            Text(verdict, v.Alien != null ? string.Format(T.WasAlien, T.Species[v.Alien][0]) : T.WasHuman, "strong");
            Text(verdict, CaseText.Why(v, decision.Shift + 1));
            if (!decision.Correct) Text(verdict, C.LostLife, "strong lost");
            if (decision.Pay != null) Text(verdict, CaseText.Pay(decision.Pay), "strong pay");
            bool end = game.Lives.Dead || game.Shifts.LastSuspect;
            Btn(verdict, game.Lives.Dead ? C.Results : end ? T.EndShift : T.Next, (decision.Correct ? "yes" : "no") + " big", game.Continue);
        }

        void Update()
        {
            bool desk = game.State >= GameState.WaitingForNext && game.State <= GameState.AlienCaptured && !game.Inspection.Busy;
            Pin(approveLabel, approveButton.LabelPosition, desk);
            Pin(alarmLabel, alarmButton.LabelPosition, desk);
            Pin(tabletLabel, game.Tablet.Centre, desk && game.CanInspect && !game.Tablet.Raised);
            approveLabel.EnableInClassList("hover", approveButton.Hovered);
            alarmLabel.EnableInClassList("hover", alarmButton.Hovered);
            root.EnableInClassList("idle-buttons", !game.CanInspect);
        }

        void Pin(Label label, Vector3 world, bool visible)
        {
            Toggle(label, visible);
            if (!visible || root.panel == null) return;
            Vector3 p = view.WorldToViewportPoint(world);
            label.style.left = p.x * root.layout.width;
            label.style.top = (1 - p.y) * root.layout.height;
        }
    }
}
