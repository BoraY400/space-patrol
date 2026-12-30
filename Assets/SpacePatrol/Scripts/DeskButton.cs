using System;
using UnityEngine;

namespace SpacePatrol
{
    public class DeskButton : MonoBehaviour
    {
        [SerializeField] Transform cap;
        [SerializeField] Renderer capRenderer;
        [SerializeField] int glowMaterialIndex;
        [SerializeField] Transform labelPoint;
        [SerializeField] Vector3 pressDirection = Vector3.down;
        [SerializeField] float pressDepth = 0.007f;
        [SerializeField] float radius = 0.06f;
        [SerializeField, ColorUsage(false, true)] Color glow = Color.green;
        [SerializeField] SoundBox sound;

        static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

        MaterialPropertyBlock block;
        Vector3 rest;
        float push, light;

        public event Action Pressed;

        public bool Interactable { get; set; }
        public bool Hovered { get; set; }
        public Vector3 LabelPosition => labelPoint.position;

        void Awake()
        {
            block = new MaterialPropertyBlock();
            rest = cap.position;
        }

        public bool Hit(Ray ray) => Vector3.Cross(ray.direction, rest - ray.origin).magnitude < radius;

        public void Press()
        {
            if (!Interactable) return;
            push = 1;
            if (sound) sound.Click();
            Pressed?.Invoke();
        }

        void Update()
        {
            push = Mathf.MoveTowards(push, 0, Time.deltaTime * 3.2f);
            cap.position = rest + pressDirection.normalized * pressDepth * Mathf.Sin(Mathf.Clamp01(push) * Mathf.PI);
            float wanted = !Interactable ? 0.06f : Hovered ? 1.5f : 0.55f + 0.1f * Mathf.Sin(Time.time * 2.4f);
            light = Mathf.Lerp(light, wanted, 1 - Mathf.Exp(-10 * Time.deltaTime));
            block.SetColor(EmissionColor, glow * light);
            capRenderer.SetPropertyBlock(block, glowMaterialIndex);
        }
    }
}
