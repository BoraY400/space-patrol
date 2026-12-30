using System;
using System.Collections;
using UnityEngine;

namespace SpacePatrol
{
    public class InspectionDirector : MonoBehaviour
    {
        [SerializeField] CameraRig rig;
        [SerializeField] TabletController tablet;
        [SerializeField] float faceDistance = 0.62f;
        [SerializeField] float handDistance = 0.7f;
        [SerializeField] float hairDistance = 0.8f;
        [SerializeField] float revealDelay = 0.95f;
        [SerializeField] float readSeconds = 2.6f;

        public event Action BusyChanged;
        public event Action<string> Started;
        public event Action<string> Finished;

        public bool Busy { get; private set; }

        public void Run(SuspectController suspect, string area)
        {
            if (!Busy) StartCoroutine(Inspect(suspect, area));
        }

        IEnumerator Inspect(SuspectController suspect, string area)
        {
            bool wasRaised = tablet.Raised;
            Set(true);
            tablet.Lower();
            suspect.ShowExam(area);
            float metres = area == "hair" ? hairDistance : area == "nails" || area == "prints" ? handDistance : faceDistance;
            yield return new WaitForSeconds(0.25f);
            rig.FocusOn(() => suspect ? suspect.ExamPoint(area) : rig.transform.position + rig.transform.forward, metres);
            yield return new WaitForSeconds(revealDelay - 0.25f);
            Started?.Invoke(area);
            yield return new WaitForSeconds(readSeconds);
            rig.Release();
            yield return new WaitForSeconds(0.35f);
            Set(false);
            if (wasRaised) tablet.Raise();
            Finished?.Invoke(area);
        }

        void Set(bool value)
        {
            Busy = value;
            BusyChanged?.Invoke();
        }
    }
}
