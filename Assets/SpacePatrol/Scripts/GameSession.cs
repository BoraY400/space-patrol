using System;
using UnityEngine;

namespace SpacePatrol
{
    public static class GameSession
    {
        const string VolumeKey = "SpacePatrol.Volume", ScreenKey = "SpacePatrol.FullScreen";

        public static event Action Cleared;

        public static float Volume
        {
            get => PlayerPrefs.GetFloat(VolumeKey, 0.8f);
            set
            {
                PlayerPrefs.SetFloat(VolumeKey, Mathf.Clamp01(value));
                AudioListener.volume = Mathf.Clamp01(value);
            }
        }

        public static bool FullScreen
        {
            get => PlayerPrefs.GetInt(ScreenKey, 1) == 1;
            set
            {
                PlayerPrefs.SetInt(ScreenKey, value ? 1 : 0);
                Screen.fullScreenMode = value ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            }
        }

        public static void Clear()
        {
            Time.timeScale = 1;
            AudioListener.pause = false;
            Cursor.lockState = CursorLockMode.None;
            CursorSensor.Clear();
            Cleared?.Invoke();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Boot()
        {
            Cleared = null;
            Clear();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void ApplySettings()
        {
            AudioListener.volume = Volume;
            Screen.fullScreenMode = FullScreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        }
    }
}
