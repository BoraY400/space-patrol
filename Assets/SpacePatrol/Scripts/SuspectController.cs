using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace SpacePatrol
{
    [Serializable]
    public class FacePoint
    {
        public Transform bone;
        public Vector3 teeth;
        public Vector3 tongue;
        public float tongueTilt;
        [NonSerialized] public Vector3 rest;
        [NonSerialized] public Quaternion restRotation;
    }

    public class SuspectController : CharacterMover
    {
        public const float ExamSeconds = 3.4f;

        [SerializeField] Renderer body;
        [SerializeField] int headMaterialIndex = 1;
        [SerializeField] int handMaterialIndex;
        [SerializeField] Texture2D nailMap;
        [SerializeField] Transform jaw;
        [SerializeField] Transform[] upperLids;
        [SerializeField] Transform[] lowerLids;
        [SerializeField] FacePoint[] face;
        [SerializeField] float jawTalk = 7f;
        [SerializeField] float jawTeeth = 1.5f;
        [SerializeField] float jawTongue = 15f;
        [SerializeField] float lidTravel = 0.0085f;

        static readonly int Talking = Animator.StringToHash("Talking");
        static readonly int Nervous = Animator.StringToHash("Nervous");
        static readonly int Laughing = Animator.StringToHash("Laughing");
        static readonly int Captured = Animator.StringToHash("Captured");
        static readonly int MarkMap = Shader.PropertyToID("_MarkMap");
        static readonly int MarkGloss = Shader.PropertyToID("_MarkGloss");
        static readonly int Pupil = Shader.PropertyToID("_Pupil");
        static readonly int EyeGlow = Shader.PropertyToID("_EyeGlow");
        static readonly int TeethMode = Shader.PropertyToID("_TeethMode");
        static readonly int TongueMode = Shader.PropertyToID("_TongueMode");
        static readonly int NailMap = Shader.PropertyToID("_NailMap");
        static readonly int NailMode = Shader.PropertyToID("_NailMode");

        MaterialPropertyBlock headBlock, handBlock;
        Transform lookTarget;
        Quaternion jawRest;
        Vector3[] upperRest, lowerRest;
        float talkUntil, nextBlink, blinkStart = -10, jawOpen, lookWeight, examStart = -10, teethPose, tonguePose;
        string exam;
        bool captured;

        public SuspectData Data { get; private set; }
        public float Pitch { get; private set; }

        void Awake()
        {
            Anim.applyRootMotion = false;
            if (jaw) jawRest = jaw.localRotation;
            upperRest = Rest(upperLids);
            lowerRest = Rest(lowerLids);
            foreach (var point in face ?? Array.Empty<FacePoint>())
            {
                if (!point.bone) continue;
                point.rest = point.bone.localPosition;
                point.restRotation = point.bone.localRotation;
            }
            nextBlink = Time.time + 1;
        }

        static Vector3[] Rest(Transform[] items)
        {
            if (items == null) return Array.Empty<Vector3>();
            var result = new Vector3[items.Length];
            for (int i = 0; i < items.Length; i++) result[i] = items[i].localPosition;
            return result;
        }

        public void Setup(SuspectData data, SkinMark mark, Transform eyes)
        {
            Data = data;
            lookTarget = eyes;
            Pitch = (data.female ? 205 : 118) * (0.9f + 0.05f * (data.castIndex % 5));
            var cond = data.Case.Cond;
            string pupils = cond["pupils"], teeth = cond["teeth"], nails = cond["nails"];
            headBlock = new MaterialPropertyBlock();
            headBlock.SetTexture(MarkMap, mark != null && mark.texture ? mark.texture : Clear);
            headBlock.SetFloat(MarkGloss, mark != null ? mark.gloss : 0);
            headBlock.SetFloat(Pupil, pupils == "slit" ? 1 : pupils == "wide" ? 2 : 0);
            headBlock.SetFloat(TeethMode, teeth == "stain" ? 1 : teeth == "glass" ? 2 : 0);
            headBlock.SetFloat(TongueMode, cond["tongue"] == "violet" ? 1 : 0);
            handBlock = headMaterialIndex == handMaterialIndex ? headBlock : new MaterialPropertyBlock();
            handBlock.SetTexture(NailMap, nailMap ? nailMap : Texture2D.blackTexture);
            handBlock.SetFloat(NailMode, nails == "blue" ? 1 : nails == "metal" ? 2 : 0);
            body.SetPropertyBlock(headBlock, headMaterialIndex);
            body.SetPropertyBlock(handBlock, handMaterialIndex);
        }

        static Texture2D clear;
        static Texture2D Clear
        {
            get
            {
                if (clear) return clear;
                clear = new Texture2D(1, 1);
                clear.SetPixel(0, 0, Color.clear);
                clear.Apply();
                return clear;
            }
        }

        public void SetEyeGlow(Color color)
        {
            if (headBlock == null) return;
            headBlock.SetColor(EyeGlow, color);
            body.SetPropertyBlock(headBlock, headMaterialIndex);
        }

        public void Talk(float seconds)
        {
            talkUntil = Time.time + seconds;
            Anim.SetBool(Nervous, Data.Case.Line % 2 == 0);
        }

        public void ShowExam(string area)
        {
            talkUntil = 0;
            exam = area;
            examStart = Time.time;
            Anim.SetTrigger(TriggerOf(area));
        }

        public static string TriggerOf(string area) => "Show" + char.ToUpperInvariant(area[0]) + area.Substring(1);

        public Vector3 ExamPoint(string area)
        {
            Transform head = Bone(HumanBodyBones.Head);
            if (area == "teeth" || area == "tongue") return head.position + transform.forward * 0.09f + Vector3.up * 0.03f;
            if (area == "hair") return head.position + transform.forward * 0.05f + Vector3.up * 0.13f;
            return (Bone(HumanBodyBones.LeftMiddleProximal).position + Bone(HumanBodyBones.RightMiddleProximal).position) * 0.5f + Vector3.up * 0.04f;
        }

        public void Laugh(bool value) => Anim.SetBool(Laughing, value);

        public void SetCaptured(bool value)
        {
            captured = value;
            Anim.SetBool(Captured, value);
        }

        void Update()
        {
            Anim.SetBool(Talking, Time.time < talkUntil && !captured);
            bool bowed = exam == "hair" && Time.time - examStart < ExamSeconds;
            lookWeight = Mathf.MoveTowards(lookWeight, captured || bowed ? 0 : IsWalking ? 0.25f : 0.85f, Time.deltaTime * 2.2f);
            if (Time.time < nextBlink) return;
            blinkStart = Time.time;
            nextBlink = Time.time + Random.Range(1.8f, 5f);
        }

        void OnAnimatorIK(int layer)
        {
            if (!lookTarget || layer > 0) return;
            Anim.SetLookAtPosition(lookTarget.position);
            Anim.SetLookAtWeight(lookWeight, 0.12f, 0.75f, 0.9f, 0.6f);
        }

        void LateUpdate()
        {
            bool speaking = Time.time < talkUntil;
            float target = speaking ? Mathf.PerlinNoise(Time.time * 9f, 0.3f) * Mathf.PerlinNoise(Time.time * 3.1f, 7f) * 2.4f : 0;
            jawOpen = Mathf.Lerp(jawOpen, Mathf.Clamp01(target), 1 - Mathf.Exp(-18 * Time.deltaTime));
            float age = Time.time - examStart;
            bool open = age > 0.45f && age < ExamSeconds - 0.75f;
            teethPose = Mathf.MoveTowards(teethPose, open && exam == "teeth" ? 1 : 0, Time.deltaTime * 3.5f);
            tonguePose = Mathf.MoveTowards(tonguePose, open && exam == "tongue" ? 1 : 0, Time.deltaTime * 3.5f);
            float smoothTeeth = Mathf.SmoothStep(0, 1, teethPose), smoothTongue = Mathf.SmoothStep(0, 1, tonguePose);
            Transform head = Bone(HumanBodyBones.Head);
            Vector3 right = transform.right;
            if (jaw)
            {
                jaw.localRotation = jawRest;
                float angle = Mathf.Max(jawOpen * jawTalk, smoothTeeth * jawTeeth, smoothTongue * jawTongue);
                jaw.rotation = Quaternion.AngleAxis(angle, right) * jaw.rotation;
            }
            Quaternion turned = head.rotation * Quaternion.Inverse(headUpright);
            foreach (var point in face ?? Array.Empty<FacePoint>())
            {
                if (!point.bone) continue;
                point.bone.localPosition = point.rest;
                point.bone.localRotation = point.restRotation;
                if (point.tongueTilt != 0) point.bone.rotation = Quaternion.AngleAxis(point.tongueTilt * smoothTongue, right) * point.bone.rotation;
                Vector3 offset = point.teeth * smoothTeeth + point.tongue * smoothTongue;
                if (offset != Vector3.zero) point.bone.position += turned * offset;
            }
            float blink = Mathf.Clamp01(1 - Mathf.Abs((Time.time - blinkStart) / 0.075f - 1));
            Shift(upperLids, upperRest, -lidTravel * blink);
            Shift(lowerLids, lowerRest, lidTravel * 0.2f * blink);
        }

        [SerializeField, HideInInspector] Quaternion headUpright = Quaternion.identity;

        void Shift(Transform[] items, Vector3[] rest, float amount)
        {
            for (int i = 0; i < rest.Length; i++)
            {
                items[i].localPosition = rest[i];
                items[i].position += transform.up * amount;
            }
        }
    }
}
