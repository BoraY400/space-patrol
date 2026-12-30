using System;
using UnityEngine;

namespace SpacePatrol
{
    [RequireComponent(typeof(Camera))]
    public class CameraRig : MonoBehaviour
    {
        [Header("Duruş noktaları")]
        [SerializeField] Transform deskPose;
        [SerializeField] Transform bayPose;
        [SerializeField] float deskFieldOfView = 41f;
        [SerializeField] float bayFieldOfView = 50f;

        [Header("Kadraj")]
        [SerializeField] Vector2 openFocus = new Vector2(0, 0.4f);
        [SerializeField] Vector2 tabletFocus = new Vector2(-0.525f, 0.4f);
        [SerializeField] float shiftSpeed = 2.6f;
        [SerializeField] float sway = 0.005f;

        [Header("Yakın çekim")]
        [SerializeField] float closeUpFieldOfView = 34f;
        [SerializeField] Vector2 closeUpFocus = new Vector2(-0.42f, 0);
        [SerializeField] float closeUpSeconds = 0.6f;

        Camera cam;
        Func<Vector3> target;
        Vector3 aim;
        Vector2 focus;
        float distance, closeUp, side, sideTarget;
        bool desk;

        public Camera Camera => cam ? cam : cam = GetComponent<Camera>();

        void Awake() => focus = openFocus;

        public void Show(bool atDesk)
        {
            desk = atDesk;
            target = null;
            closeUp = 0;
            side = sideTarget = 0;
        }

        public void MakeRoomForTablet(bool value) => sideTarget = value ? 1 : 0;

        public void FocusOn(Func<Vector3> point, float metres)
        {
            if (closeUp <= 0) aim = point();
            target = point;
            distance = metres;
        }

        public void Release() => target = null;

        public Vector3 PointAt(Vector2 screen, float metres)
        {
            float tan = Mathf.Tan(Camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            Vector2 slope = screen - focus;
            return transform.TransformPoint(new Vector3(slope.x * tan * cam.aspect * metres, slope.y * tan * metres, metres));
        }

        public float HeightAt(float metres) => 2 * metres * Mathf.Tan(Camera.fieldOfView * 0.5f * Mathf.Deg2Rad);

        void LateUpdate()
        {
            Transform pose = desk ? deskPose : bayPose;
            float t = Time.time;
            Vector3 drift = new Vector3(Mathf.PerlinNoise(t * 0.23f, 0) - 0.5f, Mathf.PerlinNoise(0, t * 0.19f) - 0.5f, 0) * sway * (desk ? 1 : 6);
            Vector3 position = pose.position + pose.rotation * drift;
            Quaternion rotation = pose.rotation;
            float view = desk ? deskFieldOfView : bayFieldOfView;

            side = Mathf.MoveTowards(side, sideTarget, Time.deltaTime * shiftSpeed);
            focus = desk ? Vector2.Lerp(openFocus, tabletFocus, Mathf.SmoothStep(0, 1, side)) : Vector2.zero;

            closeUp = Mathf.MoveTowards(closeUp, target != null ? 1 : 0, Time.deltaTime / closeUpSeconds);
            if (target != null) aim = Vector3.Lerp(aim, target(), 1 - Mathf.Exp(-9 * Time.deltaTime));
            if (desk && closeUp > 0)
            {
                float w = Mathf.SmoothStep(0, 1, closeUp);
                Vector3 away = (position - aim).normalized;
                position = Vector3.Lerp(position, aim + away * distance, w);
                rotation = Quaternion.Slerp(rotation, Quaternion.LookRotation(-away), w);
                view = Mathf.Lerp(view, closeUpFieldOfView, w);
                focus = Vector2.Lerp(focus, closeUpFocus, w);
            }

            transform.SetPositionAndRotation(position, rotation);
            Camera.fieldOfView = view;
            cam.ResetProjectionMatrix();
            if (!desk) return;
            Matrix4x4 m = cam.projectionMatrix;
            m.m02 -= focus.x;
            m.m12 -= focus.y;
            cam.projectionMatrix = m;
        }
    }
}
