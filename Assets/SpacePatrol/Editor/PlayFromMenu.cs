using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
static class PlayFromMenu
{
    static PlayFromMenu()
    {
        EditorApplication.playModeStateChanged -= Choose;
        EditorApplication.playModeStateChanged += Choose;
    }

    static void Choose(PlayModeStateChange change)
    {
        if (change != PlayModeStateChange.ExitingEditMode) return;
        bool game = SceneManager.GetActiveScene().path == StageBuilder.ScenePath;
        EditorSceneManager.playModeStartScene = game ? AssetDatabase.LoadAssetAtPath<SceneAsset>(StageBuilder.MenuPath) : null;
    }
}
