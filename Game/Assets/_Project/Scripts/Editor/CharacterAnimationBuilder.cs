using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Builds idle and moving clips plus an Animator Controller with parameters LookX, LookY, Speed.
// Four-way sets have frames <prefix>_<move>_<dir>_NN for down, up, left, right.
// Two-way sets are drawn facing right only (<prefix>_<move>_NN); the left clips set Flip X.
// A two-way state blends on FaceX, which the character keeps at its last horizontal facing.
// Clips and the controller are rewritten in place so their GUIDs, and the references to them, stay.
public static class CharacterAnimationBuilder
{
    const float FramesPerSecond = 8f;
    const string SpriteRoot = "Assets/_Project/Art/Characters/Sprites/";
    const string AnimationRoot = "Assets/_Project/Animations/";

    static readonly (string name, Vector2 look)[] FourWay =
    {
        ("down", Vector2.down), ("up", Vector2.up), ("left", Vector2.left), ("right", Vector2.right),
    };

    static readonly (string name, Vector2 look)[] TwoWay =
    {
        ("left", Vector2.left), ("right", Vector2.right),
    };

    [MenuItem("Tools/Hotel/Build Chau Animations")]
    public static void BuildChau()
    {
        string outDir = OutDir("Chau");
        var idle = new AnimationClip[FourWay.Length];
        var walk = new AnimationClip[FourWay.Length];
        for (int i = 0; i < FourWay.Length; i++)
        {
            string dir = FourWay[i].name;
            Sprite[] frames = LoadFrames("Chau", $"chau_walk_{dir}_");
            idle[i] = WriteClip(outDir + $"chau_idle_{dir}.anim", frames.Take(1).ToArray(), false, null);
            walk[i] = WriteClip(outDir + $"chau_walk_{dir}.anim", frames, true, null);
        }
        Finish(outDir + "chau.controller", FourWay, idle, "Walk", FourWay, walk);
    }

    [MenuItem("Tools/Hotel/Build Burned Shadow Animations")]
    public static void BuildBurnedShadow()
    {
        string outDir = OutDir("BurnedShadow");
        Sprite[] idleFrames = LoadFrames("BurnedShadow", "burned_shadow_idle_");
        Sprite[] sideFrames = LoadFrames("BurnedShadow", "burned_shadow_patrol_");

        // Idle is drawn from the side only; patrol also has front and back views.
        var idle = new AnimationClip[TwoWay.Length];
        for (int i = 0; i < TwoWay.Length; i++)
        {
            string dir = TwoWay[i].name;
            idle[i] = WriteClip(outDir + $"burned_shadow_idle_{dir}.anim", idleFrames, true, TwoWay[i].look.x < 0);
        }

        var patrol = new AnimationClip[FourWay.Length];
        for (int i = 0; i < FourWay.Length; i++)
        {
            string dir = FourWay[i].name;
            Vector2 look = FourWay[i].look;
            Sprite[] frames = look.x != 0 ? sideFrames : LoadFrames("BurnedShadow", $"burned_shadow_patrol_{dir}_");
            patrol[i] = WriteClip(outDir + $"burned_shadow_patrol_{dir}.anim", frames, true, look.x < 0);
        }
        Finish(outDir + "burned_shadow.controller", TwoWay, idle, "Patrol", FourWay, patrol);
    }

    static string OutDir(string folder)
    {
        string outDir = AnimationRoot + folder + "/";
        Directory.CreateDirectory(outDir);
        return outDir;
    }

