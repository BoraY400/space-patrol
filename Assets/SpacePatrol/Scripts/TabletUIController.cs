using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using static SpacePatrol.UiKit;

namespace SpacePatrol
{
    public class TabletUIController : MonoBehaviour
    {
        [SerializeField] GameManager game;
        [SerializeField] TabletController tablet;
        [SerializeField] float scale = 1.6f;

        VisualElement root, file, report, tools, page;
        int tab;

        static GameTexts T => Lang.T;
        static DramaTexts D => Lang.D;
        static CheckpointTexts C => Lang.C;
        Visitor Case => game.Suspect.Case;
        int Level => game.Shifts.Level;

        void Awake()
        {
            root = Canvas(transform, "Tablet Arayüzü", 1, panel =>
            {
                panel.scaleMode = PanelScaleMode.ConstantPixelSize;
                panel.scale = scale;
                panel.targetTexture = tablet.Texture;
                panel.clearColor = true;
                panel.colorClearValue = new Color(0.05f, 0.11f, 0.15f);
                panel.SetScreenToPanelSpaceFunction(tablet.ScreenToPanel);
            }, "tablet");
        }

        void OnEnable()
        {
            Lang.Changed += Draw;
            game.StateChanged += OnState;
            game.CaseChanged += Refresh;
        }

        void OnDisable()
        {
            Lang.Changed -= Draw;
            game.StateChanged -= OnState;
            game.CaseChanged -= Refresh;
        }

        void OnState(GameState last, GameState next)
        {
            if (next != GameState.Inspection)
            {
                Draw();
                return;
            }
            tab = 0;
            tablet.Wake();
            Draw();
        }

        void Draw()
        {
            root.Clear();
            file = null;
            if (game.State != GameState.Inspection) return;
            file = Box(root, "file");
            var body = Box(root, "tablet-body");
            report = Box(body, "tablet-report");
            page = Box(body, "tablet-page");
            DrawPage();
            Refresh();
        }

        void Refresh()
        {
            if (file == null || game.State != GameState.Inspection) return;
            DrawFile();
            DrawReport();
            if (tab == 0) DrawPage();
            KeepKeyboardOut();
        }

        void KeepKeyboardOut() => root.Query<Button>().ForEach(b => b.focusable = false);

        void DrawFile()
        {
            var suspect = game.Suspect;
            file.Clear();
            var who = Box(file, "file-name");
            Text(who, $"{C.Identity} · No {suspect.idNumber}", "mono soft");
            Text(who, suspect.fullName, "title");
            Field(C.Origin, D.Facts[suspect.storyId][0], "");
            Field(C.Kind, C.Human, "");
            Field(C.Job, D.Facts[suspect.storyId][2], "");
            Field(C.Risk, C.Risks[(int)suspect.risk], "risk" + (int)suspect.risk);
            Btn(file, C.Lower, "lower", tablet.Lower);
        }

        void Field(string label, string value, string tone)
        {
            var box = Box(file, "field " + tone);
            Text(box, label, "soft");
            Text(box, value, "strong");
        }

        void DrawReport()
        {
            var v = Case;
            report.Clear();
            Text(report, T.Report, "head caption");
            Text(report, $"{T.Claim}: {T.Story[v.Story]}", "mono-strong claim");
            if (GameRules.Said(v)) Text(report, $"{T.ExcuseLabel}: {T.Excuse[v.Excuse]}", "mono-strong claim");
            if (v.Question >= 0)
            {
                var said = Row(report, "row said", () => game.ToggleMark(Drama.AnswerKey));
                said.EnableInClassList("mark", game.Marks.Contains(Drama.AnswerKey));
                Text(said, $"{D.Answer} ({D.FactNames[v.Question]})", "mono c1");
                Text(said, CaseText.Answer(v), "mono-strong quote");
            }
            var head = Box(report, "row top");
            for (int i = 0; i < 3; i++) Text(head, T.Columns[i], "head c" + (i + 1));
            foreach (var k in GameRules.ReportKeys(Level))
            {
                string key = k;
                var row = Row(report, "row", () => game.ToggleMark(key));
                bool jammed = v.Jam.Contains(k);
                row.EnableInClassList("jam", jammed);
                row.EnableInClassList("mark", game.Marks.Contains(k));
                row.SetEnabled(!jammed);
                Text(row, T.Check[k], "mono c1");
                Text(row, CaseText.Shown(v, k), "mono-strong c2");
                Text(row, CaseText.Normal(k), "mono c3");
            }
            Text(report, T.TapHint, "tap");
            var marks = Box(report, "marks");
            if (game.Marks.Count == 0) Text(marks, T.NoMarks);
            else
            {
                Text(marks, T.Marked + ":", "strong");
                Text(marks, string.Join(" · ", game.Marks.Select(k => CaseText.Mark(v, k))));
            }
        }

