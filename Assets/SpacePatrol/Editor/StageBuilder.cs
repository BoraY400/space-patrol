using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SpacePatrol;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class StageBuilder
{
    public const string ScenePath = "Assets/Scenes/SpacePatrol3D.unity", MenuPath = "Assets/Scenes/MainMenu.unity";
    const string Art = "Assets/SpacePatrol/Art3D/";
    const string Out = "Assets/SpacePatrol/Stage/";
    const string PipelinePath = "Assets/Settings/UniversalRP.asset";

    [MenuItem("Space Patrol/3D Sahneyi Kur")]
    public static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Sahneyi kurmadan önce oynatmayı durdur.");
            return;
        }
        foreach (var d in new[] { "Materials", "Prefabs", "Meshes", "Animators", "Settings" }) Directory.CreateDirectory(Out + d);
        AssetDatabase.Refresh();
        ImportTextures();
        var materials = Materials();
        ImportModels(materials);
        int renderer = Pipeline();
        var men = SuspectAnimator(true);
        var women = SuspectAnimator(false);
        for (int i = 1; i <= 6; i++) { Suspect("F0" + i, false, women); Suspect("M0" + i, true, men); }
        Guard("H01", GuardAnimator());
        AssetDatabase.SaveAssets();
        Scene(renderer, true);
        Scene(renderer, false);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(MenuPath, true), new EditorBuildSettingsScene(ScenePath, true), new EditorBuildSettingsScene("Assets/Scenes/SampleScene.unity", false) };
        EditorUserBuildSettings.development = false;
        EditorUserBuildSettings.allowDebugging = false;
        EditorUserBuildSettings.connectProfiler = false;
        AssetDatabase.SaveAssets();
    }

    static T Asset<T>(string path) where T : UnityEngine.Object
    {
        var a = AssetDatabase.LoadAssetAtPath<T>(path);
        if (!a) Debug.LogError("Eksik dosya: " + path);
        return a;
    }

    static void ImportTextures()
    {
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Art.TrimEnd('/') }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid), name = Path.GetFileNameWithoutExtension(path);
                if (!(AssetImporter.GetAtPath(path) is TextureImporter t) || t.userData == "sp1" || path.Contains("/Cursor/")) continue;
                bool normal = name.EndsWith("_normal");
                bool linear = name.EndsWith("_mask") || name.EndsWith("_nails") || name.EndsWith("_spec") || name.EndsWith("_gloss") || name == "clouds";
                t.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
                t.sRGBTexture = !linear && !normal;
                t.npotScale = TextureImporterNPOTScale.None;
                t.mipmapEnabled = true;
                t.filterMode = FilterMode.Trilinear;
                t.anisoLevel = 8;
                t.maxTextureSize = 4096;
                t.alphaIsTransparency = name.EndsWith("opacity_color") || name.StartsWith("mark_") || name == "rings";
                t.wrapMode = name.StartsWith("mark_") || name == "rings" ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
                t.textureCompression = path.Contains("/Space/") ? TextureImporterCompression.CompressedHQ : TextureImporterCompression.Compressed;
                t.userData = "sp1";
                t.SaveAndReimport();
            }
        }
        finally { AssetDatabase.StopAssetEditing(); }
        AssetDatabase.Refresh();
    }

    static Material Mat(string name, string shader, Action<Material> setup)
    {
        string path = Out + "Materials/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        var s = Shader.Find(shader);
        if (!s) Debug.LogError("Shader yok: " + shader);
        if (!m) { m = new Material(s); AssetDatabase.CreateAsset(m, path); }
        m.shader = s;
        setup(m);
        EditorUtility.SetDirty(m);
        return m;
    }

    static Material Metal(string name, string set, Color tint, float smoothness, float normal)
    {
        return Mat(name, "Universal Render Pipeline/Lit", m =>
        {
            m.SetColor("_BaseColor", tint);
            m.SetTexture("_BaseMap", Asset<Texture2D>(Art + $"Room/{set}_color.jpg"));
            m.SetTexture("_BumpMap", Asset<Texture2D>(Art + $"Room/{set}_normal.png"));
            m.SetTexture("_MetallicGlossMap", Asset<Texture2D>(Art + $"Room/{set}_mask.png"));
            m.SetTexture("_OcclusionMap", Asset<Texture2D>(Art + $"Room/{set}_mask.png"));
            m.SetFloat("_Smoothness", smoothness);
            m.SetFloat("_BumpScale", normal);
            m.SetFloat("_OcclusionStrength", 1);
            m.EnableKeyword("_NORMALMAP");
            m.EnableKeyword("_METALLICSPECGLOSSMAP");
            m.EnableKeyword("_OCCLUSIONMAP");
        });
    }

    static Material Glow(string name, Color color, float strength)
    {
        return Mat(name, "Universal Render Pipeline/Lit", m =>
        {
            m.SetColor("_BaseColor", Color.black);
            m.SetFloat("_Smoothness", 0.4f);
            m.SetColor("_EmissionColor", color * strength);
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        });
    }

    static Dictionary<string, Material> Materials()
    {
        var d = new Dictionary<string, Material>
        {
            ["Panel"] = Metal("Panel", "panel", new Color(0.40f, 0.44f, 0.48f), 0.52f, 1f),
            ["Dark"] = Metal("Dark", "panel", new Color(0.20f, 0.22f, 0.25f), 0.48f, 1f),
            ["Trim"] = Metal("Trim", "brushed", new Color(0.40f, 0.43f, 0.46f), 0.55f, 0.8f),
            ["Floor"] = Metal("Floor", "floor", new Color(0.36f, 0.39f, 0.42f), 0.50f, 1.1f),
            ["Hazard"] = Metal("Hazard", "hazard", new Color(0.70f, 0.68f, 0.64f), 0.45f, 1f),
            ["Pipe"] = Metal("Pipe", "brushed", new Color(0.40f, 0.25f, 0.17f), 0.50f, 0.8f),
            ["Rubber"] = Metal("Rubber", "floor", new Color(0.14f, 0.15f, 0.16f), 0.35f, 0.4f),
            ["EmitCyan"] = Glow("EmitCyan", new Color(0.12f, 0.72f, 1f), 3.2f),
            ["EmitWhite"] = Glow("EmitWhite", new Color(0.72f, 0.87f, 1f), 4f),
            ["EmitDim"] = Glow("EmitDim", new Color(1f, 0.42f, 0.10f), 2.2f),
            ["EmitSign"] = Glow("EmitSign", new Color(1f, 0.14f, 0.07f), 5f),
            ["Screen"] = Glow("Screen", new Color(0.05f, 0.30f, 0.42f), 0.7f),
            ["ButtonGreen"] = Cap("ButtonGreen", new Color(0.03f, 0.40f, 0.18f)),
            ["ButtonRed"] = Cap("ButtonRed", new Color(0.50f, 0.012f, 0.008f)),
            ["TabletBody"] = Lit("TabletBody", Art + "Desk/TabletBody", 0.2f, 0.45f),
            ["TabletGlass"] = Mat("TabletGlass", "Universal Render Pipeline/Unlit", m => m.SetColor("_BaseColor", Color.black)),
            ["H01_suit"] = Suit("H01_suit", Art + "Characters/Textures/H01_suit"),
            ["H01_gear"] = Suit("H01_gear", Art + "Characters/Textures/H01_gear"),
            ["H01_visor"] = Mat("H01_visor", "Universal Render Pipeline/Lit", m =>
            {
                m.SetColor("_BaseColor", new Color(0.05f, 0.03f, 0.012f));
                m.SetFloat("_Metallic", 0.85f);
                m.SetFloat("_Smoothness", 0.80f);
            })
        };
        for (int i = 1; i <= 6; i++)
            foreach (var g in "FM") People(d, g + "0" + i);
        return d;
    }

    static void People(Dictionary<string, Material> d, string id)
    {
        string t = Art + "Characters/Textures/" + id;
        foreach (var part in new[] { "body", "head", "opacity" })
        {
            string color = t + "_" + part + "_color" + (part == "opacity" ? ".png" : ".jpg");
            if (!File.Exists(color)) continue;
            d[id + "_" + part] = Mat(id + "_" + part, "SpacePatrol/Character", m =>
            {
                m.SetTexture("_BaseMap", Asset<Texture2D>(color));
                bool head = part == "head", hair = part == "opacity";
                if (!hair)
                {
                    m.SetTexture("_BumpMap", Asset<Texture2D>(t + "_" + part + "_normal.png"));
                    m.SetTexture("_SpecMap", Asset<Texture2D>(t + "_" + part + "_spec.jpg"));
                }
                m.SetFloat("_IsHead", head ? 1 : 0);
                m.SetVector("_TeethRect", new Vector4(0.004f, 0.108f, 0.140f, 0.268f));
                m.SetVector("_TongueRect", new Vector4(0.038f, 0.100f, 0.081f, 0.276f));
                m.SetFloat("_SmoothnessBase", head ? 0.20f : hair ? 0.24f : 0.08f);
                m.SetFloat("_SmoothnessScale", head ? 0.55f : 0.40f);
                m.SetFloat("_Subsurface", head ? 0.38f : hair ? 0.10f : 0.04f);
                m.SetFloat("_RimStrength", head ? 0.12f : hair ? 0.30f : 0.15f);
                m.SetFloat("_RimPower", head ? 3.4f : 2.6f);
                if (!hair) return;
                m.SetFloat("_Cull", 0);
                m.SetFloat("_Cutoff", 0.4f);
                m.EnableKeyword("_ALPHATEST_ON");
                m.renderQueue = (int)RenderQueue.AlphaTest;
            });
        }
    }

    static Material Cap(string name, Color color)
    {
        return Mat(name, "Universal Render Pipeline/Lit", m =>
        {
            m.SetColor("_BaseColor", color);
            m.SetFloat("_Smoothness", 0.48f);
            m.SetTexture("_EmissionMap", Asset<Texture2D>(Art + "Desk/ButtonCap_emission.png"));
            m.SetColor("_EmissionColor", color);
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        });
    }

    static Material Lit(string name, string texture, float metallic, float smoothness)
    {
        return Mat(name, "Universal Render Pipeline/Lit", m =>
        {
            m.SetColor("_BaseColor", Color.white);
            m.SetTexture("_BaseMap", Asset<Texture2D>(texture + "_color.jpg"));
            m.SetTexture("_BumpMap", Asset<Texture2D>(texture + "_normal.png"));
            m.EnableKeyword("_NORMALMAP");
            m.SetTexture("_MetallicGlossMap", Asset<Texture2D>(texture + "_mask.png"));
            m.EnableKeyword("_METALLICSPECGLOSSMAP");
            m.SetFloat("_Metallic", metallic);
            m.SetFloat("_Smoothness", smoothness);
        });
    }

    static Material Suit(string name, string texture)
    {
        return Mat(name, "SpacePatrol/Character", m =>
        {
            m.SetTexture("_BaseMap", Asset<Texture2D>(texture + "_color.jpg"));
            m.SetTexture("_BumpMap", Asset<Texture2D>(texture + "_normal.png"));
            m.SetTexture("_SpecMap", Asset<Texture2D>(texture + "_spec.jpg"));
            m.SetFloat("_IsHead", 0);
            m.SetFloat("_SmoothnessBase", 0.10f);
            m.SetFloat("_SmoothnessScale", 0.35f);
            m.SetFloat("_Subsurface", 0.1f);
            m.SetFloat("_RimStrength", 0.15f);
            m.SetFloat("_RimPower", 2.6f);
        });
    }

    static void ImportModels(Dictionary<string, Material> materials)
    {
        foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { Art.TrimEnd('/') }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid), name = Path.GetFileNameWithoutExtension(path);
            var m = (ModelImporter)AssetImporter.GetAtPath(path);
            if (m.userData == "sp3") continue;
            m.userData = "sp3";
            m.importCameras = m.importLights = m.importBlendShapes = false;
            bool room = path.Contains("/Room/") || path.Contains("/Desk/"), clip = path.Contains("/Animations/");
            m.animationType = room ? ModelImporterAnimationType.None : ModelImporterAnimationType.Human;
            if (!room) m.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            m.importAnimation = clip;
            if (!clip)
            {
                var wanted = room ? materials.Where(k => !k.Key.Contains("_") || k.Key.StartsWith("Emit")) : materials.Where(k => k.Key.StartsWith(name + "_"));
                foreach (var pair in wanted) m.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), pair.Key), pair.Value);
            }
            m.SaveAndReimport();
            if (!clip) continue;
            var clips = m.defaultClipAnimations;
            foreach (var c in clips)
            {
                c.name = name;
                c.firstFrame = 1;
                c.loopTime = !OneShot.Any(name.EndsWith);
                c.loopPose = !name.EndsWith("Walk") && !name.EndsWith("Run") && c.loopTime;
                c.lockRootRotation = true;
                c.keepOriginalOrientation = true;
                c.lockRootHeightY = true;
                c.keepOriginalPositionY = false;
                c.heightFromFeet = true;
                c.lockRootPositionXZ = !name.EndsWith("Walk") && !name.EndsWith("Run");
            }
            m.clipAnimations = clips.Take(1).ToArray();
            m.SaveAndReimport();
        }
    }

    static readonly string[] OneShot = { "ShowTeeth", "ShowNails", "ShowHair", "ShowTongue", "ShowPrints", "OpenDoor", "Wave" };

    static AnimationClip Clip(string name) => AssetDatabase.LoadAllAssetsAtPath(Art + "Animations/" + name + ".fbx").OfType<AnimationClip>().First(c => !c.name.StartsWith("__"));

    static AnimatorController NewController(string name, string[] bools, string[] triggers)
    {
        string path = Out + "Animators/" + name + ".controller";
        var a = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (a)
        {
            while (a.layers.Length > 0) a.RemoveLayer(0);
            foreach (var p in a.parameters) a.RemoveParameter(p);
            foreach (var part in AssetDatabase.LoadAllAssetsAtPath(path)) if (part && part != a) UnityEngine.Object.DestroyImmediate(part, true);
            a.AddLayer("Base Layer");
        }
        else a = AnimatorController.CreateAnimatorControllerAtPath(path);
        foreach (var b in bools) a.AddParameter(b, AnimatorControllerParameterType.Bool);
        foreach (var t in triggers) a.AddParameter(t, AnimatorControllerParameterType.Trigger);
        a.AddParameter(new AnimatorControllerParameter { name = "Pace", type = AnimatorControllerParameterType.Float, defaultFloat = 1 });
        var layers = a.layers;
        layers[0].iKPass = true;
        a.layers = layers;
        return a;
    }

    static AnimatorState State(AnimatorStateMachine sm, string name, string clip, float x, float y, bool paced = false)
    {
        var state = sm.AddState(name, new Vector3(x, y));
        state.motion = Clip(clip);
        state.iKOnFeet = false;
        state.speedParameterActive = paced;
        if (paced) state.speedParameter = "Pace";
        return state;
    }

    static void Link(AnimatorState from, AnimatorState to, float time, params (string, bool)[] when)
    {
        var t = from.AddTransition(to);
        t.hasExitTime = false;
        t.hasFixedDuration = true;
        t.duration = time;
        foreach (var (p, on) in when) t.AddCondition(on ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0, p);
    }

    static void Shot(AnimatorStateMachine sm, AnimatorState home, string name, string clip, float y, float blend)
    {
        var state = State(sm, name, clip, 800, y);
        var enter = sm.AddAnyStateTransition(state);
        enter.canTransitionToSelf = false;
        enter.hasExitTime = false;
        enter.hasFixedDuration = true;
        enter.duration = blend;
        enter.AddCondition(AnimatorConditionMode.If, 0, name);
        var back = state.AddTransition(home);
        back.hasExitTime = true;
        back.exitTime = 0.94f;
        back.hasFixedDuration = true;
        back.duration = 0.2f;
    }

    static AnimatorStateMachine ArmLayer(AnimatorController a, string name)
    {
        string path = Out + "Animators/UpperBody.mask";
        var mask = AssetDatabase.LoadAssetAtPath<AvatarMask>(path);
        if (!mask)
        {
            mask = new AvatarMask();
            AssetDatabase.CreateAsset(mask, path);
        }
        for (int i = 0; i < (int)AvatarMaskBodyPart.LastBodyPart; i++)
        {
            var part = (AvatarMaskBodyPart)i;
            mask.SetHumanoidBodyPartActive(part, part != AvatarMaskBodyPart.Root && part != AvatarMaskBodyPart.LeftLeg && part != AvatarMaskBodyPart.RightLeg && part != AvatarMaskBodyPart.LeftFootIK && part != AvatarMaskBodyPart.RightFootIK);
        }
        EditorUtility.SetDirty(mask);
        a.AddLayer(name);
        var layers = a.layers;
        layers[1].avatarMask = mask;
        layers[1].iKPass = true;
        a.layers = layers;
        return a.layers[1].stateMachine;
    }

    static AnimatorController SuspectAnimator(bool male)
    {
        string g = male ? "M_" : "F_";
        var a = NewController(male ? "Men" : "Women", new[] { "Walking", "Talking", "Nervous", "Laughing", "Captured" }, new[] { "ShowTeeth", "ShowNails", "ShowHair", "ShowTongue", "ShowPrints" });
        var sm = a.layers[0].stateMachine;
        var idle = State(sm, "Idle", g + "Breathe", 280, 0);
        var walk = State(sm, "Walk", g + "Walk", 280, -90, true);
        var talk = State(sm, "Talk", g + "Talk", 540, 60);
        var nervous = State(sm, "Nervous", g + "Nervous", 540, 130);
        var laugh = State(sm, "Laugh", g + "Laugh", 540, 200);
        sm.defaultState = idle;
        Link(idle, walk, 0.25f, ("Walking", true));
        Link(walk, idle, 0.4f, ("Walking", false));
        Link(idle, laugh, 0.35f, ("Laughing", true));
        Link(laugh, idle, 0.4f, ("Laughing", false));
        Link(idle, talk, 0.35f, ("Talking", true), ("Nervous", false), ("Walking", false));
        Link(idle, nervous, 0.35f, ("Talking", true), ("Nervous", true), ("Walking", false));
        foreach (var s in new[] { talk, nervous })
        {
            Link(s, laugh, 0.35f, ("Laughing", true));
            Link(s, idle, 0.5f, ("Talking", false));
            Link(s, walk, 0.25f, ("Walking", true));
        }
        float y = 0;
        foreach (var show in new[] { "ShowTeeth", "ShowNails", "ShowHair", "ShowTongue", "ShowPrints" }) Shot(sm, idle, show, g + show, y += 70, 0.3f);
        var arms = ArmLayer(a, "Arms");
        var free = arms.AddState("Free", new Vector3(280, 0));
        var held = State(arms, "Captured", g + "Captured", 280, 90);
        arms.defaultState = free;
        Link(free, held, 0.35f, ("Captured", true));
        Link(held, free, 0.35f, ("Captured", false));
        var layers = a.layers;
        layers[1].defaultWeight = 1;
        a.layers = layers;
        return a;
    }

    static AnimatorController GuardAnimator()
    {
        var a = NewController("Guard", new[] { "Walking", "Running", "Grabbing", "LeftSide" }, new[] { "OpenDoor", "Wave" });
        var sm = a.layers[0].stateMachine;
        var idle = State(sm, "Idle", "M_GuardIdle", 280, 0);
        var walk = State(sm, "Walk", "M_Walk", 280, -90, true);
        var run = State(sm, "Run", "M_Run", 540, -90);
        sm.defaultState = idle;
        Link(idle, run, 0.15f, ("Running", true));
        Link(idle, walk, 0.25f, ("Walking", true));
        Link(walk, idle, 0.3f, ("Walking", false));
        Link(walk, run, 0.2f, ("Running", true));
        Link(run, idle, 0.25f, ("Running", false));
        Shot(sm, idle, "OpenDoor", "M_OpenDoor", 70, 0.2f);
        Shot(sm, idle, "Wave", "M_Wave", 140, 0.2f);
        var arms = ArmLayer(a, "Arms");
        var free = arms.AddState("Free", new Vector3(280, 0));
        var right = State(arms, "Grab", "M_Grab", 200, 90);
        var left = State(arms, "GrabMirror", "M_GrabMirror", 440, 90);
        arms.defaultState = free;
        Link(free, left, 0.2f, ("Grabbing", true), ("LeftSide", true));
        Link(free, right, 0.2f, ("Grabbing", true), ("LeftSide", false));
        Link(left, free, 0.2f, ("Grabbing", false));
        Link(right, free, 0.2f, ("Grabbing", false));
        return a;
    }

    static int Pipeline()
    {
        string path = Out + "Settings/CinematicRenderer.asset";
        var data = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(path);
        if (!data)
        {
            data = ScriptableObject.CreateInstance<UniversalRendererData>();
            data.postProcessData = Asset<PostProcessData>("Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset");
            data.renderingMode = RenderingMode.ForwardPlus;
            AssetDatabase.CreateAsset(data, path);
            var ao = ScriptableObject.CreateInstance<ScreenSpaceAmbientOcclusion>();
            ao.name = "SSAO";
            AssetDatabase.AddObjectToAsset(ao, data);
            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(ao, out _, out long id);
            var so = new SerializedObject(data);
            var list = so.FindProperty("m_RendererFeatures");
            list.arraySize = 1;
            list.GetArrayElementAtIndex(0).objectReferenceValue = ao;
            var map = so.FindProperty("m_RendererFeatureMap");
            map.arraySize = 1;
            map.GetArrayElementAtIndex(0).longValue = id;
            so.ApplyModifiedPropertiesWithoutUndo();
            var aso = new SerializedObject(ao);
            aso.FindProperty("m_Settings.Intensity").floatValue = 1.8f;
            aso.FindProperty("m_Settings.Radius").floatValue = 0.22f;
            aso.FindProperty("m_Settings.DirectLightingStrength").floatValue = 0.35f;
            aso.FindProperty("m_Settings.Falloff").floatValue = 25f;
            aso.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(data);
        }
        var p = new SerializedObject(Asset<UniversalRenderPipelineAsset>(PipelinePath));
        var renderers = p.FindProperty("m_RendererDataList");
        int index = Enumerable.Range(0, renderers.arraySize).FirstOrDefault(i => renderers.GetArrayElementAtIndex(i).objectReferenceValue == data);
        if (index == 0)
        {
            index = renderers.arraySize;
            renderers.arraySize++;
            renderers.GetArrayElementAtIndex(index).objectReferenceValue = data;
        }
        void Set(string n, int v) { var q = p.FindProperty(n); if (q.propertyType == SerializedPropertyType.Boolean) q.boolValue = v != 0; else q.intValue = v; }
        Set("m_AdditionalLightShadowsSupported", 1);
        Set("m_SoftShadowsSupported", 1);
        Set("m_AdditionalLightsPerObjectLimit", 8);
        Set("m_AdditionalLightsShadowmapResolution", 4096);
        Set("m_AdditionalLightsShadowResolutionTierHigh", 2048);
        Set("m_MSAA", 4);
        Set("m_ReflectionProbeBoxProjection", 1);
        Set("m_ReflectionProbeBlending", 1);
        Set("m_ColorGradingMode", 1);
        Set("m_RequireDepthTexture", 1);
        p.FindProperty("m_ShadowDistance").floatValue = 25;
        p.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
        return index;
    }

    static GameObject Person(string id, AnimatorController controller)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(Asset<GameObject>(Art + "Characters/" + id + ".fbx"));
        go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        var animator = go.GetComponent<Animator>();
        if (!animator.avatar || !animator.avatar.isHuman) Debug.LogError("Humanoid avatar kurulamadı: " + id);
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        var skin = go.GetComponentInChildren<SkinnedMeshRenderer>();
        skin.updateWhenOffscreen = true;
        skin.quality = SkinQuality.Bone4;
        return go;
    }

    static readonly (string bone, Vector3 teeth, Vector3 tongue)[] FacePoses =
    {
        ("Face_MUpperLip", new Vector3(0, 0.008f, 0.0015f), new Vector3(0, 0.003f, 0)),
        ("Face_LUpperlip", new Vector3(-0.003f, 0.009f, 0.001f), new Vector3(0, 0.003f, 0)),
        ("Face_RUpperlip", new Vector3(0.003f, 0.009f, 0.001f), new Vector3(0, 0.003f, 0)),
        ("Face_MBottomLip", new Vector3(0, -0.007f, 0.0015f), Vector3.zero),
        ("Face_LMouthBottom", new Vector3(-0.004f, -0.008f, 0.001f), Vector3.zero),
        ("Face_RMouthBottom", new Vector3(0.004f, -0.008f, 0.001f), Vector3.zero),
        ("Face_LMouthCorner", new Vector3(-0.01f, 0.001f, -0.006f), Vector3.zero),
        ("Face_RMouthCorner", new Vector3(0.01f, 0.001f, -0.006f), Vector3.zero),
        ("Face_MTongue", Vector3.zero, new Vector3(0, 0.004f, 0.036f))
    };

    static void Suspect(string id, bool male, AnimatorController controller)
    {
        var go = Person(id, controller);
        var all = go.GetComponentsInChildren<Transform>();
        Transform Bone(string n) => all.FirstOrDefault(x => x.name == n);
        var skin = go.GetComponentInChildren<SkinnedMeshRenderer>();
        int Part(string n) => Array.FindIndex(skin.sharedMaterials, m => m && m.name.EndsWith(n));
        var so = new SerializedObject(go.AddComponent<SuspectController>());
        so.FindProperty("walkSpeed").floatValue = male ? 1.4f : 1.3f;
        so.FindProperty("body").objectReferenceValue = skin;
        so.FindProperty("headMaterialIndex").intValue = Part("_head");
        so.FindProperty("handMaterialIndex").intValue = Part("_body");
        so.FindProperty("nailMap").objectReferenceValue = Asset<Texture2D>(Art + "Characters/Textures/" + id + "_nails.png");
        so.FindProperty("jaw").objectReferenceValue = Bone("Jaw");
        so.FindProperty("headUpright").quaternionValue = Bone("Head").rotation;
        Fill(so.FindProperty("upperLids"), Bone("Face_LEyeBlinkTop"), Bone("Face_REyeBlinkTop"));
        Fill(so.FindProperty("lowerLids"), Bone("Face_LEyeBlinkBottom"), Bone("Face_REyeBlinkBottom"));
        var face = so.FindProperty("face");
        face.arraySize = FacePoses.Length;
        for (int i = 0; i < FacePoses.Length; i++)
        {
            var point = face.GetArrayElementAtIndex(i);
            point.FindPropertyRelative("bone").objectReferenceValue = Bone(FacePoses[i].bone);
            point.FindPropertyRelative("teeth").vector3Value = FacePoses[i].teeth;
            point.FindPropertyRelative("tongue").vector3Value = FacePoses[i].tongue;
            point.FindPropertyRelative("tongueTilt").floatValue = FacePoses[i].bone == "Face_MTongue" ? 35 : 0;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(go, Out + "Prefabs/" + id + ".prefab");
        AssetDatabase.ImportAsset(Out + "Prefabs/" + id + ".prefab", ImportAssetOptions.ForceUpdate);
        UnityEngine.Object.DestroyImmediate(go);
    }

    static void Guard(string id, AnimatorController controller)
    {
        var go = Person(id, controller);
        var so = new SerializedObject(go.AddComponent<SecurityGuardController>());
        so.FindProperty("walkSpeed").floatValue = 1.4f;
        so.FindProperty("runSpeed").floatValue = 3.1f;
        so.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(go, Out + "Prefabs/" + id + ".prefab");
        AssetDatabase.ImportAsset(Out + "Prefabs/" + id + ".prefab", ImportAssetOptions.ForceUpdate);
        UnityEngine.Object.DestroyImmediate(go);
    }

    static Texture2D CursorTexture(string name, bool system)
    {
        string path = Art + "Cursor/" + name + ".png";
        if (AssetImporter.GetAtPath(path) is TextureImporter t && t.userData != "cursor")
        {
            t.textureType = system ? TextureImporterType.Cursor : TextureImporterType.GUI;
            t.isReadable = true;
            t.alphaIsTransparency = true;
            t.mipmapEnabled = !system;
            t.filterMode = system ? FilterMode.Point : FilterMode.Trilinear;
            t.wrapMode = TextureWrapMode.Clamp;
            t.npotScale = TextureImporterNPOTScale.None;
            t.textureCompression = TextureImporterCompression.Uncompressed;
            t.userData = "cursor";
            t.SaveAndReimport();
        }
        return Asset<Texture2D>(path);
    }

    static void Pointer()
    {
        var go = new GameObject("Imlec");
        Wire(go.AddComponent<HardwareCursor>(), ("normal", CursorTexture("cursor_normal", true)), ("hover", CursorTexture("cursor_hover", true)), ("press", CursorTexture("cursor_press", true)));
        var drawn = go.AddComponent<CustomCursor>();
        Wire(drawn, ("normal", CursorTexture("cursor_normal_large", false)), ("hover", CursorTexture("cursor_hover_large", false)), ("press", CursorTexture("cursor_press_large", false)));
        drawn.enabled = false;
    }

    static void Wire(Component target, params (string field, UnityEngine.Object value)[] links)
    {
        var so = new SerializedObject(target);
        foreach (var (field, value) in links)
        {
            var p = so.FindProperty(field);
            if (p == null || !value) Debug.LogError($"Bağlanamadı: {target.name}.{field}");
            else p.objectReferenceValue = value;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static readonly Vector3 DockPosition = new Vector3(0.368f, 1.186f, -0.6785f), DockAngles = new Vector3(47, 7, 0), PressDirection = new Vector3(0, -0.9205f, 0.3907f);
    static readonly Vector3 ApproveLabel = new Vector3(-0.165f, 1.097f, -0.744f), AlarmLabel = new Vector3(0.045f, 1.097f, -0.744f);

    static void Fill(SerializedProperty list, params UnityEngine.Object[] items)
    {
        list.arraySize = items.Length;
        for (int i = 0; i < items.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
    }

    static Mesh Save(string name, Mesh mesh)
    {
        string path = Out + "Meshes/" + name + ".asset";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(mesh, path);
        return mesh;
    }

    static Mesh Globe()
    {
        const int w = 192, h = 96;
        var v = new List<Vector3>(); var n = new List<Vector3>(); var t = new List<Vector4>(); var u = new List<Vector2>(); var f = new List<int>();
        for (int y = 0; y <= h; y++)
            for (int x = 0; x <= w; x++)
            {
                float a = x / (float)w * Mathf.PI * 2, b = y / (float)h * Mathf.PI;
                var p = new Vector3(Mathf.Sin(b) * Mathf.Cos(a), -Mathf.Cos(b), Mathf.Sin(b) * Mathf.Sin(a));
                v.Add(p * 0.5f); n.Add(p); u.Add(new Vector2(x / (float)w, y / (float)h));
                t.Add(new Vector4(-Mathf.Sin(a), 0, Mathf.Cos(a), 1));
                if (x == w || y == h) continue;
                int i = y * (w + 1) + x;
                f.AddRange(new[] { i, i + w + 1, i + 1, i + 1, i + w + 1, i + w + 2 });
            }
        var m = new Mesh { indexFormat = IndexFormat.UInt32 };
        m.SetVertices(v); m.SetNormals(n); m.SetTangents(t); m.SetUVs(0, u); m.SetTriangles(f, 0);
        return Save("Globe", m);
    }

    static Mesh Disc()
    {
        const int s = 192;
        var v = new List<Vector3>(); var f = new List<int>();
        for (int i = 0; i <= s; i++)
        {
            float a = i / (float)s * Mathf.PI * 2;
            var p = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * 0.5f;
            v.Add(p * 0.5f); v.Add(p * 1.002f);
            if (i < s) { int k = i * 2; f.AddRange(new[] { k, k + 1, k + 2, k + 2, k + 1, k + 3 }); }
        }
        var m = new Mesh();
        m.SetVertices(v); m.SetTriangles(f, 0); m.RecalculateNormals();
        return Save("RingDisc", m);
    }

    static Mesh Cone()
    {
        const int s = 40, k = 12;
        var v = new List<Vector3>(); var n = new List<Vector3>(); var u = new List<Vector2>(); var f = new List<int>();
        for (int j = 0; j <= k; j++)
            for (int i = 0; i <= s; i++)
            {
                float a = i / (float)s * Mathf.PI * 2, y = j / (float)k, r = Mathf.Lerp(0.06f, 0.5f, y);
                v.Add(new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, y));
                n.Add(new Vector3(Mathf.Cos(a), Mathf.Sin(a), -0.44f).normalized);
                u.Add(new Vector2(i / (float)s, y));
                if (i == s || j == k) continue;
                int q = j * (s + 1) + i;
                f.AddRange(new[] { q, q + 1, q + s + 1, q + 1, q + s + 2, q + s + 1 });
            }
        var m = new Mesh();
        m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, u); m.SetTriangles(f, 0);
        return Save("BeamCone", m);
    }

    static Transform Point(Transform parent, string name, Vector3 position, Vector3 euler = default, float scale = 1)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        t.SetPositionAndRotation(position, Quaternion.Euler(euler));
        t.localScale = Vector3.one * scale;
        return t;
    }

    static Light Lamp(Transform parent, string name, LightType type, Vector3 position, Vector3 target, Color color, float intensity, float range, float angle, float inner, bool shadows)
    {
        var t = Point(parent, name, position);
        if (type != LightType.Point) t.rotation = Quaternion.LookRotation(target - position);
        var l = t.gameObject.AddComponent<Light>();
        l.type = type;
        l.color = color;
        l.intensity = intensity;
        l.range = range;
        if (type == LightType.Spot) { l.spotAngle = angle; l.innerSpotAngle = inner; }
        l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
        l.shadowStrength = 0.95f;
        var extra = l.GetUniversalAdditionalLightData();
        extra.softShadowQuality = SoftShadowQuality.High;
        if (shadows)
        {
            var so = new SerializedObject(extra);
            so.FindProperty("m_AdditionalLightsShadowResolutionTier").intValue = UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierHigh;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        return l;
    }

    static void Beam(Transform lamp, Mesh cone, Material material, float length, float width)
    {
        var g = new GameObject("Isik Huzmesi", typeof(MeshFilter), typeof(MeshRenderer));
        g.transform.SetParent(lamp, false);
        g.transform.localScale = new Vector3(width, width, length);
        g.GetComponent<MeshFilter>().sharedMesh = cone;
        var r = g.GetComponent<MeshRenderer>();
        r.sharedMaterial = material;
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.receiveShadows = false;
    }

    static Color C(float r, float g, float b) => new Color(r, g, b);

    static void Scene(int renderer, bool menu)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.skybox = Mat("SpaceSky", "SpacePatrol/SpaceSky", m =>
        {
            m.SetTexture("_Nebula", Asset<Texture2D>(Art + "Space/nebula.jpg"));
            m.SetFloat("_NebulaStrength", 1.9f);
            m.SetFloat("_Stars", 1.6f);
        });
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = C(0.030f, 0.042f, 0.060f);
        RenderSettings.ambientEquatorColor = C(0.020f, 0.030f, 0.042f);
        RenderSettings.ambientGroundColor = C(0.008f, 0.012f, 0.018f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = C(0.012f, 0.028f, 0.042f);
        RenderSettings.fogDensity = 0.045f;
        RenderSettings.reflectionIntensity = 1;

        var root = new GameObject("Sahne").transform;
        var room = (GameObject)PrefabUtility.InstantiatePrefab(Asset<GameObject>(Art + "Room/Room.fbx"));
        room.transform.SetParent(root, false);
        foreach (var r in room.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.On;
        Transform Part(string n) => room.GetComponentsInChildren<Transform>().First(t => t.name == n);

        var points = Point(root, "Noktalar", Vector3.zero);
        var spawn = Point(points, "Dogma Noktasi", new Vector3(0.72f, 0, 6.3f), new Vector3(0, 180, 0));
        var threshold = Point(points, "Kapi Esigi", new Vector3(0.62f, 0, 2.7f), new Vector3(0, 180, 0));
        var stand = Point(points, "Durma Noktasi", Vector3.zero, new Vector3(0, 180, 0));
        var deskPose = Point(points, "Masa Kamerasi", new Vector3(0, 1.50f, -1.60f));
        var exit = Point(points, "Cikis Noktasi", new Vector3(3.1f, 0, 0.25f), new Vector3(0, 90, 0));
        var doorPost = Point(points, "Kapi Gorevlisi Yeri", new Vector3(1.72f, 0, 2.3f), new Vector3(0, 200, 0));
        var doorPad = Point(points, "Kapi Paneli", new Vector3(1.55f, 1.3f, 3.1f));
        var leftPost = Point(points, "Ekip 1 Yeri", new Vector3(0.36f, 0, 7.9f), new Vector3(0, 180, 0));
        var rightPost = Point(points, "Ekip 2 Yeri", new Vector3(1.08f, 0, 8.3f), new Vector3(0, 180, 0));
        var tabletDock = Point(points, "Tablet Yuvasi", DockPosition, DockAngles);
        var bayPose = Point(points, "Pencere Kamerasi", new Vector3(-30, 1.62f, -0.4f), new Vector3(-1, 0, 0));
        var deskPlanet = Point(points, "Gezegen (Masa)", new Vector3(-27, 13, 62), default, 27);
        var bayPlanet = Point(points, "Gezegen (Pencere)", new Vector3(-24, 14, 90), default, 58);

        var camGo = new GameObject("Kamera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();
        camGo.AddComponent<AudioListener>();
        cam.nearClipPlane = 0.05f;
        cam.farClipPlane = 400;
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.allowHDR = true;
        cam.allowMSAA = true;
        var camData = cam.GetUniversalAdditionalCameraData();
        camData.SetRenderer(renderer);
        camData.renderPostProcessing = true;
        camData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        camData.dithering = true;
        var rig = camGo.AddComponent<CameraRig>();
        camGo.transform.SetPositionAndRotation(deskPose.position, deskPose.rotation);

        var lights = Point(root, "Isiklar", Vector3.zero);
        var sun = Lamp(lights, "Directional - Yildiz", LightType.Directional, new Vector3(-20, 14, -14), Vector3.zero, C(0.72f, 0.84f, 1f), 0.18f, 10, 0, 0, false);
        sun.transform.rotation = Quaternion.LookRotation(new Vector3(0.80f, -0.42f, 0.42f));
        RenderSettings.sun = sun;
        var cone = Cone();
        var beam = Mat("LightBeam", "SpacePatrol/LightBeam", m => { m.SetColor("_Color", C(0.55f, 0.82f, 1f)); m.SetFloat("_Intensity", 0.10f); });
        var warmBeam = Mat("LightBeamWarm", "SpacePatrol/LightBeam", m => { m.SetColor("_Color", C(1f, 0.55f, 0.25f)); m.SetFloat("_Intensity", 0.07f); });
        var face = new Vector3(0, 1.55f, 0);
        var key = Lamp(lights, "Spot - Ana Isik", LightType.Spot, new Vector3(-0.95f, 2.65f, -1.15f), face, C(0.93f, 0.95f, 1f), 7f, 7, 50, 14, true);
        Lamp(lights, "Spot - Dolgu", LightType.Spot, new Vector3(1.5f, 1.3f, -1.6f), face, C(0.55f, 0.66f, 0.82f), 1.8f, 6, 60, 20, false);
        var rimL = Lamp(lights, "Spot - Kenar Mavi", LightType.Spot, new Vector3(-1.5f, 2.45f, 1.35f), face, C(0.38f, 0.68f, 0.92f), 9f, 7, 50, 18, true);
        var rimR = Lamp(lights, "Spot - Kenar Turuncu", LightType.Spot, new Vector3(1.65f, 2.2f, 1.2f), face, C(1f, 0.62f, 0.38f), 6.5f, 7, 50, 18, true);
        var top = Lamp(lights, "Spot - Kapi Onu", LightType.Spot, new Vector3(0.72f, 2.95f, 2.5f), new Vector3(0.68f, 0, 2.75f), C(0.74f, 0.86f, 0.98f), 11f, 6, 74, 30, true);
        Beam(top.transform, cone, beam, 2.9f, 3.0f);
        Beam(rimR.transform, cone, warmBeam, 2.2f, 1.5f);
        Lamp(lights, "Point - Pencere", LightType.Point, new Vector3(-1.9f, 1.9f, 2.6f), default, C(0.30f, 0.60f, 1f), 1.8f, 5, 0, 0, false);
        Lamp(lights, "Point - Ekranlar", LightType.Point, new Vector3(3.2f, 1.6f, 2.5f), default, C(0.15f, 0.60f, 0.80f), 2.2f, 5, 0, 0, false);
        Lamp(lights, "Point - Koridor", LightType.Point, new Vector3(0.72f, 1.9f, 5.4f), default, C(0.75f, 0.89f, 1f), 5f, 6, 0, 0, false);
        Lamp(lights, "Point - Koridor Arka", LightType.Point, new Vector3(0.72f, 1.6f, 8.6f), default, C(0.80f, 0.92f, 1f), 9f, 7, 0, 0, false);
        var flick = Lamp(lights, "Point - Titreyen Lamba", LightType.Point, new Vector3(-2.5f, 2.6f, 0.4f), default, C(1f, 0.58f, 0.28f), 2.4f, 4.5f, 0, 0, false);
        flick.gameObject.AddComponent<LightFlicker>();
        Lamp(lights, "Spot - Pencere Odasi Sol", LightType.Spot, new Vector3(-34, 3.0f, 0.8f), new Vector3(-32.8f, 0, 3.4f), C(0.30f, 0.70f, 1f), 16f, 8, 80, 30, false);
        Lamp(lights, "Spot - Pencere Odasi Sag", LightType.Spot, new Vector3(-26, 3.0f, 0.8f), new Vector3(-27.2f, 0, 3.4f), C(1f, 0.55f, 0.26f), 9f, 8, 80, 30, false);
        Lamp(lights, "Point - Pencere Odasi", LightType.Point, new Vector3(-30, 2.7f, 3.2f), default, C(0.35f, 0.62f, 0.95f), 2.2f, 6, 0, 0, false);
        Lamp(lights, "Spot - Masa", LightType.Spot, new Vector3(0.15f, 2.65f, -0.35f), new Vector3(0.08f, 1.08f, -0.72f), C(0.86f, 0.92f, 1f), 7f, 4, 74, 26, false);
        Lamp(lights, "Spot - Kapi Gorevlisi", LightType.Spot, new Vector3(1.35f, 2.8f, 0.9f), new Vector3(1.72f, 1.2f, 2.3f), C(1f, 0.93f, 0.82f), 8f, 5, 52, 20, false);
        var reaction = Lamp(lights, "Point - Karar Tepkisi", LightType.Point, new Vector3(0.2f, 2.5f, 0.9f), default, Color.white, 0, 6, 0, 0, false);
        var status = Lamp(lights, "Point - Kapi Durumu", LightType.Point, new Vector3(0.72f, 2.32f, 3.1f), default, C(1f, 0.12f, 0.06f), 1.6f, 2.6f, 0, 0, false);

        var doorGo = new GameObject("Kapi");
        doorGo.transform.SetParent(root, false);
        var door = doorGo.AddComponent<DoorController>();
        var ds = new SerializedObject(door);
        var leaves = ds.FindProperty("leaves");
        leaves.arraySize = 2;
        for (int i = 0; i < 2; i++)
        {
            var leaf = leaves.GetArrayElementAtIndex(i);
            leaf.FindPropertyRelative("transform").objectReferenceValue = Part(i == 0 ? "DoorLeft" : "DoorRight");
            leaf.FindPropertyRelative("openOffset").vector3Value = new Vector3(i == 0 ? -0.60f : 0.60f, 0, 0);
            leaf.FindPropertyRelative("openEuler").vector3Value = new Vector3(0, i == 0 ? -95 : 95, 0);
        }
        Fill(ds.FindProperty("statusRenderers"), Part("DoorSign").GetComponent<Renderer>(), Part("DoorPad").GetComponent<Renderer>());
        ds.FindProperty("statusLight").objectReferenceValue = status;
        ds.ApplyModifiedPropertiesWithoutUndo();

        var rs = new SerializedObject(rig);
        rs.FindProperty("deskPose").objectReferenceValue = deskPose;
        rs.FindProperty("bayPose").objectReferenceValue = bayPose;
        rs.ApplyModifiedPropertiesWithoutUndo();

        var probes = new[]
        {
            Probe(root, "Yansima - Oda", new Vector3(0.4f, 1.5f, 1.2f), new Vector3(8, 3.4f, 7.4f)),
            Probe(root, "Yansima - Pencere Odasi", new Vector3(-30, 1.7f, 1.2f), new Vector3(12.6f, 3.6f, 8.6f))
        };
        var planet = Planets(root, sun.transform);
        Dust(root, new Vector3(0.2f, 1.4f, 1.2f), new Vector3(3.4f, 2.4f, 3.6f));
        Volume(root);
        Pointer();

        if (menu)
        {
            var backdrop = root.gameObject.AddComponent<MenuBackdrop>();
            Wire(backdrop, ("rig", rig), ("planet", planet), ("planetAnchor", bayPlanet));
            var bs = new SerializedObject(backdrop);
            Fill(bs.FindProperty("probes"), probes);
            bs.ApplyModifiedPropertiesWithoutUndo();
            new GameObject("Ana Menu").AddComponent<MainMenuController>();
            EditorSceneManager.SaveScene(scene, MenuPath);
            return;
        }

        var director = root.gameObject.AddComponent<StageDirector>();
        var escort = root.gameObject.AddComponent<EscortDirector>();
        var inspection = root.gameObject.AddComponent<InspectionDirector>();
        var sound = root.gameObject.AddComponent<SoundBox>();
        SecurityGuardController Officer(string label, Transform post)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(Asset<GameObject>(Out + "Prefabs/H01.prefab"));
            go.name = label;
            go.transform.SetParent(root, false);
            go.transform.SetPositionAndRotation(post.position, post.rotation);
            var officer = go.GetComponent<SecurityGuardController>();
            Wire(officer, ("post", post), ("doorPad", doorPad));
            return officer;
        }
        var doorGuard = Officer("Hazmat - Kapi Gorevlisi", doorPost);
        var leftGuard = Officer("Hazmat - Ekip 1", leftPost);
        var rightGuard = Officer("Hazmat - Ekip 2", rightPost);
        Wire(escort, ("door", door), ("spawnPoint", spawn), ("thresholdPoint", threshold), ("standPoint", stand), ("exitPoint", exit), ("lookTarget", deskPose),
            ("doorGuard", doorGuard), ("leftGuard", leftGuard), ("rightGuard", rightGuard));

        var desk = (GameObject)PrefabUtility.InstantiatePrefab(Asset<GameObject>(Art + "Desk/Desk.fbx"));
        desk.transform.SetParent(root, false);
        DeskButton Push(string part, Vector3 label, Color glow)
        {
            var cap = desk.GetComponentsInChildren<Transform>().First(t => t.name == part);
            var point = Point(points, part + " Yazisi", label);
            var button = cap.gameObject.AddComponent<DeskButton>();
            var renderer = cap.GetComponent<Renderer>();
            Wire(button, ("cap", cap), ("capRenderer", renderer), ("labelPoint", point), ("sound", sound));
            var bs = new SerializedObject(button);
            bs.FindProperty("glowMaterialIndex").intValue = Array.FindIndex(renderer.sharedMaterials, m => m && m.name.StartsWith("Button"));
            bs.FindProperty("pressDirection").vector3Value = PressDirection;
            bs.FindProperty("glow").colorValue = glow;
            bs.ApplyModifiedPropertiesWithoutUndo();
            return button;
        }
        var approve = Push("ButtonApprove", ApproveLabel, new Color(0.12f, 2.6f, 0.95f));
        var alarmButton = Push("ButtonAlarm", AlarmLabel, new Color(2.7f, 0.03f, 0.015f));

        var tabletGo = (GameObject)PrefabUtility.InstantiatePrefab(Asset<GameObject>(Art + "Desk/Tablet.fbx"));
        var tabletRoot = new GameObject("Tablet Kontrol").transform;
        tabletRoot.SetParent(root, false);
        tabletRoot.SetPositionAndRotation(tabletDock.position, tabletDock.rotation);
        tabletGo.transform.SetParent(tabletRoot, false);
        var tablet = tabletRoot.gameObject.AddComponent<TabletController>();
        Lamp(tabletRoot, "Point - Tablet", LightType.Point, tabletRoot.TransformPoint(new Vector3(0, 0.12f, -0.22f)), default, C(0.8f, 0.9f, 1f), 0.05f, 0.6f, 0, 0, false);
        Wire(tablet, ("dock", tabletDock), ("rig", rig), ("screen", tabletGo.GetComponentsInChildren<Renderer>().First(x => x.name == "TabletScreen")));
        Wire(inspection, ("rig", rig), ("tablet", tablet));

        var gameGo = new GameObject("Space Patrol");
        var shifts = gameGo.AddComponent<ShiftManager>();
        var lives = gameGo.AddComponent<LifeSystem>();
        var game = gameGo.AddComponent<GameManager>();
        Wire(game, ("shifts", shifts), ("lives", lives), ("stage", director), ("escort", escort), ("inspection", inspection), ("tablet", tablet), ("approveButton", approve), ("alarmButton", alarmButton));
        var screens = new GameObject("Arayuz");
        screens.SetActive(false);
        screens.transform.SetParent(gameGo.transform, false);
        var hud = screens.AddComponent<HudUI>();
        Wire(hud, ("game", game), ("view", cam), ("approveButton", approve), ("alarmButton", alarmButton));
        Wire(screens.AddComponent<BriefingUI>(), ("game", game));
        Wire(screens.AddComponent<GameOverManager>(), ("game", game));
        Wire(screens.AddComponent<ShiftSummaryUI>(), ("game", game));
        Wire(screens.AddComponent<TabletUIController>(), ("game", game), ("tablet", tablet));
        var hand = screens.AddComponent<DeskInteractor>();
        Wire(hand, ("game", game), ("view", cam), ("hud", hud), ("tablet", tablet));
        var hs = new SerializedObject(hand);
        Fill(hs.FindProperty("buttons"), approve, alarmButton);
        hs.ApplyModifiedPropertiesWithoutUndo();
        screens.SetActive(true);

        var d = new SerializedObject(director);
        d.FindProperty("cameraRig").objectReferenceValue = rig;
        d.FindProperty("door").objectReferenceValue = door;
        d.FindProperty("sound").objectReferenceValue = sound;
        d.FindProperty("planet").objectReferenceValue = planet;
        d.FindProperty("deskPlanetAnchor").objectReferenceValue = deskPlanet;
        d.FindProperty("bayPlanetAnchor").objectReferenceValue = bayPlanet;
        d.FindProperty("eyeTarget").objectReferenceValue = camGo.transform;
        d.FindProperty("reactionLight").objectReferenceValue = reaction;
        Fill(d.FindProperty("probes"), probes);
        Fill(d.FindProperty("women"), Enumerable.Range(1, 6).Select(i => Asset<GameObject>(Out + "Prefabs/F0" + i + ".prefab").GetComponent<SuspectController>()).ToArray());
        Fill(d.FindProperty("men"), Enumerable.Range(1, 6).Select(i => Asset<GameObject>(Out + "Prefabs/M0" + i + ".prefab").GetComponent<SuspectController>()).ToArray());
        var marks = d.FindProperty("marks");
        var ids = new[] { ("frost", 0.35f), ("burn", 0.15f), ("scar", 0f), ("faded", 0f), ("spots", 0.25f) };
        marks.arraySize = ids.Length;
        for (int i = 0; i < ids.Length; i++)
        {
            var m = marks.GetArrayElementAtIndex(i);
            m.FindPropertyRelative("id").stringValue = ids[i].Item1;
            m.FindPropertyRelative("gloss").floatValue = ids[i].Item2;
            m.FindPropertyRelative("texture").objectReferenceValue = Asset<Texture2D>(Art + "Marks/mark_" + ids[i].Item1 + ".png");
        }
        d.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.SaveScene(scene, ScenePath);
    }

    static ReflectionProbe Probe(Transform parent, string name, Vector3 position, Vector3 size)
    {
        var p = Point(parent, name, position).gameObject.AddComponent<ReflectionProbe>();
        p.mode = ReflectionProbeMode.Realtime;
        p.refreshMode = ReflectionProbeRefreshMode.ViaScripting;
        p.timeSlicingMode = ReflectionProbeTimeSlicingMode.NoTimeSlicing;
        p.resolution = 256;
        p.hdr = true;
        p.size = size;
        p.boxProjection = true;
        p.nearClipPlane = 0.05f;
        p.farClipPlane = 200;
        p.intensity = 0.75f;
        return p;
    }

    static PlanetView Planets(Transform parent, Transform sun)
    {
        var globe = Globe();
        var root = Point(parent, "Gezegen", new Vector3(-24, 14, 90), default, 58);
        Renderer Part(string n, Mesh mesh, float scale)
        {
            var g = new GameObject(n, typeof(MeshFilter), typeof(MeshRenderer));
            g.transform.SetParent(root, false);
            g.transform.localScale = Vector3.one * scale;
            g.GetComponent<MeshFilter>().sharedMesh = mesh;
            var r = g.GetComponent<MeshRenderer>();
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            r.lightProbeUsage = LightProbeUsage.Off;
            return r;
        }
        var ball = Part("Yuzey", globe, 1);
        var air = Part("Atmosfer", globe, 1.12f);
        var ring = Part("Halka", Disc(), 2.35f);
        ring.sharedMaterial = Mat("Rings", "SpacePatrol/Rings", m => { m.SetTexture("_RingMap", Asset<Texture2D>(Art + "Space/rings.png")); m.SetFloat("_Inner", 0.54f); });
        var view = root.gameObject.AddComponent<PlanetView>();
        var so = new SerializedObject(view);
        so.FindProperty("globe").objectReferenceValue = ball.transform;
        so.FindProperty("globeRenderer").objectReferenceValue = ball;
        so.FindProperty("atmosphereRenderer").objectReferenceValue = air;
        so.FindProperty("ringRenderer").objectReferenceValue = ring;
        so.FindProperty("sun").objectReferenceValue = sun;
        var air5 = new[] { C(0.30f, 0.62f, 1f), C(1f, 0.46f, 0.24f), C(0.62f, 0.48f, 1f), C(0.52f, 0.86f, 0.40f), C(1f, 0.70f, 0.34f) };
        var clouds = new[] { 0.45f, 0.10f, 0f, 0.85f, 0f };
        var cloudColor = new[] { Color.white, C(0.95f, 0.75f, 0.6f), Color.white, C(0.88f, 0.94f, 0.80f), Color.white };
        var tilts = new[] { new Vector3(12, 40, -14), new Vector3(-6, 120, 18), new Vector3(16, 10, -20), new Vector3(4, 200, 12), new Vector3(8, 80, -9) };
        var strength = new[] { 0.55f, 0.8f, 0.5f, 0.8f, 0.6f };
        var names = new[] { "Nivara", "Karsa", "Ilion", "Morasi", "Volta" };
        var sites = so.FindProperty("sites");
        sites.arraySize = 5;
        for (int i = 0; i < 5; i++)
        {
            int k = i;
            var surface = Mat("Planet_" + names[i], "SpacePatrol/Planet", m =>
            {
                m.SetTexture("_ColorMap", Asset<Texture2D>(Art + $"Space/planet_{k + 1}_color.jpg"));
                m.SetTexture("_NormalMap", Asset<Texture2D>(Art + $"Space/planet_{k + 1}_normal.png"));
                m.SetTexture("_GlossMap", Asset<Texture2D>(Art + $"Space/planet_{k + 1}_gloss.jpg"));
                m.SetTexture("_CloudMap", Asset<Texture2D>(Art + "Space/clouds.png"));
                m.SetFloat("_NormalStrength", strength[k]);
                m.SetFloat("_CloudAmount", clouds[k]);
                m.SetColor("_CloudColor", cloudColor[k]);
                m.SetColor("_Atmosphere", air5[k] * 1.5f);
                m.SetFloat("_Lightning", k == 4 ? 1.6f : 0);
            });
            var atmosphere = Mat("Atmosphere_" + names[i], "SpacePatrol/Atmosphere", m => { m.SetColor("_Color", air5[k]); m.SetFloat("_Shell", 1.12f); m.SetFloat("_Intensity", k == 1 ? 0.9f : 1.5f); });
            var e = sites.GetArrayElementAtIndex(i);
            e.FindPropertyRelative("surface").objectReferenceValue = surface;
            e.FindPropertyRelative("atmosphere").objectReferenceValue = atmosphere;
            e.FindPropertyRelative("rings").boolValue = i == 2;
            e.FindPropertyRelative("tilt").vector3Value = tilts[i];
            e.FindPropertyRelative("bounce").colorValue = air5[i];
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        ball.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(Out + "Materials/Planet_Nivara.mat");
        air.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(Out + "Materials/Atmosphere_Nivara.mat");
        return view;
    }

    static void Dust(Transform parent, Vector3 center, Vector3 size)
    {
        var p = Point(parent, "Toz", center).gameObject.AddComponent<ParticleSystem>();
        var main = p.main;
        main.startLifetime = 9;
        main.startSpeed = 0.03f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.003f, 0.009f);
        main.startColor = new Color(0.75f, 0.88f, 1f, 0.55f);
        main.maxParticles = 260;
        main.prewarm = true;
        var em = p.emission;
        em.rateOverTime = 26;
        var sh = p.shape;
        sh.shapeType = ParticleSystemShapeType.Box;
        sh.scale = size;
        var no = p.noise;
        no.enabled = true;
        no.strength = 0.05f;
        no.frequency = 0.4f;
        var fade = p.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, 0.3f), new GradientAlphaKey(0, 1) });
        fade.color = g;
        var r = p.GetComponent<ParticleSystemRenderer>();
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.sharedMaterial = Mat("Dust", "Universal Render Pipeline/Particles/Unlit", m =>
        {
            m.SetFloat("_Surface", 1);
            m.SetFloat("_Blend", 2);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.One);
            m.SetFloat("_ZWrite", 0);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Transparent;
            m.SetTexture("_BaseMap", AssetDatabase.GetBuiltinExtraResource<Texture2D>("Default-Particle.psd"));
        });
    }

    static void Volume(Transform parent)
    {
        string path = Out + "Settings/CinematicVolume.asset";
        AssetDatabase.DeleteAsset(path);
        var profile = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(profile, path);
        T Add<T>() where T : VolumeComponent
        {
            var c = profile.Add<T>(false);
            c.name = typeof(T).Name;
            AssetDatabase.AddObjectToAsset(c, profile);
            return c;
        }
        Add<Tonemapping>().mode.Override(TonemappingMode.ACES);
        var bloom = Add<Bloom>();
        bloom.threshold.Override(1.35f);
        bloom.intensity.Override(0.22f);
        bloom.scatter.Override(0.55f);
        bloom.tint.Override(C(0.86f, 0.95f, 1f));
        bloom.highQualityFiltering.Override(true);
        var color = Add<ColorAdjustments>();
        color.postExposure.Override(0.45f);
        color.contrast.Override(4f);
        color.saturation.Override(-16f);
        var white = Add<WhiteBalance>();
        white.temperature.Override(-3f);
        var split = Add<SplitToning>();
        split.shadows.Override(C(0.44f, 0.50f, 0.54f));
        split.highlights.Override(C(0.54f, 0.51f, 0.48f));
        split.balance.Override(-10f);
        var vignette = Add<Vignette>();
        vignette.intensity.Override(0.30f);
        vignette.smoothness.Override(0.5f);
        var grain = Add<FilmGrain>();
        grain.type.Override(FilmGrainLookup.Thin1);
        grain.intensity.Override(0.16f);
        grain.response.Override(0.8f);
        EditorUtility.SetDirty(profile);
        var v = Point(parent, "Post Processing", Vector3.zero).gameObject.AddComponent<UnityEngine.Rendering.Volume>();
        v.isGlobal = true;
        v.sharedProfile = profile;
    }
}
