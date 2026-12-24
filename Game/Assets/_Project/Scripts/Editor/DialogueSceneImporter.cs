using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Menu Tools > Dialogue > Import Scenes From JSON.
// Reads every *.json in Data/Dialogue/Source and creates or updates one DialogueScene asset per scene
// in Data/Dialogue/Scenes. Existing assets keep their GUID, so references to them survive a re-import.
public static class DialogueSceneImporter
{
    const string SourceFolder = "Assets/_Project/Data/Dialogue/Source";
    const string OutputFolder = "Assets/_Project/Data/Dialogue/Scenes";

    [Serializable]
    public class SceneFile
    {
        public List<SceneData> scenes = new List<SceneData>();
    }

    [Serializable]
    public class SceneData
    {
        public string sceneId;
        public List<DialogueNode> nodes = new List<DialogueNode>();
    }

    [MenuItem("Tools/Dialogue/Import Scenes From JSON")]
    static void Import()
    {
        Directory.CreateDirectory(OutputFolder);
        int count = 0;

        foreach (string path in Directory.GetFiles(SourceFolder, "*.json"))
        {
            SceneFile file = JsonUtility.FromJson<SceneFile>(File.ReadAllText(path));
            foreach (SceneData data in file.scenes)
            {
                string assetPath = OutputFolder + "/" + data.sceneId + ".asset";
                var scene = AssetDatabase.LoadAssetAtPath<DialogueScene>(assetPath);
                if (scene == null)
                {
                    scene = ScriptableObject.CreateInstance<DialogueScene>();
                    AssetDatabase.CreateAsset(scene, assetPath);
                }
                scene.sceneId = data.sceneId;
                scene.nodes = data.nodes;
                EditorUtility.SetDirty(scene);
                count++;
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Imported " + count + " dialogue scenes into " + OutputFolder);
    }
}
