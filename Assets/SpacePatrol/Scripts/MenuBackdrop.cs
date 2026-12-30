using UnityEngine;

namespace SpacePatrol
{
    public class MenuBackdrop : MonoBehaviour
    {
        [SerializeField] CameraRig rig;
        [SerializeField] PlanetView planet;
        [SerializeField] Transform planetAnchor;
        [SerializeField] ReflectionProbe[] probes;
        [SerializeField, Range(0, 4)] int site = 3;

        void Start()
        {
            rig.Show(false);
            planet.Show(site, planetAnchor);
            foreach (var probe in probes) probe.RenderProbe();
        }
    }
}
