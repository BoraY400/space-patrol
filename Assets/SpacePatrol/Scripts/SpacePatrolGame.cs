using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace SpacePatrol
{
    [DisallowMultipleComponent]
    public class SpacePatrolGame : MonoBehaviour
    {
        enum Screen { Start, Brief, Play, End }
        class LogEntry { public int Shift, Index; public bool Admit, Ok; public string Pay; public TimeSpan Time; }

        const string LanguageKey = "SpacePatrol.Turkish";
        static readonly Dictionary<string, string> Unit = new Dictionary<string, string>
            { { "temp", "°C" }, { "pulse", "bpm" }, { "rad", "mSv" }, { "magnet", "µT" }, { "bone", "%" }, { "breath", "/min" }, { "nerve", "ms" } };
        static readonly Dictionary<string, string> Normal = new Dictionary<string, string>
            { { "temp", "36.0–37.5" }, { "pulse", "60–100" }, { "rad", "0–50" }, { "magnet", "0–5" }, { "bone", "90–110" }, { "breath", "12–20" }, { "nerve", "180–300" } };

        GameTexts T;
        DramaTexts D;
        bool turkish;
        Screen screen;
        Visitor[][] game;
        int code, shift, index, checksLeft, errors, tab, jam;
        bool? verdict;
        string pay;
        DateTime startTime, endTime, meetTime;
        readonly List<string> marks = new List<string>();
        readonly List<LogEntry> log = new List<LogEntry>();

        VisualElement root, stage, sayBox, examBox, reportBox, checkBox, bookBox;

        Visitor Now => game[shift][index];
        int Level => shift + 1;

        void Start()
        {
            var panel = ScriptableObject.CreateInstance<PanelSettings>();
            panel.themeStyleSheet = Resources.Load<ThemeStyleSheet>("SpacePatrol/SpacePatrolTheme");
            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(1600, 900);
            panel.screenMatchMode = PanelScreenMatchMode.Expand;

            var ui = new GameObject("Arayüz");
            ui.SetActive(false);
            ui.transform.SetParent(transform);
            var document = ui.AddComponent<UIDocument>();
            document.panelSettings = panel;
            ui.SetActive(true);

            var canvas = document.rootVisualElement;
            canvas.styleSheets.Add(Resources.Load<StyleSheet>("SpacePatrol/SpacePatrol"));
            root = Box(canvas, "sp");

            turkish = PlayerPrefs.GetInt(LanguageKey, Application.systemLanguage == SystemLanguage.Turkish ? 1 : 0) == 1;
            SetLanguage();
            NewGame();
        }

        void NewGame()
        {
            code = NewCode();
            game = null; shift = index = checksLeft = errors = jam = 0;
            verdict = null; pay = null;
            marks.Clear(); log.Clear();
            Show(Screen.Start);
        }

        static int NewCode() => UnityEngine.Random.Range(1000, 10000);

        void StartGame()
        {
            if (code < 1000 || code > 9999) code = NewCode();
            game = GameRules.MakeGame(code);
            checksLeft = GameRules.StartChecks + GameRules.ShiftGrant;
            startTime = DateTime.Now;
            Show(Screen.Brief);
        }

        void Meet()
        {
            marks.Clear(); verdict = null; pay = null; tab = 0;
            meetTime = DateTime.Now;
            Show(Screen.Play, true);
        }

        void Ask(int question)
        {
            if (verdict != null || Now.Question >= 0) return;
            Now.Question = question;
            RefreshPlay();
        }

        string AnswerLine(Visitor v) => D.Lines[v.Answers[v.Question]][v.Question];

        void Examine(string area)
        {
            if (checksLeft <= 0 || Now.Exam.Contains(area)) return;
            checksLeft--;
            Now.Exam.Add(area);
            RefreshPlay();
        }

        void ToggleMark(string key)
        {
            if (!marks.Remove(key)) marks.Add(key);
        }

        void Decide(bool admit)
        {
            if (verdict != null) return;
            var v = Now;
            bool ok = admit == (v.Alien == null);
            if (!ok) errors++;
            if (ok && !admit)
            {
                pay = marks.Count == 0 ? "none" : !GameRules.Proof(v, marks, Level) ? "wrong" : checksLeft < GameRules.MaxChecks ? "won" : "full";
                if (pay == "won") checksLeft++;
            }
            log.Add(new LogEntry { Shift = shift, Index = index, Admit = admit, Ok = ok, Pay = pay, Time = DateTime.Now - meetTime });
            verdict = ok;
            Show(Screen.Play);
        }

        void Next() => Advance();

        void Advance()
        {
            verdict = null;
            bool lastVisitor = index == GameRules.PerShift - 1;
            if (errors >= GameRules.MaxErrors || (lastVisitor && shift == GameRules.Shifts - 1))
            {
                endTime = DateTime.Now;
                Show(Screen.End);
            }
            else if (lastVisitor)
            {
                jam = Mathf.Min(Drama.MaxJam, log.Count(x => x.Shift == shift && x.Admit && !x.Ok));
                shift++; index = 0;
                Drama.PrepareJam(game[shift], Level, jam, code);
                checksLeft = Mathf.Min(GameRules.MaxChecks, checksLeft + GameRules.ShiftGrant);
                Show(Screen.Brief);
            }
            else { index++; Meet(); }
        }

        void SetLanguage()
        {
            T = GameTexts.Get(turkish);
            D = DramaTexts.Get(turkish);
        }

        void SwitchLanguage()
        {
            turkish = !turkish;
            SetLanguage();
            PlayerPrefs.SetInt(LanguageKey, turkish ? 1 : 0);
            Show(screen);
        }

        void Show(Screen next, bool fresh = false)
        {
            screen = next;
            root.Clear();
            DrawHeader();
            stage = Box(root, next == Screen.Play ? "play" : "grow");
            if (next == Screen.Start) DrawStart();
            if (next == Screen.Brief) DrawBrief();
            if (next == Screen.Play) DrawPlay(fresh);
            if (next == Screen.End) DrawEnd();
        }

        void DrawHeader()
        {
            var h = Box(root, "header");
            Text(h, "Space Patrol", "title name");
            if (screen == Screen.Play) Text(h, $"{T.Shift} {Level} · {T.Visitor} {index + 1}/{GameRules.PerShift}", "where");
            Box(h, "grow");
            if (screen == Screen.Play || screen == Screen.Brief)
            {
                if (jam > 0) Text(h, D.SabotageTag, "head sabotage");
                Text(h, T.Errors, "lamp-text");
                for (int i = 0; i < GameRules.MaxErrors; i++) Box(h, i < errors ? "lamp on" : "lamp");
            }
            Btn(h, T.OtherLanguage, "", SwitchLanguage);
        }

        VisualElement Page(int poster, out VisualElement side)
        {
            var banner = Box(stage, "poster");
            banner.style.backgroundImage = Art.Load("poster_" + poster);
            var page = Box(stage, "page");
            side = Box(page, "side");
            return Box(page, "main");
        }

        void Card(VisualElement parent, string title, string text)
        {
            var c = Box(parent, "card");
            if (title != null) Text(c, title, "head name");
            Text(c, text);
        }

        void DrawStart()
        {
            var main = Page(1, out var side);
            Text(side, T.Pitch, "head headline");
            Text(side, T.Intro, "text");
            Btn(side, T.Start, "yes big", StartGame);
            var row = Box(side, "code");
            Text(row, T.Code);
            var field = new TextField { value = code.ToString(), maxLength = 4 };
            field.RegisterValueChangedCallback(e => code = int.TryParse(e.newValue, out int n) ? n : 0);
            row.Add(field);
            Text(row, T.CodeHint, "grow");
            foreach (var s in T.Steps) Card(main, s[0], s[1]);
        }

        void DrawBrief()
        {
            var main = Page(Level, out var side);
            Text(side, $"{T.Shift} {Level}/{GameRules.Shifts}", "head headline");
            Text(side, T.Sites[shift] + ".", "text");
            Text(side, string.Format(shift > 0 ? T.ChecksAdded : T.ChecksStart, checksLeft), "strong text");
            if (jam > 0) Text(side, string.Format(D.JamNote, jam), "warning");
            Btn(side, T.Begin, "yes big", () => { index = 0; Meet(); });
            if (shift > 0) DrawNews(side, shift - 1);

            var sp = GameRules.AllSpecies.First(x => x.Shift == Level);
            string Names(IEnumerable<string> ids, Dictionary<string, string> by) => string.Join(", ", ids.Select(k => by[k]));
            Card(main, $"{T.NewSpecies}: {T.Species[sp.Id][0]}", $"{T.Species[sp.Id][1]} {T.May} {Traces(sp.Signs)}. {T.Tell} {TraceText(sp.Tell)}.");
            Card(main, T.NewChecks, Names(GameRules.Checks.Where(c => !c.Manual && c.Shift == Level).Select(c => c.Id), T.Check));
            Card(main, T.NewArea, Names(GameRules.Checks.Where(c => c.Manual && c.Shift == Level).Select(c => c.Id), T.Check));
            Card(main, T.NewStories, Names(GameRules.Stories.Where(s => s.Shift == Level && s.Id != "none").Select(s => s.Id), T.Story));
            Card(main, T.NewExcuse, Names(GameRules.Excuses.Where(e => e.Shift == Level).Select(e => e.Id), T.Excuse));
        }

        void DrawNews(VisualElement parent, int past)
        {
            var paper = Box(parent, "news");
            Text(paper, D.NewsTitle, "head name");
            var shiftLog = log.Where(x => x.Shift == past).ToList();
            foreach (var x in shiftLog.Where(x => !x.Ok))
            {
                var v = game[x.Shift][x.Index];
                Text(paper, string.Format(x.Admit ? D.Admitted[v.Alien] : D.Refused[v.Story], v.Name), x.Admit ? "bad" : "sad");
            }
            int caught = shiftLog.Count(x => x.Pay == "won" || x.Pay == "full");
            if (caught > 0) Text(paper, string.Format(D.NewsUnmasked, caught), "good");
            else if (shiftLog.All(x => x.Ok)) Text(paper, D.NewsCalm);
        }

        void DrawEnd()
        {
            bool lost = errors >= GameRules.MaxErrors;
            var wrong = log.Where(x => !x.Ok).ToList();
            var main = Page(Level, out var side);
            Text(side, lost ? T.Lose : T.Win, "head headline");
            Text(side, $"{(lost ? T.LoseText : T.WinText)} {string.Format(T.Score, log.Count - wrong.Count, log.Count)}", "text");
            Card(side, null, string.Format(T.CountAdmitted, wrong.Count(x => x.Admit)));
            Card(side, null, string.Format(T.CountRefused, wrong.Count(x => !x.Admit)));
            Card(side, null, string.Format(T.CountProof, log.Count(x => x.Pay == "won" || x.Pay == "full")));
            DrawNews(side, shift);
            Btn(side, T.Again, "yes big", NewGame);

            Text(main, T.Log, "head headline");
            Text(main, T.LogHint, "text");
            string all = LogText();
            Text(Scroll(main, "log"), all, "mono");
            Button copy = null;
            copy = Btn(main, T.Copy, "", () => { GUIUtility.systemCopyBuffer = all; copy.text = T.Copied; });
        }

        void DrawPlay(bool fresh)
        {
            var left = Box(stage, "left");
            DrawPortrait(left, fresh);
            sayBox = Box(left, "say");
            Box(left, "grow");
            checkBox = Box(left, "checks");
            var decide = Box(left, "decide");
            Btn(decide, T.Deny, "no big", () => Decide(false));
            Btn(decide, T.Admit, "yes big", () => Decide(true));

            var mid = Box(stage, "mid");
            reportBox = Box(mid, "report");
            Box(mid, "edge").style.backgroundImage = Art.Load("paper_edge");
            examBox = Box(mid, "exams");

            bookBox = Box(stage, "book");
            RefreshPlay(fresh);
            if (verdict != null) DrawVerdict();
        }

        void DrawPortrait(VisualElement left, bool fresh)
        {
            var scene = Box(left, "scene");
            scene.style.backgroundImage = Art.Load("scene_" + Level);
            var person = new PersonView(Now);
            scene.Add(person);
            if (fresh)
            {
                person.AddToClassList("outside");
                person.schedule.Execute(() => person.RemoveFromClassList("outside")).StartingIn(60);
                var beam = Box(scene, "beam");
                beam.schedule.Execute(() => beam.AddToClassList("down")).StartingIn(60);
                beam.schedule.Execute(() => beam.RemoveFromHierarchy()).StartingIn(1500);
            }
        }

        void RefreshPlay(bool fresh = false)
        {
            DrawSpeech();
            DrawChecks();
            DrawReport(fresh);
            DrawExams();
            DrawBook();
        }

        void DrawSpeech()
        {
            var v = Now;
            sayBox.Clear();
            Text(sayBox, v.Name, "head who");
            Text(sayBox, T.StoryLines[v.Story][v.Line]);
            if (v.Question >= 0)
            {
                Text(sayBox, "— " + D.Questions[v.Question], "asked");
                Text(sayBox, AnswerLine(v), "strong");
            }
            if (v.Exam.Count == 0) return;
            if (GameRules.Said(v)) Text(sayBox, T.ExcuseLines[v.Excuse][v.ExcuseLine], "strong reply");
            if (!GameRules.Said(v) || !LastWasExcuse(v)) Text(sayBox, LastReply(v), "strong reply");
        }

        static bool LastWasExcuse(Visitor v) => v.Excuse != null && GameRules.GetExcuse(v.Excuse).Hand.Key == v.Exam[v.Exam.Count - 1];

        string LastReply(Visitor v)
        {
            if (LastWasExcuse(v)) return T.ExcuseLines[v.Excuse][v.ExcuseLine];
            var pool = v.Cond[v.Exam[v.Exam.Count - 1]] == "ok" ? T.SaysFine : T.SaysSame;
            return pool[(v.ExcuseLine + v.Exam.Count - 1) % 3];
        }

        void DrawChecks()
        {
            checkBox.Clear();
            var top = Box(checkBox, "line");
            Text(top, $"{T.Pool}: {checksLeft}/{GameRules.MaxChecks}", "head pool");
            for (int i = 0; i < GameRules.MaxChecks; i++) Box(top, i < checksLeft ? "dot on" : "dot");
            Text(checkBox, T.PoolHint, "hint");
            var areas = Box(checkBox, "areas");
            var keys = GameRules.ManualKeys(Level);
            foreach (var k in keys)
            {
                string key = k;
                var b = Btn(areas, T.CheckShort.TryGetValue(k, out var s) ? s : T.Check[k], k == keys[keys.Count - 1] ? "last" : "", () => Examine(key));
                b.SetEnabled(checksLeft > 0 && !Now.Exam.Contains(k));
            }
            var ask = Box(checkBox, "ask");
            Text(ask, D.AskTitle, "head");
            for (int i = 0; i < Drama.Questions; i++)
            {
                int question = i;
                var b = Btn(ask, D.Questions[i], (Now.Question == i ? "on " : "") + (i == Drama.Questions - 1 ? "last" : ""), () => Ask(question));
                b.tooltip = D.AskHint;
                b.SetEnabled(Now.Question < 0);
            }
        }

        void DrawReport(bool fresh)
        {
            var v = Now;
            reportBox.Clear();
            var top = Box(reportBox, "line");
            Text(top, T.Report, "head caption");
            Text(top, "No " + v.Id, "mono soft");
            Text(reportBox, $"{T.Claim}: {T.Story[v.Story]}", "mono-strong claim");
            if (GameRules.Said(v)) Text(reportBox, $"{T.ExcuseLabel}: {T.Excuse[v.Excuse]}", "mono-strong claim");

            if (v.Question >= 0)
            {
                Button said = null;
                said = Btn(reportBox, "", "row said", () => { ToggleMark(Drama.AnswerKey); said.EnableInClassList("mark", marks.Contains(Drama.AnswerKey)); DrawBookMarks(); });
                said.RemoveFromClassList("btn");
                said.EnableInClassList("mark", marks.Contains(Drama.AnswerKey));
                Text(said, $"{D.Answer} ({D.FactNames[v.Question]})", "mono c1");
                Text(said, AnswerLine(v), "mono-strong quote");
            }

            var head = Box(reportBox, "row top");
            for (int i = 0; i < 3; i++) Text(head, T.Columns[i], "head c" + (i + 1));

            int n = 0;
            foreach (var k in GameRules.ReportKeys(Level))
            {
                string key = k;
                Button row = null;
                row = Btn(reportBox, "", "row", () => { ToggleMark(key); row.EnableInClassList("mark", marks.Contains(key)); DrawBookMarks(); });
                row.RemoveFromClassList("btn");
                row.EnableInClassList("mark", marks.Contains(k));
                bool jammed = v.Jam.Contains(k);
                row.EnableInClassList("jam", jammed);
                row.SetEnabled(!jammed);
                Text(row, T.Check[k], "mono c1");
                Text(row, jammed ? D.Jammed : Shown(v, k), "mono-strong c2");
                Text(row, Normal.TryGetValue(k, out var range) ? range + " " + Unit[k] : T.Normal[k], "mono c3");
                if (fresh)
                {
                    row.AddToClassList("unprinted");
                    row.schedule.Execute(() => row.RemoveFromClassList("unprinted")).StartingIn(500 + 130 * n++);
                }
            }
            Text(reportBox, T.TapHint, "tap");
        }

        void DrawExams()
        {
            var v = Now;
            examBox.Clear();
            examBox.EnableInClassList("one", v.Exam.Count == 1);
            examBox.EnableInClassList("two", v.Exam.Count == 2);
            foreach (var k in v.Exam)
            {
                string key = k;
                Button b = null;
                b = Btn(examBox, "", "exam", () => { ToggleMark(key); b.EnableInClassList("mark", marks.Contains(key)); DrawBookMarks(); });
                b.RemoveFromClassList("btn");
                b.EnableInClassList("mark", marks.Contains(k));
                Box(b, "pic").style.backgroundImage = Art.Load($"exam_{k}_{v.Cond[k]}");
                Text(b, $"{T.ExamTitle[k]}: {Word(k, v.Cond[k])}", "strong");
            }
        }

        VisualElement markBox;

        void DrawBook()
        {
            bookBox.Clear();
            Text(bookBox, T.Handbook, "head caption");
            var tabs = Box(bookBox, "tabs");
            for (int i = 0; i < T.Tabs.Length; i++)
            {
                int t = i;
                Btn(tabs, T.Tabs[i], (i == tab ? "on " : "") + (i == T.Tabs.Length - 1 ? "last" : ""), () => { tab = t; DrawBook(); });
            }
            markBox = Box(bookBox, "marks");
            DrawBookMarks();

            var v = Now;
            var list = Scroll(bookBox, "");
            var stories = GameRules.Stories.Where(s => s.Shift <= Level).ToList();
            if (tab == 0)
            {
                var now = Item(list, true);
                Text(now, T.Now, "now");
                StoryItem(now, GameRules.GetStory(v.Story));
                if (GameRules.Said(v)) ExcuseItem(now, GameRules.GetExcuse(v.Excuse));
                foreach (var s in stories.Where(s => s.Id != v.Story)) StoryItem(Item(list), s);
            }
            if (tab == 1)
                foreach (var e in GameRules.Excuses.Where(e => e.Shift <= Level)) ExcuseItem(Item(list, GameRules.Said(v) && v.Excuse == e.Id), e);
            if (tab == 2)
                foreach (var a in GameRules.AllSpecies.Where(a => a.Shift <= Level))
                {
                    var it = Item(list);
                    Text(it, T.Species[a.Id][0], "head name");
                    Text(it, T.Species[a.Id][1]);
                    Text(it, $"{T.May} {Traces(a.Signs)}");
                    Text(it, $"{T.Tell} {TraceText(a.Tell)}.", "strong");
                    Text(it, string.Format(T.ButInnocent, T.Excuse[a.Excuse]));
                }
            if (tab == 3)
                foreach (var r in T.Rules.Concat(D.Rules)) Text(Item(list), r);
        }

        void DrawBookMarks()
        {
            markBox.Clear();
            if (marks.Count == 0) { Text(markBox, T.NoMarks); return; }
            Text(markBox, T.Marked + ":", "strong");
            Text(markBox, string.Join(" · ", marks.Select(MarkText)));
        }

        string MarkText(string key) => key == Drama.AnswerKey ? $"{D.Answer} ({D.FactNames[Now.Question]})" : T.Check[key].TrimEnd('.') + " " + Shown(Now, key);

        static VisualElement Item(VisualElement parent, bool selected = false) => Box(parent, selected ? "item sel" : "item");

        void StoryItem(VisualElement parent, Story s)
        {
            Text(parent, T.Story[s.Id], "head name");
            Text(parent, s.Id == "none" ? T.Nothing : $"{T.Must} {Traces(s.Traces)}");
            Text(parent, string.Join(" · ", D.FactNames.Select((name, i) => $"{name}: {D.Facts[s.Id][i]}")), "facts");
        }

        void ExcuseItem(VisualElement parent, Excuse e)
        {
            Text(parent, T.Excuse[e.Id], "head name");
            Text(parent, $"{T.Hand} {TraceText(e.Hand)}");
            Text(parent, $"{T.OnReport} {TraceText(e.Report)}");
        }

        void DrawVerdict()
        {
            var v = Now;
            bool ok = verdict == true;
            var card = Box(Box(root, "veil"), "verdict");
            Text(card, ok ? T.Right : T.Wrong, "title stamp " + (ok ? "good" : "bad"));
            Text(card, v.Alien != null ? string.Format(T.WasAlien, T.Species[v.Alien][0]) : T.WasHuman, "strong");
            Text(card, Why(v));
            if (pay == "won" || pay == "full") Text(card, D.Unmasked[v.Alien], "strong");
            if (pay != null) Text(card, pay == "won" ? T.PayWon : pay == "full" ? T.PayFull : pay == "wrong" ? T.PayWrong : T.PayNone, "strong pay");
            bool last = index == GameRules.PerShift - 1 || errors >= GameRules.MaxErrors;
            Btn(card, last ? T.EndShift : T.Next, (ok ? "yes" : "no") + " big", Next).Focus();
        }

        string Why(Visitor v)
        {
            var e = v.Excuse != null ? GameRules.GetExcuse(v.Excuse) : null;
            if (v.Alien == null) return e != null ? string.Format(T.ExcuseTrue, T.Excuse[e.Id], TraceText(e.Report)) : T.AllFits;
            GameRules.Compare(v, GameRules.ReportKeys(Level), out var extra, out var missing);
            var story = GameRules.GetStory(v.Story);
            var parts = new List<string>();
            if (extra.Count > 0) parts.Add(string.Format(T.ExtraTrace, string.Join(", ", extra.Select(k => TraceText(new Trace(k, v.Cond[k]))))));
            if (missing.Count > 0) parts.Add(string.Format(T.MissingTrace, string.Join(", ", missing.Select(k => TraceText(new Trace(k, story.Want(k)))))));
            if (Drama.WrongAnswer(v)) parts.Add(string.Format(D.WrongAnswer, AnswerLine(v).TrimEnd('.')));
            parts.Add(string.Format(T.ExcuseFalse, TraceText(e.Hand), T.Excuse[e.Id], TraceText(e.Report)));
            return string.Join(" ", parts);
        }

        string Word(string key, string cond) => cond != "ok" ? T.Condition[cond] : T.Normal.TryGetValue(key, out var n) ? n : T.Condition["ok"];
        string TraceText(Trace t) => $"{T.Check[t.Key].TrimEnd('.')}: {Word(t.Key, t.Value)}";
        string Traces(IEnumerable<Trace> all) => string.Join(" · ", all.Where(t => GameRules.GetCheck(t.Key).Shift <= Level).Select(TraceText));

        string Shown(Visitor v, string key)
        {
            if (!Unit.TryGetValue(key, out var unit)) return Word(key, v.Cond[key]);
            string n = v.Num[key].ToString(key == "temp" ? "0.0" : "0", CultureInfo.InvariantCulture);
            return (v.Cond[key] == "double" ? n + "+" + n : n) + " " + unit;
        }

        static string Clock(TimeSpan t) { int s = (int)Math.Round(t.TotalSeconds); return $"{s / 60}:{s % 60:00}"; }

        string LogText()
        {
            var lines = new List<string>
            {
                $"Space Patrol (Unity) · {T.Log}",
                $"{startTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)} · {Clock(endTime - startTime)} · {T.Code} {code}",
                $"{(errors >= GameRules.MaxErrors ? T.Lose : T.Win)} · {string.Format(T.Score, log.Count(x => x.Ok), log.Count)}",
                ""
            };
            foreach (var x in log)
            {
                var v = game[x.Shift][x.Index];
                string story = T.Story[v.Story] + (GameRules.Said(v) ? " + " + T.Excuse[v.Excuse] : "");
                string line = $"{x.Shift + 1}.{x.Index + 1} {v.Name} [{story}] {(x.Admit ? T.Admit : T.Deny)} {(x.Ok ? "✓" : "×")} {Clock(x.Time)}";
                if (v.Exam.Count > 0) line += $" ({string.Join(", ", v.Exam.Select(k => T.Check[k]))})";
                if (v.Question >= 0) line += $" [{D.FactNames[v.Question]}?{(Drama.WrongAnswer(v) ? " ×" : "")}]";
                if (v.Jam.Count > 0) line += $" [{D.Jammed}: {string.Join(", ", v.Jam.Select(k => T.Check[k]))}]";
                if (x.Pay == "won" || x.Pay == "full") line += " +" + T.Evidence;
                lines.Add(line);
            }
            return string.Join("\n", lines);
        }

        static E Add<E>(VisualElement parent, E child, string classes) where E : VisualElement
        {
            foreach (var c in classes.Split(' ')) if (c != "") child.AddToClassList(c);
            parent.Add(child);
            return child;
        }

        static VisualElement Box(VisualElement parent, string classes) => Add(parent, new VisualElement(), classes);

        static Label Text(VisualElement parent, string text, string classes = "")
        {
            var l = Add(parent, new Label(text), classes);
            l.pickingMode = PickingMode.Ignore;
            l.enableRichText = false;
            return l;
        }

        static Button Btn(VisualElement parent, string text, string classes, Action onClick)
        {
            var b = Add(parent, new Button(onClick) { text = text }, "btn " + classes);
            b.RemoveFromClassList(Button.ussClassName);
            return b;
        }

        static ScrollView Scroll(VisualElement parent, string classes)
        {
            var s = Add(parent, new ScrollView(ScrollViewMode.Vertical), "scroll " + classes);
            s.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            return s;
        }
    }
}
