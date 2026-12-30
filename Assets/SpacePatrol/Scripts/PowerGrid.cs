using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpacePatrol
{
    public class PowerGrid : MonoBehaviour
    {
        class Glow { public Renderer Renderer; public int Index; public Color Color; }

        static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

        readonly List<(Light light, float power)> lamps = new List<(Light, float)>();
        readonly List<(ReflectionProbe probe, float power)> probes = new List<(ReflectionProbe, float)>();
        readonly List<Glow> glows = new List<Glow>();
        LightFlicker[] flickers;
        MaterialPropertyBlock block;
        Color sky, equator, ground;
        float level = 1, cut = 1, dip = 1, nextDip, applied = -1;
        Coroutine outage;

        public void Collect(Light ignored, DoorController door)
        {
            block = new MaterialPropertyBlock();
            flickers = GetComponentsInChildren<LightFlicker>();
            foreach (var lamp in GetComponentsInChildren<Light>())
                if (lamp != ignored && lamp.type != LightType.Directional && !lamp.GetComponent<LightFlicker>()) lamps.Add((lamp, lamp.intensity));
            foreach (var probe in GetComponentsInChildren<ReflectionProbe>()) probes.Add((probe, probe.intensity));
            foreach (var r in GetComponentsInChildren<Renderer>())
            {
                if (door.Owns(r)) continue;
                var materials = r.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                    if (materials[i] && (materials[i].name.StartsWith("Emit") || materials[i].name == "Screen"))
                        glows.Add(new Glow { Renderer = r, Index = i, Color = materials[i].GetColor(EmissionColor) });
            }
            sky = RenderSettings.ambientSkyColor;
            equator = RenderSettings.ambientEquatorColor;
            ground = RenderSettings.ambientGroundColor;
        }

        public void SetLevel(float value) => level = value;

        public void Outage(float delay)
        {
            Restore();
            outage = StartCoroutine(OutageRoutine(delay));
        }

        public void Restore()
        {
            if (outage != null) StopCoroutine(outage);
            outage = null;
            cut = dip = 1;
        }

        IEnumerator OutageRoutine(float delay)
        {
            yield return new WaitForSeconds(delay);
            foreach (float value in new[] { 0.3f, 1f, 0.1f, 0.7f })
            {
                cut = value;
                yield return new WaitForSeconds(0.07f);
            }
            cut = 0.02f;
            yield return new WaitForSeconds(1.5f);
            foreach (float value in new[] { 0.6f, 0.05f, 0.8f, 0.2f })
            {
                cut = value;
                yield return new WaitForSeconds(0.09f);
            }
            cut = 1;
            outage = null;
        }

        void Update()
        {
            if (level < 0.99f && Time.time > nextDip)
            {
                dip = 0.45f;
                nextDip = Time.time + Random.Range(2.5f, 7f);
            }
            dip = Mathf.MoveTowards(dip, 1, Time.deltaTime * 3);
            float power = level * cut * dip;
            if (Mathf.Abs(power - applied) > 0.002f) Apply(power);
        }

        void Apply(float power)
        {
            applied = power;
            foreach (var (light, full) in lamps) light.intensity = full * power;
            foreach (var (probe, full) in probes) probe.intensity = full * power;
            foreach (var flicker in flickers) flicker.Power = power;
            RenderSettings.ambientSkyColor = sky * power;
            RenderSettings.ambientEquatorColor = equator * power;
            RenderSettings.ambientGroundColor = ground * power;
            foreach (var glow in glows)
            {
                block.SetColor(EmissionColor, glow.Color * Mathf.Max(0.03f, power));
                glow.Renderer.SetPropertyBlock(block, glow.Index);
            }
        }
    }
}