        void DrawPage()
        {
            page.Clear();
            var tabs = Box(page, "tabs");
            var names = new[] { C.InspectTab }.Concat(T.Tabs).ToArray();
            for (int i = 0; i < names.Length; i++)
            {
                int t = i;
                Btn(tabs, names[i], (i == tab ? "on " : "") + (i == names.Length - 1 ? "last" : ""), () => { tab = t; DrawPage(); });
            }
            if (tab == 0) DrawTools();
            else DrawBook(Scroll(page, ""));
            KeepKeyboardOut();
        }

        void DrawTools()
        {
            var v = Case;
            tools = Box(page, "tools");
            var top = Box(tools, "line");
            Text(top, $"{T.Pool}: {game.ChecksLeft}/{GameRules.MaxChecks}", "head pool");
            for (int i = 0; i < GameRules.MaxChecks; i++) Box(top, i < game.ChecksLeft ? "dot on" : "dot");
            var areas = Box(tools, "tool-areas");
            foreach (var k in GameRules.ManualKeys(Level))
            {
                string key = k;
                Btn(areas, C.Exams[k], "", () => game.RequestExam(key)).SetEnabled(game.ChecksLeft > 0 && !v.Exam.Contains(k) && game.CanInspect);
            }
            Text(tools, D.AskTitle, "head pool ask-title");
            for (int i = 0; i < Drama.Questions; i++)
            {
                int question = i;
                Btn(tools, D.Questions[i], "question" + (v.Question == i ? " on" : ""), () => game.Ask(question)).SetEnabled(v.Question < 0 && game.CanInspect);
            }
            Text(tools, C.InspectHint, "hint");
            var photos = Box(tools, "photos");
            foreach (var k in v.Exam)
            {
                string key = k;
                var shot = Row(photos, "exam", () => game.ToggleMark(key));
                shot.EnableInClassList("mark", game.Marks.Contains(k));
                Box(shot, "pic").style.backgroundImage = Art.Load($"exam_{k}_{v.Cond[k]}");
                Text(shot, $"{T.ExamTitle[k]}: {CaseText.Word(k, v.Cond[k])}", "strong");
            }
        }

        void DrawBook(VisualElement list)
        {
            var v = Case;
            if (tab == 1)
            {
                var now = Item(list, true);
                Text(now, T.Now, "now");
                StoryItem(now, GameRules.GetStory(v.Story));
                if (GameRules.Said(v)) ExcuseItem(now, GameRules.GetExcuse(v.Excuse));
                foreach (var s in GameRules.Stories.Where(s => s.Shift <= Level && s.Id != v.Story)) StoryItem(Item(list), s);
            }
            if (tab == 2)
                foreach (var e in GameRules.Excuses.Where(e => e.Shift <= Level)) ExcuseItem(Item(list, GameRules.Said(v) && v.Excuse == e.Id), e);
            if (tab == 3)
                foreach (var a in GameRules.AllSpecies.Where(a => a.Shift <= Level))
                {
                    var it = Item(list);
                    Text(it, T.Species[a.Id][0], "head name");
                    Text(it, T.Species[a.Id][1]);
                    Text(it, $"{T.May} {CaseText.Of(a.Signs, Level)}");
                    Text(it, $"{T.Tell} {CaseText.Of(a.Tell)}.", "strong");
                    Text(it, string.Format(T.ButInnocent, T.Excuse[a.Excuse]));
                }
            if (tab == 4)
                foreach (var r in C.Rules) Text(Item(list), r);
        }

        static VisualElement Item(VisualElement parent, bool selected = false) => Box(parent, selected ? "item sel" : "item");

        void StoryItem(VisualElement parent, Story s)
        {
            Text(parent, T.Story[s.Id], "head name");
            Text(parent, s.Id == "none" ? T.Nothing : $"{T.Must} {CaseText.Of(s.Traces, Level)}");
            Text(parent, CaseText.Facts(s.Id), "facts");
        }

        void ExcuseItem(VisualElement parent, Excuse e)
        {
            Text(parent, T.Excuse[e.Id], "head name");
            Text(parent, $"{T.Hand} {CaseText.Of(e.Hand)}");
            Text(parent, $"{T.OnReport} {CaseText.Of(e.Report)}");
        }
    }
}
