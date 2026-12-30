using System;
using System.Collections;
using UnityEngine;

namespace SpacePatrol
{
    public enum DoorMotion { Slide, Rotate }

    [Serializable]
    public class DoorLeaf
    {
        public Transform transform;
        public Vector3 openOffset;
        public Vector3 openEuler;
        [NonSerialized] public Vector3 closedPosition;
        [NonSerialized] public Quaternion closedRotation;
    }

    public class DoorController : MonoBehaviour
    {
        [SerializeField] DoorMotion motion = DoorMotion.Slide;
        [SerializeField] DoorLeaf[] leaves;
        [SerializeField] float openDuration = 0.95f;
        [SerializeField] float closeDuration = 0.8f;
        [SerializeField] AnimationCurve curve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        [SerializeField] Renderer[] statusRenderers;
        [SerializeField] Light statusLight;
        [SerializeField] float statusEmission = 5f;

        static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        MaterialPropertyBlock block;
        Coroutine routine;
        bool ready;

        public float Openness { get; private set; }
        public bool Owns(Renderer item) => Array.IndexOf(statusRenderers, item) >= 0;

        void Awake() => Prepare();

        void Prepare()
        {
            if (ready) return;
            ready = true;
            block = new MaterialPropertyBlock();
            foreach (var leaf in leaves)
            {
                leaf.closedPosition = leaf.transform.localPosition;
                leaf.closedRotation = leaf.transform.localRotation;
            }
        }

        public Coroutine Open() => Move(1, openDuration);
        public Coroutine Close() => Move(0, closeDuration);

        public void Snap(float value)
        {
            Prepare();
            if (routine != null) StopCoroutine(routine);
            Apply(value);
        }

        public void SetStatus(Color color)
        {
            Prepare();
            block.SetColor(EmissionColor, color * statusEmission);
            foreach (var r in statusRenderers) r.SetPropertyBlock(block);
            if (statusLight) statusLight.color = color;
        }

        Coroutine Move(float target, float duration)
        {
            Prepare();
            if (routine != null) StopCoroutine(routine);
            routine = StartCoroutine(MoveRoutine(target, duration));
            return routine;
        }

        IEnumerator MoveRoutine(float target, float duration)
        {
            float from = Openness;
            for (float t = 0; t < 1; t += Time.deltaTime / Mathf.Max(0.01f, duration))
            {
                Apply(Mathf.Lerp(from, target, curve.Evaluate(t)));
                yield return null;
            }
            Apply(target);
            routine = null;
        }

        void Apply(float value)
        {
            Openness = value;
            foreach (var leaf in leaves)
            {
                if (motion == DoorMotion.Slide) leaf.transform.localPosition = leaf.closedPosition + leaf.openOffset * value;
                else leaf.transform.localRotation = leaf.closedRotation * Quaternion.Euler(leaf.openEuler * value);
            }
        }
    }
}
