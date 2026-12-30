using System;
using System.Collections.Generic;
using System.Linq;

namespace SpacePatrol
{
    public class Check { public string Id; public int Shift; public bool Manual; }

    public struct Trace
    {
        public string Key, Value;
        public Trace(string key, string value) { Key = key; Value = value; }
    }

    public class Story
    {
        public string Id; public int Shift; public Trace[] Traces;
        public bool Has(string key) => Traces.Any(t => t.Key == key);
        public string Want(string key) { foreach (var t in Traces) if (t.Key == key) return t.Value; return "ok"; }
    }

    public class Excuse { public string Id; public int Shift; public Trace Hand, Report; }

    public class Species { public string Id; public int Shift; public Trace[] Signs; public Trace Tell; public string[] Covers; public string Excuse; }

    public class Visitor
    {
        public string Name, Id, Story, Excuse, Alien;
        public bool Hard;
        public Dictionary<string, string> Cond = new Dictionary<string, string>();
        public Dictionary<string, double> Num = new Dictionary<string, double>();
        public int Line, ExcuseLine;
        public double[] Look;
        public List<string> Exam = new List<string>();
        public List<string> Jam = new List<string>();
        public string[] Answers;
        public int Question = -1;
    }

    public static class GameRules
    {
        public const int Shifts = 5, PerShift = 4, MaxErrors = 3, StartChecks = 1, ShiftGrant = 1, MaxChecks = 3;

        static Trace T(string k, string v) => new Trace(k, v);
        static Check C(string id, int s, bool manual = false) => new Check { Id = id, Shift = s, Manual = manual };
        static Story S(string id, int s, params Trace[] t) => new Story { Id = id, Shift = s, Traces = t };
        static Excuse N(string id, int s, Trace hand, Trace rep) => new Excuse { Id = id, Shift = s, Hand = hand, Report = rep };
        static Species A(string id, int s, Trace[] signs, Trace tell, string[] covers, string excuse) =>
            new Species { Id = id, Shift = s, Signs = signs, Tell = tell, Covers = covers, Excuse = excuse };

        public static readonly Check[] Checks =
        {
            C("temp", 1), C("pulse", 1), C("skin", 1), C("pupils", 1), C("rad", 2), C("blood", 2), C("bone", 3), C("organs", 3),
            C("breath", 4), C("magnet", 5), C("nerve", 5),
            C("teeth", 1, true), C("nails", 2, true), C("hair", 3, true), C("tongue", 4, true), C("prints", 5, true)
        };

        public static readonly Story[] Stories =
        {
            S("none", 1),
            S("frost", 1, T("temp", "low"), T("pulse", "slow"), T("skin", "frost"), T("nails", "blue")),
            S("fever", 1, T("temp", "high"), T("pulse", "fast")),
            S("dark", 1, T("skin", "faded"), T("pulse", "slow")),
            S("reactor", 2, T("rad", "high"), T("skin", "burn"), T("hair", "patchy")),
            S("mine", 2, T("blood", "dark"), T("teeth", "stain")),
            S("zerog", 3, T("bone", "low"), T("pulse", "slow")),
            S("implant", 3, T("organs", "extra"), T("skin", "scar")),
            S("spore", 4, T("breath", "fast"), T("skin", "spots"), T("tongue", "violet")),
            S("diver", 4, T("breath", "slow"), T("pulse", "slow")),
            S("cryo", 5, T("temp", "low"), T("breath", "slow"), T("nerve", "slow")),
            S("shock", 5, T("magnet", "high"), T("nerve", "slow"), T("prints", "worn"))
        };

        public static readonly Excuse[] Excuses =
        {
            N("enamel", 1, T("teeth", "glass"), T("pupils", "wide")),
            N("metal", 2, T("nails", "metal"), T("temp", "high")),
            N("wig", 3, T("hair", "rootless"), T("blood", "pale")),
            N("tongue", 4, T("tongue", "forked"), T("blood", "dark")),
            N("finger", 5, T("prints", "lines"), T("organs", "extra"))
        };

