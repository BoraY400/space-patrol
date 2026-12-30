using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

namespace SpacePatrol
{
    public static class Lang
    {
        const string Key = "SpacePatrol.Turkish";

        public static event Action Changed;
        public static bool Turkish { get; private set; }
        public static GameTexts T { get; private set; }
        public static DramaTexts D { get; private set; }
        public static CheckpointTexts C { get; private set; }

        public static void Load() => Use(PlayerPrefs.GetInt(Key, Application.systemLanguage == SystemLanguage.Turkish ? 1 : 0) == 1);

        public static void Switch()
        {
            Use(!Turkish);
            PlayerPrefs.SetInt(Key, Turkish ? 1 : 0);
            Changed?.Invoke();
        }

        static void Use(bool turkish)
        {
            Turkish = turkish;
            T = GameTexts.Get(turkish);
            D = DramaTexts.Get(turkish);
            C = CheckpointTexts.Get(turkish);
        }
    }

    public static class CaseText
    {
        static readonly Dictionary<string, string> Unit = new Dictionary<string, string>
            { { "temp", "°C" }, { "pulse", "bpm" }, { "rad", "mSv" }, { "magnet", "µT" }, { "bone", "%" }, { "breath", "/min" }, { "nerve", "ms" } };
        static readonly Dictionary<string, string> Range = new Dictionary<string, string>
            { { "temp", "36.0–37.5" }, { "pulse", "60–100" }, { "rad", "0–50" }, { "magnet", "0–5" }, { "bone", "90–110" }, { "breath", "12–20" }, { "nerve", "180–300" } };

        static GameTexts T => Lang.T;
        static DramaTexts D => Lang.D;

        public static float Length(string line) => 0.6f + line.Length * 0.052f;
        public static string Normal(string key) => Range.TryGetValue(key, out var range) ? range + " " + Unit[key] : T.Normal[key];
        public static string Word(string key, string cond) => cond != "ok" ? T.Condition[cond] : T.Normal.TryGetValue(key, out var n) ? n : T.Condition["ok"];
        public static string Of(Trace t) => $"{T.Check[t.Key].TrimEnd('.')}: {Word(t.Key, t.Value)}";
        public static string Of(IEnumerable<Trace> all, int level) => string.Join(" · ", all.Where(t => GameRules.GetCheck(t.Key).Shift <= level).Select(Of));
        public static string Answer(Visitor v) => D.Lines[v.Answers[v.Question]][v.Question];
        public static string Plea(Visitor v) => Lang.C.Pleas[v.Line % Lang.C.Pleas.Length];
        public static string Facts(string story) => string.Join(" · ", D.FactNames.Select((name, i) => $"{name}: {D.Facts[story][i]}"));

        public static string Shown(Visitor v, string key)
        {
            if (v.Jam.Contains(key)) return D.Jammed;
            if (!Unit.TryGetValue(key, out var unit)) return Word(key, v.Cond[key]);
            string n = v.Num[key].ToString(key == "temp" ? "0.0" : "0", CultureInfo.InvariantCulture);
            return (v.Cond[key] == "double" ? n + "+" + n : n) + " " + unit;
        }

        public static string Mark(Visitor v, string key) =>
            key == Drama.AnswerKey ? $"{D.Answer} ({D.FactNames[v.Question]})" : T.Check[key].TrimEnd('.') + " " + Shown(v, key);

        public static string Reply(Visitor v)
        {
            string area = v.Exam[v.Exam.Count - 1];
            if (v.Excuse != null && GameRules.GetExcuse(v.Excuse).Hand.Key == area) return T.ExcuseLines[v.Excuse][v.ExcuseLine];
            var pool = v.Cond[area] == "ok" ? T.SaysFine : T.SaysSame;
            return pool[(v.ExcuseLine + v.Exam.Count - 1) % 3];
        }

        public static string Why(Visitor v, int level)
        {
            var e = v.Excuse != null ? GameRules.GetExcuse(v.Excuse) : null;
            if (v.Alien == null) return e != null ? string.Format(T.ExcuseTrue, T.Excuse[e.Id], Of(e.Report)) : T.AllFits;
            GameRules.Compare(v, GameRules.ReportKeys(level), out var extra, out var missing);
            var story = GameRules.GetStory(v.Story);
            var parts = new List<string>();
            if (extra.Count > 0) parts.Add(string.Format(T.ExtraTrace, string.Join(", ", extra.Select(k => Of(new Trace(k, v.Cond[k]))))));
            if (missing.Count > 0) parts.Add(string.Format(T.MissingTrace, string.Join(", ", missing.Select(k => Of(new Trace(k, story.Want(k)))))));
            if (Drama.WrongAnswer(v)) parts.Add(string.Format(D.WrongAnswer, Answer(v).TrimEnd('.')));
            parts.Add(string.Format(T.ExcuseFalse, Of(e.Hand), T.Excuse[e.Id], Of(e.Report)));
            return string.Join(" ", parts);
        }

        public static string Pay(string pay) => pay == "won" ? T.PayWon : pay == "full" ? T.PayFull : pay == "wrong" ? T.PayWrong : T.PayNone;
    }
}