    static void Finish(string controllerPath, (string name, Vector2 look)[] idleDirections, AnimationClip[] idle,
        string movingStateName, (string name, Vector2 look)[] movingDirections, AnimationClip[] moving)
    {
        AssetDatabase.SaveAssets();
        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath) == null)
        {
            CreateController(controllerPath, idleDirections, idle, movingStateName, movingDirections, moving);
        }
        else
        {
            // Build a fresh one under the same file name elsewhere and copy the file over,
            // so the .meta (and GUID) is kept.
            const string TempFolder = AnimationRoot + "_Rebuild";
            Directory.CreateDirectory(TempFolder);
            string tempPath = TempFolder + "/" + Path.GetFileName(controllerPath);
            CreateController(tempPath, idleDirections, idle, movingStateName, movingDirections, moving);
            AssetDatabase.SaveAssets();
            File.Copy(tempPath, controllerPath, true);
            AssetDatabase.DeleteAsset(TempFolder);
            AssetDatabase.ImportAsset(controllerPath, ImportAssetOptions.ForceUpdate);
        }
        AssetDatabase.SaveAssets();
    }

    static Sprite[] LoadFrames(string folder, string namePrefix)
    {
        string[] guids = AssetDatabase.FindAssets(namePrefix + " t:Sprite", new[] { SpriteRoot + folder });
        // Exact match on prefix + frame number, so "patrol_" does not also pick up "patrol_down_".
        var framePattern = new Regex("^" + Regex.Escape(namePrefix) + @"\d+$");
        Sprite[] frames = guids
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(p => framePattern.IsMatch(Path.GetFileNameWithoutExtension(p)))
            .OrderBy(p => p)
            .Select(AssetDatabase.LoadAssetAtPath<Sprite>)
            .ToArray();
        if (frames.Length == 0)
            throw new FileNotFoundException("No frames found for " + namePrefix);
        return frames;
    }

    // flipX null leaves Flip X untouched; true or false keys it so switching clips resets it.
    static AnimationClip WriteClip(string path, Sprite[] frames, bool loop, bool? flipX)
    {
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null)
        {
            clip = new AnimationClip();
            AssetDatabase.CreateAsset(clip, path);
        }
        clip.frameRate = FramesPerSecond;

        var keys = frames
            .Select((sprite, i) => new ObjectReferenceKeyframe { time = i / FramesPerSecond, value = sprite })
            .ToArray();
        var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

        if (flipX.HasValue)
        {
            var flipBinding = EditorCurveBinding.FloatCurve("", typeof(SpriteRenderer), "m_FlipX");
            AnimationUtility.SetEditorCurve(clip, flipBinding, AnimationCurve.Constant(0, 0, flipX.Value ? 1 : 0));
        }

        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        EditorUtility.SetDirty(clip);
        return clip;
    }

    static void CreateController(string path, (string name, Vector2 look)[] idleDirections, AnimationClip[] idle,
        string movingStateName, (string name, Vector2 look)[] movingDirections, AnimationClip[] moving)
    {
        var controller = AnimatorController.CreateAnimatorControllerAtPath(path);
        controller.AddParameter("LookX", AnimatorControllerParameterType.Float);
        controller.AddParameter("LookY", AnimatorControllerParameterType.Float);
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        if (idleDirections.Length == 2 || movingDirections.Length == 2)
            controller.AddParameter("FaceX", AnimatorControllerParameterType.Float);

        AnimatorState idleState = AddDirectionalState(controller, "Idle", idleDirections, idle);
        AnimatorState movingState = AddDirectionalState(controller, movingStateName, movingDirections, moving);
        controller.layers[0].stateMachine.defaultState = idleState;

        AddTransition(idleState, movingState, AnimatorConditionMode.Greater);
        AddTransition(movingState, idleState, AnimatorConditionMode.Less);
    }

    static AnimatorState AddDirectionalState(AnimatorController controller, string name,
        (string name, Vector2 look)[] directions, AnimationClip[] clips)
    {
        AnimatorState state = controller.CreateBlendTreeInController(name, out BlendTree tree, 0);

        // A 2D directional tree with only left and right does not settle on one clip, so the
        // left clip's Flip X leaks into the right; a 1D tree picks exactly one.
        if (directions.Length == 2)
        {
            tree.blendParameter = "FaceX";
            tree.blendType = BlendTreeType.Simple1D;
            tree.useAutomaticThresholds = false;
            for (int i = 0; i < directions.Length; i++)
                tree.AddChild(clips[i], directions[i].look.x);
            return state;
        }

        tree.blendType = BlendTreeType.SimpleDirectional2D;
        tree.blendParameter = "LookX";
        tree.blendParameterY = "LookY";
        for (int i = 0; i < directions.Length; i++)
            tree.AddChild(clips[i], directions[i].look);
        return state;
    }

    static void AddTransition(AnimatorState from, AnimatorState to, AnimatorConditionMode mode)
    {
        AnimatorStateTransition transition = from.AddTransition(to);
        transition.hasExitTime = false;
        transition.duration = 0;
        transition.AddCondition(mode, 0.1f, "Speed");
    }
}