        public static readonly Species[] AllSpecies =
        {
            A("vesk", 1, new[] { T("temp", "low"), T("pulse", "slow"), T("pupils", "slit") }, T("teeth", "glass"), new[] { "frost", "dark", "cryo" }, "enamel"),
            A("oruun", 2, new[] { T("rad", "high"), T("blood", "dark") }, T("nails", "metal"), new[] { "reactor", "mine" }, "metal"),
            A("thal", 3, new[] { T("bone", "low"), T("organs", "extra"), T("pulse", "double") }, T("hair", "rootless"), new[] { "zerog", "implant" }, "wig"),
            A("moru", 4, new[] { T("breath", "slow"), T("skin", "spots") }, T("tongue", "forked"), new[] { "diver", "spore" }, "tongue"),
            A("zhel", 5, new[] { T("temp", "high"), T("magnet", "high"), T("nerve", "fast") }, T("prints", "lines"), new[] { "shock", "fever" }, "finger")
        };

        class Range { public string Key; public Dictionary<string, double[]> By; }
        static Range R(string key, params object[] pairs)
        {
            var by = new Dictionary<string, double[]>();
            for (int i = 0; i < pairs.Length; i += 3) by[(string)pairs[i]] = new[] { Convert.ToDouble(pairs[i + 1]), Convert.ToDouble(pairs[i + 2]) };
            return new Range { Key = key, By = by };
        }

        static readonly Range[] Numbers =
        {
            R("temp", "ok", 36.2, 37.4, "low", 30.8, 34.1, "high", 38.7, 40.3),
            R("pulse", "ok", 62, 98, "slow", 34, 48, "fast", 118, 152, "double", 64, 84),
            R("rad", "ok", 2, 38, "high", 180, 620),
            R("magnet", "ok", 0, 4, "high", 18, 60),
            R("bone", "ok", 94, 107, "low", 54, 73),
            R("breath", "ok", 13, 19, "slow", 4, 8, "fast", 28, 40),
            R("nerve", "ok", 190, 290, "slow", 430, 640, "fast", 40, 90)
        };

        static readonly string[] Names =
        {
            "Mira Solberg", "Deniz Aksu", "Tomas Reyel", "Ife Adeyar", "Lena Korvin", "Kaan Demirel", "Yuki Harano", "Priya Nandal", "Oskar Lind",
            "Selin Uras", "Mateo Cruzal", "Anouk Verre", "Emre Toska", "Zadie Holt", "Ravi Menar", "Elif Saran", "Jonas Brekk", "Nadia Orlov",
            "Chen Baolu", "Aylin Kortan", "Hugo Marsh", "Sana Iqbar", "Pavel Dorn", "Ada Yalaz", "Noor Haddan", "Can Erdil", "Greta Falk", "Samuel Okoro"
        };

        public static Check GetCheck(string id) => Array.Find(Checks, x => x.Id == id);
        public static Story GetStory(string id) => Array.Find(Stories, x => x.Id == id);
        public static Excuse GetExcuse(string id) => Array.Find(Excuses, x => x.Id == id);
        public static Species GetSpecies(string id) => Array.Find(AllSpecies, x => x.Id == id);
        public static List<string> ReportKeys(int shift) => Checks.Where(c => !c.Manual && c.Shift <= shift).Select(c => c.Id).ToList();
        public static List<string> ManualKeys(int shift) => Checks.Where(c => c.Manual && c.Shift <= shift).Select(c => c.Id).ToList();

        public static void Compare(Visitor v, IEnumerable<string> keys, out List<string> extra, out List<string> missing)
        {
            var story = GetStory(v.Story);
            extra = new List<string>(); missing = new List<string>();
            foreach (var k in keys)
            {
                if (v.Cond[k] == story.Want(k)) continue;
                if (v.Cond[k] != "ok") extra.Add(k); else missing.Add(k);
            }
        }

        static bool Fits(string story, Excuse e) { var s = GetStory(story); return !s.Has(e.Hand.Key) && !s.Has(e.Report.Key); }

        static Excuse ExcuseFor(string key, string cond, int shift) =>
            Array.Find(Excuses, e => e.Shift <= shift && e.Report.Key == key && e.Report.Value == cond);

        static string Status(Visitor v, int shift)
        {
            Compare(v, ReportKeys(shift), out var extra, out var missing);
            if (missing.Count > 0) return "lie";
            if (extra.Count == 0) return "match";
            return extra.Count == 1 && ExcuseFor(extra[0], v.Cond[extra[0]], shift) != null ? "excuse" : "lie";
        }

