using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

//Alat: napravi 5 x 5 praznih chunk scena i ubaci ih u Build Profiles listu.
public static class ChunkSceneGenerator
{
    const int Count = 5;
    const float Size = 20f;
    const string Folder = "Assets/Scenes/Chunks";
    const string CoreScene = "Assets/Scenes/Core.unity";

    [MenuItem("Tools/Chunks/Generate 5x5")]
    static void Generate()
    {
        if (!AssetDatabase.IsValidFolder(Folder))
        {
            AssetDatabase.CreateFolder("Assets/Scenes", "Chunks");
        }

        List<EditorBuildSettingsScene> build = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        for (int x = 0; x < Count; x++)
            for (int z = 0; z < Count; z++)
            {
                Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
                SceneManager.MoveGameObjectToScene(ground, scene);
                ground.name = $"Ground_{x}_{z}";
                ground.transform.position = new Vector3((x + 0.5f) * Size, -0.5f, (z + 0.5f) * Size);
                ground.transform.localScale = new Vector3(Size - 0.4f, 1f, Size - 0.4f);

                Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                mat.color = Color.HSVToRGB((x * Count + z) / (float)(Count * Count), 0.5f, 0.9f);
                AssetDatabase.CreateAsset(mat, $"{Folder}/M_Chunk_{x}_{z}.mat");
                ground.GetComponent<Renderer>().sharedMaterial = mat;

                string path = $"{Folder}/Chunk_{x}_{z}.unity";
                EditorSceneManager.SaveScene(scene, path);
                EditorSceneManager.CloseScene(scene, true);
                build.Add(new EditorBuildSettingsScene(path, true));
            }

        //Core se dodaje na kraj liste da Main.unity ostane ulazna scena igre.
        //Duplikati se izbacuju jer se alat tijekom vjezbi pokrece vise puta.
        build.Add(new EditorBuildSettingsScene(CoreScene, true));
        List<EditorBuildSettingsScene> unique = new List<EditorBuildSettingsScene>();
        HashSet<string> seen = new HashSet<string>();
        foreach (EditorBuildSettingsScene s in build)
        {
            if (seen.Add(s.path)) unique.Add(s);
        }
        EditorBuildSettings.scenes = unique.ToArray();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"Generirano {Count * Count} chunk scena u {Folder}");
    }
}
