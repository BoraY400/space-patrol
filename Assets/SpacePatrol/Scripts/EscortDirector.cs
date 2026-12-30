using System;
using System.Collections;
using UnityEngine;

namespace SpacePatrol
{
    public class EscortDirector : MonoBehaviour
    {
        [Header("Kapı ve noktalar")]
        [SerializeField] DoorController door;
        [SerializeField] Transform spawnPoint;
        [SerializeField] Transform thresholdPoint;
        [SerializeField] Transform standPoint;
        [SerializeField] Transform exitPoint;
        [SerializeField] Transform lookTarget;

        [Header("Sarı hazmat görevliler")]
        [SerializeField] SecurityGuardController doorGuard;
        [SerializeField] SecurityGuardController leftGuard;
        [SerializeField] SecurityGuardController rightGuard;

        [Header("Yakalama")]
        [SerializeField] float gripDistance = 0.74f;
        [SerializeField] float gripBehind = 0.22f;
        [SerializeField] float dragSpeed = 1.3f;
        [SerializeField] float struggleSeconds = 1.1f;
        [SerializeField] Color lockedColor = new Color(1f, 0.12f, 0.06f);
        [SerializeField] Color openColor = new Color(0.1f, 1f, 0.45f);

        Coroutine routine;
        Action done;
        SuspectController suspect;
        bool leaving;

        public DoorController Door => door;
        public bool Playing => routine != null;

        void Start() => Settle();

        public void Enter(SuspectController actor, Action onArrived) => Play(actor, onArrived, false, EnterRoutine());
        public void Approve(SuspectController actor, Color? glow, Action onGone) => Play(actor, onGone, true, ApproveRoutine(glow));
        public void Arrest(SuspectController actor, Color? glow, float seconds, Action onReveal, Action onGone) => Play(actor, onGone, true, ArrestRoutine(glow, seconds, onReveal));

        public void Skip()
        {
            if (routine == null) return;
            Cancel();
            Finish();
        }

        public void Cancel()
        {
            StopAllCoroutines();
            routine = null;
            Settle();
        }

        void Play(SuspectController actor, Action onDone, bool leaves, IEnumerator steps)
        {
            Cancel();
            suspect = actor;
            done = onDone;
            leaving = leaves;
            routine = StartCoroutine(Run(steps));
        }

        IEnumerator Run(IEnumerator steps)
        {
            yield return steps;
            routine = null;
            Settle();
            Finish();
        }

        void Settle()
        {
            door.Snap(0);
            door.SetStatus(lockedColor);
            foreach (var guard in new[] { doorGuard, leftGuard, rightGuard }) guard.ReturnToPost();
        }

        void Finish()
        {
            if (!leaving && suspect)
            {
                suspect.SetWalking(false);
                suspect.Place(standPoint.position, lookTarget.position);
            }
            Action callback = done;
            done = null;
            callback?.Invoke();
        }

        IEnumerator EnterRoutine()
        {
            suspect.Place(spawnPoint.position, thresholdPoint.position);
            suspect.SetWalking(false);
            yield return doorGuard.OperateDoor(door);
            door.SetStatus(openColor);
            while (door.Openness < 0.6f) yield return null;
            StartCoroutine(doorGuard.Direct(standPoint.position));
            yield return suspect.MoveTo(thresholdPoint.position, false, false);
            door.Close();
            yield return suspect.MoveTo(standPoint.position, false, true, lookTarget.position);
        }

        IEnumerator ApproveRoutine(Color? glow)
        {
            if (glow.HasValue)
            {
                suspect.Laugh(true);
                for (float t = 0; t < 1.7f; t += Time.deltaTime)
                {
                    suspect.SetEyeGlow(glow.Value * Mathf.SmoothStep(0, 0.8f, t / 0.6f));
                    yield return null;
                }
                suspect.Laugh(false);
            }
            StartCoroutine(doorGuard.Direct(exitPoint.position));
            yield return suspect.MoveTo(exitPoint.position, false, false);
        }

        IEnumerator ArrestRoutine(Color? glow, float seconds, Action onReveal)
        {
            const float rise = 0.9f;
            float started = Time.time;
            for (float t = 0; t < rise; t += Time.deltaTime)
            {
                if (glow.HasValue) suspect.SetEyeGlow(glow.Value * Mathf.SmoothStep(0, 1, t / rise) * (0.75f + 0.25f * Mathf.Cos(t * 40)));
                yield return null;
            }
            onReveal?.Invoke();
            suspect.Talk(seconds);
            yield return doorGuard.OperateDoor(door);
            while (door.Openness < 0.5f) yield return null;

            Vector3 side = suspect.transform.right * gripDistance;
            Vector3 centre = suspect.transform.position - suspect.transform.forward * gripBehind, front = centre + suspect.transform.forward * 2;
            var left = StartCoroutine(leftGuard.RushTo(thresholdPoint.position, centre + side, front + side));
            yield return new WaitForSeconds(0.4f);
            yield return rightGuard.RushTo(thresholdPoint.position, centre - side, front - side);
            yield return left;

            suspect.SetCaptured(true);
            leftGuard.Grab(suspect, true);
            rightGuard.Grab(suspect, false);
            yield return new WaitForSeconds(struggleSeconds);
            while (Time.time - started < rise + seconds) yield return null;
            yield return Drag();
        }

        IEnumerator Drag()
        {
            Vector3 centre = suspect.transform.position;
            Quaternion facing = suspect.transform.rotation;
            var team = new CharacterMover[] { suspect, leftGuard, rightGuard };
            foreach (var member in team) member.SetWalking(true, 0.75f);
            Quaternion toDoor = CharacterMover.Heading(thresholdPoint.position - centre);
            while (Quaternion.Angle(facing, toDoor) > 1)
            {
                facing = Quaternion.RotateTowards(facing, toDoor, 150 * Time.deltaTime);
                Arrange(centre, facing);
                yield return null;
            }
            foreach (var member in team) member.SetWalking(true, 1);
            foreach (var point in new[] { thresholdPoint.position, spawnPoint.position })
            {
                while ((point - centre).sqrMagnitude > 0.002f)
                {
                    facing = Quaternion.RotateTowards(facing, CharacterMover.Heading(point - centre), 120 * Time.deltaTime);
                    centre = Vector3.MoveTowards(centre, point, dragSpeed * Time.deltaTime);
                    Arrange(centre, facing);
                    yield return null;
                }
                if (point == thresholdPoint.position) StartCoroutine(CloseBehind());
            }
        }

        IEnumerator CloseBehind()
        {
            yield return new WaitForSeconds(0.9f);
            door.Close();
        }

        void Arrange(Vector3 centre, Quaternion facing)
        {
            float narrow = 1 - Mathf.Clamp01((Mathf.Abs(centre.z - thresholdPoint.position.z - 0.4f) - 0.5f) / 0.8f);
            float side = Mathf.Lerp(gripDistance, 0.3f, narrow), stagger = 0.4f * narrow;
            Vector3 right = facing * Vector3.right, ahead = facing * Vector3.forward;
            suspect.transform.SetPositionAndRotation(centre, facing);
            leftGuard.transform.SetPositionAndRotation(centre + right * side + ahead * (stagger - gripBehind), facing);
            rightGuard.transform.SetPositionAndRotation(centre - right * side - ahead * (stagger + gripBehind), facing);
        }
    }
}
