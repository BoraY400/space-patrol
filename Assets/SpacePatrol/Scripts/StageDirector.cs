using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpacePatrol
{
    [Serializable]
    public class SkinMark
    {
        public string id;
        public Texture2D texture;
        public float gloss;
    }

    public class StageDirector : MonoBehaviour
    {
        [Header("Sahne")]
        [SerializeField] CameraRig cameraRig;
        [SerializeField] DoorController door;
        [SerializeField] PlanetView planet;
        [SerializeField] Transform deskPlanetAnchor;
        [SerializeField] Transform bayPlanetAnchor;
        [SerializeField] Transform eyeTarget;
        [SerializeField] ReflectionProbe[] probes;

        [Header("Karakterler")]
        [SerializeField] SuspectController[] women;
        [SerializeField] SuspectController[] men;
        [SerializeField] SkinMark[] marks;

        [Header("Karar tepkisi")]
        [SerializeField] Light reactionLight;
        [SerializeField] Color rightColor = new Color(0.15f, 1f, 0.55f);
        [SerializeField] Color wrongColor = new Color(1f, 0.12f, 0.06f);
        [SerializeField] float reactionIntensity = 9f;

        [Header("Maske ve sabotaj")]
        [SerializeField] SoundBox sound;
        [SerializeField] float eyeGlow = 7f;
        [SerializeField, Range(0, 1)] float sabotagePower = 0.6f;

        static readonly int ScanHeight = Shader.PropertyToID("_ScanHeight");
        static readonly int ScanColor = Shader.PropertyToID("_ScanColor");

        static readonly Dictionary<string, Color> EyeColors = new Dictionary<string, Color>
        {
            { "vesk", new Color(0.25f, 0.75f, 1f) },
            { "oruun", new Color(1f, 0.38f, 0.06f) },
            { "thal", new Color(1f, 0.12f, 0.45f) },
            { "moru", new Color(0.35f, 1f, 0.25f) },
            { "zhel", new Color(0.62f, 0.35f, 1f) }
        };

        SuspectController actor;
        PowerGrid power;
        Coroutine scan, alarm, powerSound;

        void Awake()
        {
            Shader.SetGlobalColor(ScanColor, Color.clear);
            reactionLight.intensity = 0;
            power = gameObject.AddComponent<PowerGrid>();
            power.Collect(reactionLight, door);
        }

        IEnumerator Start()
        {
            yield return null;
            foreach (var p in probes) p.RenderProbe();
        }

        public void ShowBay(int site)
        {
            Clear();
            power.Restore();
            sound.Silence();
            cameraRig.Show(false);
            planet.Show(site, bayPlanetAnchor);
        }

        public SuspectController Spawn(SuspectData data, int site)
        {
            Clear();
            power.Restore();
            cameraRig.Show(true);
            planet.Show(site, deskPlanetAnchor);
            var cast = data.female ? women : men;
            actor = Instantiate(cast[data.castIndex % cast.Length], transform);
            actor.Setup(data, Array.Find(marks, m => m.id == data.Case.Cond["skin"]), eyeTarget);
            return actor;
        }

        public void Clear()
        {
            if (scan != null) StopCoroutine(scan);
            scan = null;
            StopPowerSound();
            Shader.SetGlobalColor(ScanColor, Color.clear);
            if (actor) Destroy(actor.gameObject);
            actor = null;
        }

        public Color EyeColor(string species) => EyeColors[species] * eyeGlow;

        public void SetSabotage(bool active) => power.SetLevel(active ? sabotagePower : 1);

        public void Outage(float delay)
        {
            power.Outage(delay);
            powerSound = StartCoroutine(After(delay, sound.PowerDown));
        }

        void StopPowerSound()
        {
            if (powerSound != null) StopCoroutine(powerSound);
            powerSound = null;
        }

        public void Hush() => sound.Silence();

        public void Speak(SuspectController speaker, float seconds, bool alien)
        {
            if (!speaker) return;
            speaker.Talk(seconds);
            sound.Speak(seconds, speaker.Pitch, alien);
        }

        public void React(bool bad) => StartCoroutine(Flash(bad ? wrongColor : rightColor));

        public void StartAlarm()
        {
            StopAlarm();
            StopPowerSound();
            power.SetLevel(0.45f);
            sound.Alarm(18);
            alarm = StartCoroutine(AlarmLoop());
        }

        public void StopAlarm()
        {
            if (alarm != null) StopCoroutine(alarm);
            alarm = null;
            reactionLight.intensity = 0;
            sound.Silence();
        }

        public void Scan()
        {
            if (scan != null) StopCoroutine(scan);
            scan = StartCoroutine(ScanRoutine());
        }

        static IEnumerator After(float delay, Action action)
        {
            yield return new WaitForSeconds(delay);
            action();
        }

        IEnumerator AlarmLoop()
        {
            reactionLight.color = wrongColor;
            for (float t = 0; ; t += Time.deltaTime)
            {
                reactionLight.intensity = reactionIntensity * Mathf.Pow(0.5f - 0.5f * Mathf.Cos(t * 2 * Mathf.PI / 0.8f), 2);
                yield return null;
            }
        }

        IEnumerator ScanRoutine()
        {
            var color = new Color(0.25f, 0.95f, 1f, 1f);
            for (float t = 0; t < 1; t += Time.deltaTime / 1.3f)
            {
                Shader.SetGlobalFloat(ScanHeight, Mathf.Lerp(1.95f, 0.7f, Mathf.SmoothStep(0, 1, t)));
                color.a = 1.6f * Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI);
                Shader.SetGlobalColor(ScanColor, color);
                yield return null;
            }
            Shader.SetGlobalColor(ScanColor, Color.clear);
            scan = null;
        }

        IEnumerator Flash(Color color)
        {
            reactionLight.color = color;
            for (float t = 0; t < 1; t += Time.deltaTime / 1.6f)
            {
                reactionLight.intensity = reactionIntensity * (1 - t) * (0.6f + 0.4f * Mathf.Cos(t * 18));
                yield return null;
            }
            reactionLight.intensity = 0;
        }
    }
}