        public static bool Said(Visitor v) => v.Excuse != null && v.Exam.Contains(GetExcuse(v.Excuse).Hand.Key);

        public static bool Backed(Visitor v) { var r = GetExcuse(v.Excuse).Report; return v.Cond[r.Key] == r.Value; }

        public static List<string> Contradictions(Visitor v, int shift)
        {
            Compare(v, ReportKeys(shift).Concat(v.Exam), out var extra, out var missing);
            var all = extra.Concat(missing).ToList();
            if (Said(v) && !Backed(v)) all.Add(GetExcuse(v.Excuse).Report.Key);
            if (Drama.WrongAnswer(v)) all.Add(Drama.AnswerKey);
            return all.Distinct().ToList();
        }

        public static bool Proof(Visitor v, ICollection<string> marks, int shift)
        {
            var real = Contradictions(v, shift);
            return marks.Count > 0 && marks.All(real.Contains);
        }

        public class Rng
        {
            uint a;
            public Rng(int seed) { a = unchecked((uint)seed); }
            public double Next()
            {
                unchecked
                {
                    a += 0x6D2B79F5u;
                    uint t = (a ^ (a >> 15)) * (1u | a);
                    t = (t + (t ^ (t >> 7)) * (61u | t)) ^ t;
                    return (t ^ (t >> 14)) / 4294967296.0;
                }
            }
            public X Pick<X>(IList<X> list) => list[(int)Math.Floor(Next() * list.Count)];
            public List<X> Mix<X>(IEnumerable<X> src)
            {
                var l = src.ToList();
                for (int i = l.Count - 1; i > 0; i--) { int j = (int)Math.Floor(Next() * (i + 1)); (l[i], l[j]) = (l[j], l[i]); }
                return l;
            }
        }

        static Visitor Build(Rng r, int shift, string kind, string speciesId)
        {
            var v = new Visitor { Hard = kind == "hard" };
            var c = v.Cond;
            void Set(Trace t) => c[t.Key] = t.Value;
            var excuses = Excuses.Where(e => e.Shift <= shift).ToList();
            foreach (var k in Checks) c[k.Id] = "ok";

            if (kind == "human" || kind == "noted")
            {
                var pool = new List<string>();
                foreach (var s in Stories.Where(s => s.Shift <= shift))
                    for (int i = s.Shift == shift && s.Id != "none" ? 3 : 1; i > 0; i--) pool.Add(s.Id);
                v.Story = r.Pick(pool);
                foreach (var t in GetStory(v.Story).Traces) Set(t);
                if (kind == "noted")
                {
                    var fit = excuses.Where(e => Fits(v.Story, e)).ToList();
                    if (fit.Count == 0) return null;
                    var weighted = new List<Excuse>();
                    foreach (var e in fit) { weighted.Add(e); if (e.Shift == shift) weighted.Add(e); }
                    var ex = r.Pick(weighted);
                    v.Excuse = ex.Id; Set(ex.Hand); Set(ex.Report);
                }
            }
            else
            {
                var sp = GetSpecies(speciesId);
                v.Alien = sp.Id; v.Excuse = sp.Excuse;
                v.Story = r.Pick(sp.Covers.Where(k => GetStory(k).Shift <= shift).ToList());
                string way = kind == "hard" ? r.Pick(new[] { "match", "match", "fake" }) : r.Pick(new[] { "miss", "miss", "extra", "none", "fever" });
                if (way == "none" || (way == "fake" && r.Next() < .25)) v.Story = "none";
                if (way == "fever") v.Story = "fever";
                var story = GetStory(v.Story);
                var onReport = story.Traces.Where(t => !GetCheck(t.Key).Manual).ToList();
                if (way == "fever") Set(sp.Signs[0]);
                else foreach (var t in onReport) Set(t);
                if (way == "none") Set(r.Pick(sp.Signs));
                if (way == "miss") { if (onReport.Count < 2) return null; c[r.Pick(onReport).Key] = "ok"; }
                if (way == "extra")
                {
                    var x = sp.Signs.Where(q => !story.Has(q.Key)).ToList();
                    if (x.Count == 0) return null;
                    Set(r.Pick(x));
                }
                if (way == "fake")
                {
                    var n = excuses.Where(e => e.Id != v.Excuse && Fits(v.Story, e)).ToList();
                    if (n.Count == 0) return null;
                    Set(r.Pick(n).Report);
                }
                Set(sp.Tell);
            }

            foreach (var n in Numbers)
            {
                var range = n.By.TryGetValue(c[n.Key], out var found) ? found : n.By["ok"];
                double x = range[0] + r.Next() * (range[1] - range[0]);
                v.Num[n.Key] = n.Key == "temp" ? Math.Floor(x * 10 + .5) / 10 : Math.Floor(x + .5);
            }
            v.ExcuseLine = (int)Math.Floor(r.Next() * 3);
            v.Look = new double[6];
            for (int i = 0; i < 6; i++) v.Look[i] = Math.Floor(r.Next() * 1000 + .5) / 1000;
            v.Id = (1000 + (int)Math.Floor(r.Next() * 9000)).ToString();

            string st = Status(v, shift);
            if (v.Alien == null)
            {
                Compare(v, ManualKeys(shift), out _, out var missing);
                bool ok = missing.Count == 0 && st == (v.Excuse != null ? "excuse" : "match");
                if (ok && v.Excuse != null) { var e = GetExcuse(v.Excuse); ok = ExcuseFor(e.Report.Key, e.Report.Value, shift)?.Id == e.Id; }
                return ok ? v : null;
            }
            bool abnormal = ReportKeys(shift).Any(k => c[k] != "ok");
            return abnormal && !Backed(v) && Fits(v.Story, GetExcuse(v.Excuse)) && (st == "lie") == !v.Hard ? v : null;
        }

