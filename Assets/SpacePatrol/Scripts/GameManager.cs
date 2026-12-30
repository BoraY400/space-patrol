using System;
using System.Collections.Generic;
using UnityEngine;

namespace SpacePatrol
{
    [DefaultExecutionOrder(100)]
    public class GameManager : MonoBehaviour
    {
        [Header("Sistemler")]
        [SerializeField] ShiftManager shifts;
        [SerializeField] LifeSystem lives;
        [SerializeField] StageDirector stage;
        [SerializeField] EscortDirector escort;
        [SerializeField] InspectionDirector inspection;
        [SerializeField] TabletController tablet;

        [Header("Deneme kodu (0 = rastgele)")]
        [SerializeField] int fixedCode;

        [Header("Masadaki tuşlar")]
        [SerializeField] DeskButton approveButton;
        [SerializeField] DeskButton alarmButton;

        readonly StateMachine<GameState> machine = new StateMachine<GameState>(GameState.Menu)
            .Allow(GameState.Menu, GameState.Briefing)
            .Allow(GameState.Briefing, GameState.WaitingForNext)
            .Allow(GameState.WaitingForNext, GameState.EscortEnter, GameState.NextShift, GameState.GameOver)
            .Allow(GameState.EscortEnter, GameState.Inspection)
            .Allow(GameState.Inspection, GameState.ApprovedExit, GameState.AlienCaptured)
            .Allow(GameState.ApprovedExit, GameState.WaitingForNext)
            .Allow(GameState.AlienCaptured, GameState.WaitingForNext)
            .Allow(GameState.NextShift, GameState.Briefing, GameState.GameOver);

        readonly List<string> marks = new List<string>();
        SuspectController actor;
        DateTime met;
        float changedAt;

        public event Action<GameState, GameState> StateChanged;
        public event Action CaseChanged;
        public event Action<string> SuspectSpoke;
        public event Action<string> AlienRevealed;
        public event Action<Decision> Decided;
        public event Action<ShiftStats> ShiftFinished;

        public GameState State => machine.Current;
        public ShiftManager Shifts => shifts;
        public LifeSystem Lives => lives;
        public TabletController Tablet => tablet;
        public InspectionDirector Inspection => inspection;
        public SuspectData Suspect => shifts.Current;
        public Decision LastDecision { get; private set; }
        public ShiftStats LastStats { get; private set; }
        public int ChecksLeft { get; private set; }
        public IReadOnlyList<string> Marks => marks;
        public bool CanInspect => State == GameState.Inspection && !inspection.Busy;

        void Start()
        {
            machine.Changed += OnStateChanged;
            approveButton.Pressed += Approve;
            alarmButton.Pressed += RaiseAlarm;
            inspection.Finished += OnExamFinished;
            inspection.BusyChanged += RefreshButtons;
            lives.Restore();
            StartGame(fixedCode);
        }

        void OnDestroy()
        {
            approveButton.Pressed -= Approve;
            alarmButton.Pressed -= RaiseAlarm;
            inspection.Finished -= OnExamFinished;
            inspection.BusyChanged -= RefreshButtons;
        }

        void StartGame(int code)
        {
            if (!machine.CanGo(GameState.Briefing)) return;
            shifts.Begin(code);
            lives.Restore();
            LastDecision = null;
            ChecksLeft = GameRules.StartChecks + GameRules.ShiftGrant;
            machine.Go(GameState.Briefing);
        }

        public void BeginShift()
        {
            if (State != GameState.Briefing) return;
            LastDecision = null;
            if (machine.Go(GameState.WaitingForNext)) machine.Go(GameState.EscortEnter);
        }

        public void Continue()
        {
            if (State == GameState.WaitingForNext)
            {
                if (lives.Dead) FinishGame();
                else if (shifts.LastSuspect) machine.Go(GameState.NextShift);
                else
                {
                    shifts.NextSuspect();
                    machine.Go(GameState.EscortEnter);
                }
            }
            else if (State == GameState.NextShift)
            {
                if (shifts.LastShift) FinishGame();
                else
                {
                    shifts.NextShift();
                    ChecksLeft = Mathf.Min(GameRules.MaxChecks, ChecksLeft + GameRules.ShiftGrant);
                    machine.Go(GameState.Briefing);
                }
            }
        }

        public void RequestExam(string area)
        {
            if (!CanInspect || ChecksLeft <= 0 || Suspect.Case.Exam.Contains(area)) return;
            ChecksLeft--;
            stage.Hush();
            inspection.Run(actor, area);
            CaseChanged?.Invoke();
        }

