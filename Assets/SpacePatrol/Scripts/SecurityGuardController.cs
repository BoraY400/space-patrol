using System.Collections;
using UnityEngine;

namespace SpacePatrol
{
    public enum GuardState { Guarding, OpeningDoor, Directing, Responding, Restraining }

    public class SecurityGuardController : CharacterMover
    {
        [SerializeField] Transform post;
        [SerializeField] Transform doorPad;
        [SerializeField, Range(0, 1)] float gripWeight = 0.85f;

        static readonly int Running = Animator.StringToHash("Running");
        static readonly int Grabbing = Animator.StringToHash("Grabbing");
        static readonly int LeftSide = Animator.StringToHash("LeftSide");
        static readonly int OpenDoor = Animator.StringToHash("OpenDoor");
        static readonly int Wave = Animator.StringToHash("Wave");

        SuspectController held;
        bool onLeft;
        float grip;
        int armLayer = -1;

        public GuardState State { get; private set; }

        void Awake()
        {
            Anim.applyRootMotion = false;
            armLayer = Anim.GetLayerIndex("Arms");
        }

        public void ReturnToPost()
        {
            Release();
            StopAllCoroutines();
            SetRunning(false);
            SetWalking(false);
            State = GuardState.Guarding;
            if (post) transform.SetPositionAndRotation(post.position, post.rotation);
        }

        public IEnumerator OperateDoor(DoorController door)
        {
            State = GuardState.OpeningDoor;
            if (doorPad) yield return Turn(doorPad.position);
            Anim.SetTrigger(OpenDoor);
            yield return new WaitForSeconds(0.7f);
            door.Open();
        }

        public IEnumerator Direct(Vector3 toward)
        {
            State = GuardState.Directing;
            yield return Turn(toward);
            Anim.SetTrigger(Wave);
            yield return new WaitForSeconds(1.6f);
            if (post) yield return Turn(post.position + post.forward);
            State = GuardState.Guarding;
        }

        public IEnumerator RushTo(Vector3 through, Vector3 target, Vector3 lookAt)
        {
            State = GuardState.Responding;
            yield return MoveTo(through, true, false);
            yield return MoveTo(target, true, true, lookAt);
        }

        public void Grab(SuspectController suspect, bool suspectOnLeft)
        {
            State = GuardState.Restraining;
            held = suspect;
            onLeft = suspectOnLeft;
            Anim.SetBool(LeftSide, suspectOnLeft);
            Anim.SetBool(Grabbing, true);
        }

        public void Release()
        {
            held = null;
            Anim.SetBool(Grabbing, false);
        }

        protected override void SetRunning(bool value) => Anim.SetBool(Running, value);

        void Update()
        {
            grip = Mathf.MoveTowards(grip, held ? 1 : 0, Time.deltaTime * 4);
            if (armLayer > 0) Anim.SetLayerWeight(armLayer, Mathf.SmoothStep(0, 1, grip));
        }

        void OnAnimatorIK(int layer)
        {
            if (layer != Mathf.Max(0, armLayer)) return;
            Hold(AvatarIKGoal.LeftHand, HumanBodyBones.LeftUpperArm, 0.62f, onLeft);
            Hold(AvatarIKGoal.RightHand, HumanBodyBones.RightUpperArm, 0.62f, !onLeft);
        }

        void Hold(AvatarIKGoal goal, HumanBodyBones own, float reach, bool near)
        {
            float weight = held ? grip * gripWeight : 0;
            Anim.SetIKPositionWeight(goal, weight);
            if (!held || weight <= 0) return;
            Transform upper = held.Bone(onLeft ? HumanBodyBones.RightUpperArm : HumanBodyBones.LeftUpperArm);
            Transform lower = held.Bone(onLeft ? HumanBodyBones.RightLowerArm : HumanBodyBones.LeftLowerArm);
            Vector3 target = Vector3.Lerp(upper.position, lower.position, near ? 0.55f : 1.25f);
            Vector3 shoulder = Bone(own).position;
            Vector3 toHand = Vector3.ClampMagnitude(target - shoulder, reach);
            Anim.SetIKPosition(goal, shoulder + toHand - toHand.normalized * 0.07f);
        }
    }
}
