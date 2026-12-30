using System.Collections.Generic;
using System.Linq;

namespace SpacePatrol
{
    public static class Drama
    {
        public const int Questions = 3, MaxJam = 2;
        public const string AnswerKey = "ask";

        public static readonly Dictionary<string, string[]> Facts = new Dictionary<string, string[]>
        {
            { "none", new[] { "shuttle", "hours", "passenger" } },
            { "frost", new[] { "nivara", "days", "researcher" } },
            { "fever", new[] { "shuttle", "days", "passenger" } },
            { "dark", new[] { "nightside", "months", "watch" } },
            { "reactor", new[] { "engine", "days", "technician" } },
            { "mine", new[] { "karsa", "months", "miner" } },
            { "zerog", new[] { "freighter", "months", "crew" } },
            { "implant", new[] { "hospital", "weeks", "patient" } },
            { "spore", new[] { "morasi", "days", "scout" } },
            { "diver", new[] { "morasi", "years", "diver" } },
            { "cryo", new[] { "pod", "years", "settler" } },
            { "shock", new[] { "volta", "weeks", "repairer" } }
        };

        static bool Same(string a, string b, int question) => Facts[a][question] == Facts[b][question];

        public static bool WrongAnswer(Visitor v) => v.Question >= 0 && !Same(v.Answers[v.Question], v.Story, v.Question);

        public static void PrepareAnswers(Visitor[][] game, int code)
        {
            for (int s = 0; s < game.Length; s++)
                for (int i = 0; i < game[s].Length; i++)
                {
                    var v = game[s][i];
                    v.Answers = Enumerable.Repeat(v.Story, Questions).ToArray();
                    if (v.Alien == null) continue;
                    var r = new GameRules.Rng(code * 31 + s * 101 + i * 7 + 977);
                    int slips = v.Hard && r.Next() < .5 ? 1 : 2;
                    foreach (int q in r.Mix(new[] { 0, 1, 2 }).Take(slips))
                        v.Answers[q] = r.Pick(Facts.Keys.Where(k => !Same(k, v.Story, q)).ToList());
                }
        }

        public static void PrepareJam(Visitor[] visitors, int shift, int count, int code)
        {
            for (int i = 0; i < visitors.Length; i++)
            {
                var v = visitors[i];
                v.Jam.Clear();
                var r = new GameRules.Rng(code * 17 + shift * 1009 + i * 13 + 5);
                foreach (var key in r.Mix(GameRules.ReportKeys(shift)))
                {
                    if (v.Jam.Count >= count) break;
                    if (v.Excuse != null && GameRules.GetExcuse(v.Excuse).Report.Key == key) continue;
                    if (OnlyClue(v, key, shift)) continue;
                    v.Jam.Add(key);
                }
            }
        }

        static bool OnlyClue(Visitor v, string key, int shift)
        {
            GameRules.Compare(v, GameRules.ReportKeys(shift), out var extra, out var missing);
            var clues = extra.Concat(missing).Where(k => !v.Jam.Contains(k)).ToList();
            return clues.Count == 1 && clues[0] == key;
        }
    }
}
