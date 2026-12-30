using System;
using UnityEngine;

namespace SpacePatrol
{
    [DefaultExecutionOrder(50)]
    public class TabletController : MonoBehaviour
    {
        [SerializeField] Transform dock;
        [SerializeField] CameraRig rig;
        [SerializeField] Renderer screen;
        [SerializeField] Vector2 screenSize = new Vector2(0.30f, 0.25f);
        [SerializeField] Vector2Int resolution = new Vector2Int(1536, 1280);
        [SerializeField] float raisedDistance = 0.42f;
        [SerializeField, Range(0.5f, 1)] float raisedHeight = 0.86f;
        [SerializeField] float raiseSpeed = 2.6f;
        [SerializeField, Range(0, 2)] float brightness = 1.25f;

        static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        RenderTexture texture;
        MaterialPropertyBlock block;
        float lift;

        public event Action<bool> RaisedChanged;

        public bool Raised { get; private set; }
        public bool Available { get; private set; }
        public bool Usable => Raised && lift > 0.9f;
        public Vector3 Centre => transform.position;

        public RenderTexture Texture
        {
            get
            {
                if (texture) return texture;
                texture = new RenderTexture(resolution.x, resolution.y, 24, RenderTextureFormat.ARGB32)
                {
                    name = "Tablet Ekranı", useMipMap = true, autoGenerateMips = true, filterMode = FilterMode.Trilinear, anisoLevel = 8
                };
                texture.Create();
                return texture;
            }
        }

        void Start()
        {
            block = new MaterialPropertyBlock();
            block.SetTexture(BaseMap, Texture);
            Show(false);
        }

        void OnDestroy()
        {
            if (texture) texture.Release();
        }

        void Show(bool on)
        {
            Available = on;
            block ??= new MaterialPropertyBlock();
            block.SetTexture(BaseMap, Texture);
            block.SetColor(BaseColor, on ? Color.white * brightness : Color.black);
            screen.SetPropertyBlock(block);
        }

        public void Wake() => Show(true);

        public void Hide()
        {
            Set(false);
            lift = 0;
            Show(false);
        }

        public void Rest()
        {
            Set(false);
            Show(false);
        }

        public void Raise() { if (Available) Set(true); }
        public void Lower() => Set(false);
        public void Toggle() { if (Raised) Lower(); else Raise(); }

        void Set(bool value)
        {
            if (Raised == value) return;
            Raised = value;
            rig.MakeRoomForTablet(value);
            RaisedChanged?.Invoke(value);
        }

        void LateUpdate()
        {
            lift = Mathf.MoveTowards(lift, Raised ? 1 : 0, Time.deltaTime * raiseSpeed);
            float scale = raisedHeight * rig.HeightAt(raisedDistance) / screenSize.y;
            float halfWidth = screenSize.x * scale / (rig.HeightAt(raisedDistance) * rig.Camera.aspect);
            Vector3 near = rig.PointAt(new Vector2(0.965f - halfWidth, -0.055f), raisedDistance);
            float w = Mathf.SmoothStep(0, 1, lift);
            Vector3 arc = Vector3.up * 0.04f * Mathf.Sin(w * Mathf.PI);
            transform.SetPositionAndRotation(Vector3.Lerp(dock.position, near, w) + arc, Quaternion.Slerp(dock.rotation, rig.transform.rotation, w));
            transform.localScale = Vector3.one * Mathf.Lerp(1, scale, w);
        }

        public bool Trace(Ray ray, out Vector2 uv, float frame = 0)
        {
            uv = default;
            Vector3 origin = transform.InverseTransformPoint(ray.origin), direction = transform.InverseTransformDirection(ray.direction);
            if (Mathf.Abs(direction.z) < 0.0001f) return false;
            float t = -origin.z / direction.z;
            if (t < 0) return false;
            Vector3 hit = origin + direction * t;
            uv = new Vector2(hit.x / screenSize.x + 0.5f, hit.y / screenSize.y + 0.5f);
            float mx = frame / screenSize.x, my = frame / screenSize.y;
            return uv.x >= -mx && uv.x <= 1 + mx && uv.y >= -my && uv.y <= 1 + my;
        }

        public Vector2 ScreenToPanel(Vector2 position)
        {
            var outside = new Vector2(float.NaN, float.NaN);
            if (!Usable) return outside;
            position.y = Screen.height - position.y;
            if (!Trace(rig.Camera.ScreenPointToRay(position), out var uv)) return outside;
            return new Vector2(uv.x * resolution.x, (1 - uv.y) * resolution.y);
        }
    }
}