        public void Ask(int question)
        {
            if (!CanInspect || Suspect.Case.Question >= 0) return;
            Suspect.Case.Question = question;
            CaseChanged?.Invoke();
            Say(CaseText.Answer(Suspect.Case));
        }

        public void ToggleMark(string key)
        {
            if (State != GameState.Inspection) return;
            if (!marks.Remove(key)) marks.Add(key);
            CaseChanged?.Invoke();
        }

        public void Approve() => Decide(true);
        public void RaiseAlarm() => Decide(false);

        public void SkipScene()
        {
            if (Time.unscaledTime - changedAt < 0.6f) return;
            if (State == GameState.EscortEnter || State == GameState.ApprovedExit || State == GameState.AlienCaptured) escort.Skip();
        }

        void Decide(bool admit)
        {
            if (!CanInspect) return;
            var visitor = Suspect.Case;
            string pay = null;
            if (!admit && Suspect.IsAlien)
            {
                pay = marks.Count == 0 ? "none" : !GameRules.Proof(visitor, marks, shifts.Level) ? "wrong" : ChecksLeft < GameRules.MaxChecks ? "won" : "full";
                if (pay == "won") ChecksLeft++;
            }
            LastDecision = shifts.Record(admit, pay, DateTime.Now - met);
            machine.Go(admit ? GameState.ApprovedExit : GameState.AlienCaptured);
            Decided?.Invoke(LastDecision);
        }

        void OnExamFinished(string area)
        {
            Suspect.Case.Exam.Add(area);
            CaseChanged?.Invoke();
            Say(CaseText.Reply(Suspect.Case));
        }

        void OnStateChanged(GameState last, GameState next)
        {
            changedAt = Time.unscaledTime;
            RefreshButtons();
            switch (next)
            {
                case GameState.Briefing:
                    tablet.Hide();
                    stage.SetSabotage(shifts.Jam > 0);
                    stage.ShowBay(shifts.Shift);
                    break;
                case GameState.EscortEnter:
                    marks.Clear();
                    tablet.Rest();
                    actor = stage.Spawn(Suspect, shifts.Shift);
                    escort.Enter(actor, () => machine.Go(GameState.Inspection));
                    if (shifts.Jam > 0 && shifts.Index == 0) stage.Outage(2.2f);
                    break;
                case GameState.Inspection:
                    met = DateTime.Now;
                    stage.Scan();
                    break;
                case GameState.ApprovedExit:
                    tablet.Rest();
                    stage.React(Suspect.IsAlien);
                    escort.Approve(actor, Suspect.IsAlien ? stage.EyeColor(Suspect.alienSpecies) : (Color?)null, OnSuspectGone);
                    break;
                case GameState.AlienCaptured:
                    tablet.Rest();
                    Capture();
                    break;
                case GameState.NextShift:
                    LastStats = ShiftStats.From(shifts.ShiftLog);
                    LastStats.livesGained = lives.RewardShift();
                    LastStats.livesLeft = lives.Lives;
                    tablet.Hide();
                    stage.SetSabotage(false);
                    stage.ShowBay(shifts.Shift);
                    ShiftFinished?.Invoke(LastStats);
                    break;
                case GameState.GameOver:
                    tablet.Hide();
                    stage.SetSabotage(false);
                    stage.ShowBay(shifts.Shift);
                    break;
            }
            StateChanged?.Invoke(last, next);
            CaseChanged?.Invoke();
            if (next == GameState.Inspection) Say(Lang.T.StoryLines[Suspect.storyId][Suspect.Case.Line]);
        }

        void Capture()
        {
            string line = Suspect.IsAlien ? Lang.D.Unmasked[Suspect.alienSpecies] : CaseText.Plea(Suspect.Case);
            float seconds = CaseText.Length(line);
            stage.StartAlarm();
            escort.Arrest(actor, Suspect.IsAlien ? stage.EyeColor(Suspect.alienSpecies) : (Color?)null, seconds, () =>
            {
                stage.Speak(actor, seconds, Suspect.IsAlien);
                if (Suspect.IsAlien) AlienRevealed?.Invoke(line);
                else SuspectSpoke?.Invoke(line);
            }, OnSuspectGone);
        }

        void OnSuspectGone()
        {
            stage.StopAlarm();
            stage.SetSabotage(shifts.Jam > 0);
            stage.Clear();
            actor = null;
            if (!LastDecision.Correct) lives.Lose();
            machine.Go(GameState.WaitingForNext);
        }

        void FinishGame() => machine.Go(GameState.GameOver);

        void Say(string line)
        {
            stage.Speak(actor, CaseText.Length(line), false);
            SuspectSpoke?.Invoke(line);
        }

        void RefreshButtons()
        {
            approveButton.Interactable = alarmButton.Interactable = CanInspect;
        }
    }
}
