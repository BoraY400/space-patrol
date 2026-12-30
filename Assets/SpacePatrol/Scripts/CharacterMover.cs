using System.Collections;
using UnityEngine;

namespace SpacePatrol
{
    [RequireComponent(typeof(Animator))]
    public abstract class CharacterMover : MonoBehaviour
    {
        [SerializeField] protected float walkSpeed = 1.35f;
        [SerializeField] protected float runSpeed = 3.1f;
        [SerializeField] protected float turnSpeed = 420f;

        static readonly int Walking = Animator.StringToHash("Walking");
        static readonly int Pace = Animator.StringToHash("Pace");

        Animator animator;
        protected Animator Anim => animator ? animator : animator = GetComponent<Animator>();

        public float WalkSpeed => walkSpeed;
        public bool IsWalking { get; private set; }

        public virtual void SetWalking(bool value, float pace = 1)
        {
            IsWalking = value;
            Anim.SetBool(Walking, value);
            Anim.SetFloat(Pace, pace);
        }

        protected virtual void SetRunning(bool value) { }

        public void Place(Vector3 position, Vector3 lookAt) => transform.SetPositionAndRotation(position, Heading(lookAt - position));

        public Transform Bone(HumanBodyBones bone) => Anim.GetBoneTransform(bone);

        public IEnumerator MoveTo(Vector3 target, bool run, bool stop, Vector3? lookAt = null)
        {
            const float brake = 0.45f;
            float top = run ? runSpeed : walkSpeed;
            while (true)
            {
                Vector3 delta = target - transform.position;
                delta.y = 0;
                float distance = delta.magnitude;
                if (distance < 0.03f) break;
                float ease = stop ? Mathf.Clamp(distance / brake, 0.35f, 1) : 1;
                Quaternion wanted = stop && lookAt.HasValue && distance < brake ? Heading(lookAt.Value - transform.position) : Heading(delta);
                float facing = stop && distance < brake ? 1 : Mathf.Clamp(1 - Quaternion.Angle(transform.rotation, wanted) / 110, 0.05f, 1);
                if (run) SetRunning(true);
                else SetWalking(true, ease * Mathf.Max(0.5f, facing));
                transform.rotation = Quaternion.RotateTowards(transform.rotation, wanted, turnSpeed * Time.deltaTime);
                transform.position = Vector3.MoveTowards(transform.position, transform.position + delta, top * ease * facing * Time.deltaTime);
                yield return null;
            }
            if (!stop) yield break;
            SetRunning(false);
            SetWalking(false);
            if (lookAt.HasValue) yield return Turn(lookAt.Value);
        }

        public IEnumerator Turn(Vector3 lookAt)
        {
            Quaternion wanted = Heading(lookAt - transform.position);
            while (Quaternion.Angle(transform.rotation, wanted) > 1)
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation, wanted, turnSpeed * 0.6f * Time.deltaTime);
                yield return null;
            }
        }

        public static Quaternion Heading(Vector3 direction)
        {
            direction.y = 0;
            return direction.sqrMagnitude < 0.0001f ? Quaternion.identity : Quaternion.LookRotation(direction);
        }
    }
}
