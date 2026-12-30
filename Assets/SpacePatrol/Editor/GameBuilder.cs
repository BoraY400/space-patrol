using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

[InitializeOnLoad]
static class GameBuilder
{
    const string Folder = "Builds/SpacePatrol-Windows";
    const string Request = "Logs/build-istegi.txt";
    const string Result = "Logs/build-sonucu.txt";

    static GameBuilder()
    {
        if (!Application.isBatchMode && File.Exists(Request)) EditorApplication.update += WaitAndBuild;
    }

    static void WaitAndBuild()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode) return;
        EditorApplication.update -= WaitAndBuild;
        if (!File.Exists(Request)) return;
        File.Delete(Request);
        Build();
    }

    [MenuItem("Space Patrol/Oyunu Çıkar (Windows)")]
    static void Build()
    {
        try
        {
            if (Directory.Exists(Folder)) Directory.Delete(Folder, true);
            Directory.CreateDirectory(Folder);
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = Folder + "/SpacePatrol.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            bool ok = report.summary.result == BuildResult.Succeeded;
            if (ok)
            {
                foreach (string extra in Directory.GetDirectories(Folder, "SpacePatrol_*"))
                    if (!extra.EndsWith("_Data")) Directory.Delete(extra, true);
                if (File.Exists("ReadMe.txt")) File.Copy("ReadMe.txt", Folder + "/ReadMe.txt", true);
            }
            string errors = string.Join("\n", report.steps.SelectMany(s => s.messages)
                .Where(m => m.type == LogType.Error || m.type == LogType.Exception).Select(m => m.content));
            Finish($"{report.summary.result}\n{report.summary.totalSize} bayt\n{errors}");
        }
        catch (Exception e)
        {
            Finish("Hata\n" + e);
        }
    }

    static void Finish(string text)
    {
        Directory.CreateDirectory("Logs");
        bool web = BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL);
        File.WriteAllText(Result, text + "\nWebGL modülü: " + (web ? "var" : "yok"));
        Debug.Log("Space Patrol çıktı: " + text);
    }
}
