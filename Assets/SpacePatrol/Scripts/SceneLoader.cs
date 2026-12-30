using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace SpacePatrol
{
    public class SceneLoader : MonoBehaviour
    {
        public const string Menu = "MainMenu", Game = "SpacePatrol3D";

        static SceneLoader instance;
        VisualElement veil;

        public static bool Loading => instance && instance.running;
        bool running;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Boot() => instance = null;

        public static void Load(string scene)
        {
            if (!instance)
            {
                instance = new GameObject("Sahne Yükleyici").AddComponent<SceneLoader>();
                DontDestroyOnLoad(instance.gameObject);
                instance.veil = UiKit.Ghost(UiKit.Canvas(instance.transform, "Geçiş Perdesi", 900, null), "scene-veil");
            }
            if (instance.running) return;
            instance.StartCoroutine(instance.Run(scene));
        }

        IEnumerator Run(string scene)
        {
            running = true;
            veil.pickingMode = PickingMode.Position;
            yield return Fade(0, 1);
            GameSession.Clear();
            var work = SceneManager.LoadSceneAsync(scene);
            if (work == null)
            {
                Debug.LogError("Sahne Build Settings listesinde yok: " + scene);
                veil.style.opacity = 0;
                veil.pickingMode = PickingMode.Ignore;
                running = false;
                yield break;
            }
            while (!work.isDone) yield return null;
            yield return null;
            yield return null;
            yield return Fade(1, 0);
            veil.pickingMode = PickingMode.Ignore;
            running = false;
        }

        IEnumerator Fade(float from, float to)
        {
            for (float t = 0; t < 1; t += Mathf.Min(Time.unscaledDeltaTime, 0.05f) / 0.35f)
            {
                veil.style.opacity = Mathf.Lerp(from, to, t);
                yield return null;
            }
            veil.style.opacity = to;
        }
    }
}