        public static Visitor[][] MakeGame(int code)
        {
            var r = new Rng(code * 7919 + 17);
            var names = r.Mix(Names);
            var deck = new Dictionary<string, List<int>>();
            foreach (var s in Stories) deck["s:" + s.Id] = r.Mix(new[] { 0, 1, 2, 3, 4 });
            foreach (var e in Excuses) deck["e:" + e.Id] = r.Mix(new[] { 0, 1, 2, 3, 4 });
            int Pop(List<int> l) { int x = l[l.Count - 1]; l.RemoveAt(l.Count - 1); return x; }

            var game = new Visitor[Shifts][];
            for (int i = 0; i < Shifts; i++)
            {
                int shift = i + 1;
                var kinds = new List<string>();
                kinds.Add(i > 0 ? r.Pick(new[] { "human", "noted" }) : "human");
                kinds.Add(r.Pick(i > 0 ? new[] { "noted", "noted", "hard" } : new[] { "human", "noted" }));
                kinds.Add("easy");
                kinds.Add(r.Pick(new[] { "hard", "hard", "hard", "easy", "human" }));
                kinds = r.Mix(kinds);
                if (i == 0 && kinds[0] != "human") { int j = kinds.IndexOf("human"); (kinds[0], kinds[j]) = (kinds[j], kinds[0]); }

                while (game[i] == null)
                {
                    var used = new HashSet<string>();
                    var list = new Visitor[PerShift];
                    for (int k = 0; k < PerShift; k++)
                        for (int n = 0; n < 60; n++)
                        {
                            string sp = r.Next() < .65 ? AllSpecies[i].Id : r.Pick(AllSpecies.Take(shift).ToList()).Id;
                            var v = Build(r, shift, kinds[k], sp);
                            if (v != null && used.Add(v.Story)) { list[k] = v; break; }
                        }
                    if (list.Any(v => v == null)) continue;
                    foreach (var v in list)
                    {
                        v.Line = Pop(deck["s:" + v.Story]);
                        if (v.Excuse != null)
                        {
                            var d = deck["e:" + v.Excuse];
                            d.Add(d[0]); d.RemoveAt(0);
                            v.ExcuseLine = d[4];
                        }
                        v.Name = names[names.Count - 1]; names.RemoveAt(names.Count - 1);
                    }
                    game[i] = list;
                }
            }
            Drama.PrepareAnswers(game, code);
            return game;
        }
    }
}
