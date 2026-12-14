using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

//Ctrl+D kopira i ID - dva objekta tada dijele stanje. Alat prolazi kroz sve scene
//u Assets/Scenes i prijavi duplikate i prazne ID-jeve.
public static class PersistentIdTools
{
    [MenuItem("Tools/V11/Provjeri ID-jeve")]
    static void Check()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        Dictionary<string, List<string>> byId = new();
        List<string> empty = new();
        int total = 0;

        foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Scenes" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Scene scene = SceneManager.GetSceneByPath(path);
            bool wasOpen = scene.IsValid() && scene.isLoaded;
            if (!wasOpen) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);

            foreach (GameObject root in scene.GetRootGameObjects())
                foreach (PersistentId id in root.GetComponentsInChildren<PersistentId>(true))
                {
                    total++;
                    string where = $"{scene.name} / {Path(id.transform)}";
                    if (string.IsNullOrEmpty(id.Id)) { empty.Add(where); continue; }
                    if (!byId.TryGetValue(id.Id, out List<string> list))
                        byId[id.Id] = list = new List<string>();
                    list.Add(where);
                }

            if (!wasOpen) EditorSceneManager.CloseScene(scene, true);
        }

        StringBuilder report = new StringBuilder($"PersistentId: {total} objekata u {byId.Count} razlicitih ID-jeva");
        bool problem = false;

        foreach (KeyValuePair<string, List<string>> pair in byId)
        {
            if (pair.Value.Count < 2) continue;
            problem = true;
            report.Append($"\nDUPLIKAT {pair.Key}: {string.Join(", ", pair.Value)}");
        }
        foreach (string where in empty)
        {
            problem = true;
            report.Append($"\nPRAZAN ID: {where}");
        }

        if (problem)
        {
            report.Append("\nPopravak: desni klik na komponentu PersistentId -> Novi ID, pa spremi scenu.");
            Debug.LogError(report.ToString());
        }
        else
        {
            Debug.Log(report + "\nSvi ID-jevi su jedinstveni.");
        }
    }

    static string Path(Transform transform)
    {
        string path = transform.name;
        while (transform.parent != null)
        {
            transform = transform.parent;
            path = $"{transform.name}/{path}";
        }
        return path;
    }
}
