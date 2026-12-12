using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Builds walk and idle clips plus an Animator Controller for a character drawn in four directions,
// with frames named <prefix>_walk_<dir>_00..NN. Parameters match PlayerMovement: LookX, LookY, Speed.
// Clips are updated in place so references keep working; the controller is only created if missing.
public static class CharacterAnimationBuilder
{
    const float FramesPerSecond = 8f;
    const string SpriteRoot = "Assets/_Project/Art/Characters/Sprites/";
    const string AnimationRoot = "Assets/_Project/Animations/";

    static readonly (string name, Vector2 look)[] Directions =
    {
        ("down", Vector2.down), ("up", Vector2.up), ("left", Vector2.left), ("right", Vector2.right),
    };

    [MenuItem("Tools/Hotel/Build Chau Animations")]
    public static void BuildChau() => Build("Chau", "chau");

    public static void Build(string folder, string prefix)
    {
        string outDir = AnimationRoot + folder + "/";
        Directory.CreateDirectory(outDir);

        var walk = new AnimationClip[Directions.Length];
        var idle = new AnimationClip[Directions.Length];
        for (int i = 0; i < Directions.Length; i++)
        {
            string dir = Directions[i].name;
            Sprite[] frames = LoadFrames(folder, $"{prefix}_walk_{dir}_");
            walk[i] = WriteClip(outDir + $"{prefix}_walk_{dir}.anim", frames, loop: true);
            idle[i] = WriteClip(outDir + $"{prefix}_idle_{dir}.anim", frames.Take(1).ToArray(), loop: false);
        }

        string controllerPath = outDir + prefix + ".controller";
        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath) == null)
            CreateController(controllerPath, walk, idle);

        AssetDatabase.SaveAssets();
    }

    static Sprite[] LoadFrames(string folder, string namePrefix)
    {
        string[] guids = AssetDatabase.FindAssets(namePrefix + " t:Sprite", new[] { SpriteRoot + folder });
        Sprite[] frames = guids
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(p => Path.GetFileNameWithoutExtension(p).StartsWith(namePrefix))
            .OrderBy(p => p)
            .Select(AssetDatabase.LoadAssetAtPath<Sprite>)
            .ToArray();
        if (frames.Length == 0)
            throw new FileNotFoundException("No frames found for " + namePrefix);
        return frames;
    }

    static AnimationClip WriteClip(string path, Sprite[] frames, bool loop)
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

        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        EditorUtility.SetDirty(clip);
        return clip;
    }

    static void CreateController(string path, AnimationClip[] walk, AnimationClip[] idle)
    {
        var controller = AnimatorController.CreateAnimatorControllerAtPath(path);
        controller.AddParameter("LookX", AnimatorControllerParameterType.Float);
        controller.AddParameter("LookY", AnimatorControllerParameterType.Float);
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);

        AnimatorState idleState = AddDirectionalState(controller, "Idle", idle);
        AnimatorState walkState = AddDirectionalState(controller, "Walk", walk);
        controller.layers[0].stateMachine.defaultState = idleState;

        AddTransition(idleState, walkState, AnimatorConditionMode.Greater);
        AddTransition(walkState, idleState, AnimatorConditionMode.Less);
    }

    static AnimatorState AddDirectionalState(AnimatorController controller, string name, AnimationClip[] clips)
    {
        AnimatorState state = controller.CreateBlendTreeInController(name, out BlendTree tree, 0);
        tree.blendType = BlendTreeType.SimpleDirectional2D;
        tree.blendParameter = "LookX";
        tree.blendParameterY = "LookY";
        for (int i = 0; i < Directions.Length; i++)
            tree.AddChild(clips[i], Directions[i].look);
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
