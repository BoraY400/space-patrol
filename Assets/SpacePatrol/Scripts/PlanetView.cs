using System;
using UnityEngine;

namespace SpacePatrol
{
    [Serializable]
    public class PlanetSetup
    {
        public Material surface;
        public Material atmosphere;
        public bool rings;
        public Vector3 tilt;
        public Color bounce = Color.white;
    }

    public class PlanetView : MonoBehaviour
    {
        [SerializeField] Transform globe;
        [SerializeField] Renderer globeRenderer;
        [SerializeField] Renderer atmosphereRenderer;
        [SerializeField] Renderer ringRenderer;
        [SerializeField] PlanetSetup[] sites;
        [SerializeField] Transform sun;
        [SerializeField] float degreesPerSecond = 0.7f;

        static readonly int SunDirection = Shader.PropertyToID("_SunDirection");
        static readonly int PlanetSphere = Shader.PropertyToID("_PlanetSphere");
        int current;

        public Color Bounce => sites[current].bounce;

        public void Show(int site, Transform anchor)
        {
            current = Mathf.Clamp(site, 0, sites.Length - 1);
            var s = sites[current];
            transform.SetPositionAndRotation(anchor.position, Quaternion.Euler(s.tilt));
            transform.localScale = Vector3.one * anchor.localScale.x;
            globeRenderer.sharedMaterial = s.surface;
            atmosphereRenderer.sharedMaterial = s.atmosphere;
            ringRenderer.enabled = s.rings;
            Update();
        }

        void Update()
        {
            globe.Rotate(0, -degreesPerSecond * Time.deltaTime, 0, Space.Self);
            Shader.SetGlobalVector(SunDirection, -sun.forward);
            Shader.SetGlobalVector(PlanetSphere, new Vector4(transform.position.x, transform.position.y, transform.position.z, transform.lossyScale.x * 0.5f));
        }
    }
}
