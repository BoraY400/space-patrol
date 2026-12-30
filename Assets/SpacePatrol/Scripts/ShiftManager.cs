using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpacePatrol
{
    public class Decision
    {
        public SuspectData Suspect;
        public int Shift, Index;
        public bool Admitted, Correct;
        public string Pay;
        public TimeSpan Time;
        public bool Proved => Pay == "won" || Pay == "full";
    }

    [Serializable]
    public class ShiftStats
    {
        public int inspected, aliensCaught, aliensEscaped, humansAccused, livesGained, livesLeft;

        public static ShiftStats From(IEnumerable<Decision> decisions)
        {
            var list = decisions.ToList();
            return new ShiftStats
            {
                inspected = list.Count,
                aliensCaught = list.Count(d => d.Correct && !d.Admitted),
                aliensEscaped = list.Count(d => !d.Correct && d.Admitted),
                humansAccused = list.Count(d => !d.Correct && !d.Admitted)
            };
        }
    }

    public class ShiftManager : MonoBehaviour
    {
        Visitor[][] game;
        readonly List<Decision> log = new List<Decision>();
        DateTime started, ended;

        public int Code { get; private set; }
        public int Shift { get; private set; }
        public int Index { get; private set; }
        public int Jam { get; private set; }
        public int Level => Shift + 1;
        public bool LastSuspect => Index >= GameRules.PerShift - 1;
        public bool LastShift => Shift >= GameRules.Shifts - 1;
        public SuspectData Current { get; private set; }
        public IReadOnlyList<Decision> Log => log;
        public IEnumerable<Decision> ShiftLog => log.Where(d => d.Shift == Shift);
        public TimeSpan Duration => ended - started;
        public DateTime Started => started;

        public void Begin(int code)
        {
            Code = code < 1000 || code > 9999 ? NewCode() : code;
            game = GameRules.MakeGame(Code);
            log.Clear();
            Shift = Index = Jam = 0;
            started = ended = DateTime.Now;
            Load();
        }

        public static int NewCode() => UnityEngine.Random.Range(1000, 10000);

        public void NextSuspect()
        {
            Index++;
            Load();
        }

        public void NextShift()
        {
            Jam = Mathf.Min(Drama.MaxJam, ShiftStats.From(ShiftLog).aliensEscaped);
            Shift++;
            Index = 0;
            Drama.PrepareJam(game[Shift], Level, Jam, Code);
            Load();
        }

        public Decision Record(bool admitted, string pay, TimeSpan time)
        {
            var decision = new Decision
            {
                Suspect = Current, Shift = Shift, Index = Index, Admitted = admitted,
                Correct = admitted != Current.IsAlien, Pay = pay, Time = time
            };
            log.Add(decision);
            ended = DateTime.Now;
            return decision;
        }

        void Load() => Current = SuspectData.Create(game[Shift][Index], Level, Code + Shift * GameRules.PerShift + Index);
    }
}
