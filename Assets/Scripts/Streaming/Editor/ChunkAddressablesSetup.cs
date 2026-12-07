using System.Collections.Generic;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;

//Alat: oznaci chunk scene kao Addressable s adresom Chunk_x_z (slajd 16).
//Isti obrazac kao grupa Level_1 iz V9.
public static class ChunkAddressablesSetup
{
    const int Count = 5;
    const string Folder = "Assets/Scenes/Chunks";
    const string GroupName = "Chunks";
    const string Label = "chunk";

    [MenuItem("Tools/Chunks/Make Chunks Addressable")]
    static void MakeAddressable()
    {
        AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.Settings;
        if (settings == null)
        {
            Debug.LogError("Addressables nisu inicijalizirani: Window -> Asset Management -> Addressables -> Groups");
            return;
        }

        AddressableAssetGroup group = settings.FindGroup(GroupName);
        if (group == null)
        {
            group = settings.CreateGroup(GroupName, false, false, true, null,
                typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
        }
        settings.AddLabel(Label);

        int marked = 0;
        for (int x = 0; x < Count; x++)
            for (int z = 0; z < Count; z++)
            {
                string path = $"{Folder}/Chunk_{x}_{z}.unity";
                string guid = AssetDatabase.AssetPathToGUID(path);
                if (string.IsNullOrEmpty(guid))
                {
                    Debug.LogWarning($"Nema {path} - prvo pokreni Tools -> Chunks -> Generate 5x5");
                    continue;
                }
                AddressableAssetEntry entry = settings.CreateOrMoveEntry(guid, group, false, false);
                entry.address = $"Chunk_{x}_{z}";
                entry.SetLabel(Label, true, false, false);
                marked++;
            }

        settings.SetDirty(AddressableAssetSettings.ModificationEvent.BatchModification, null, true, true);
        AssetDatabase.SaveAssets();
        Debug.Log($"{marked} chunk scena je u Addressable grupi {GroupName}.");
    }

    //Vraca chunkove u Build Profiles listu - obicni ChunkStreamer bez toga ne radi.
    [MenuItem("Tools/Chunks/Add Chunks To Build Profiles")]
    static void AddToBuildProfiles()
    {
        List<EditorBuildSettingsScene> build = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        HashSet<string> seen = new HashSet<string>();
        foreach (EditorBuildSettingsScene scene in build) seen.Add(scene.path);

        int added = 0;
        for (int x = 0; x < Count; x++)
            for (int z = 0; z < Count; z++)
            {
                string path = $"{Folder}/Chunk_{x}_{z}.unity";
                if (string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(path)))
                {
                    Debug.LogWarning($"Nema {path} - prvo pokreni Tools -> Chunks -> Generate 5x5");
                    continue;
                }
                if (!seen.Add(path)) continue;
                build.Add(new EditorBuildSettingsScene(path, true));
                added++;
            }

        EditorBuildSettings.scenes = build.ToArray();
        Debug.Log($"Dodano {added} chunk scena u Build Profiles listu. Koristi GameObject ChunkStreamer.");
    }

    //Addressable scena ne mora biti u Build Profiles. Za cisti Addressables demo
    //se izbacuju iz liste da se vidi da ucitavanje i dalje radi.
    //PAZI: nakon ovoga obicni ChunkStreamer vise ne radi - treba ukljuciti
    //GameObject "ChunkStreamer (Addressables)" i iskljuciti "ChunkStreamer".
    [MenuItem("Tools/Chunks/Remove Chunks From Build Profiles")]
    static void RemoveFromBuildProfiles()
    {
        List<EditorBuildSettingsScene> kept = new List<EditorBuildSettingsScene>();
        int removed = 0;
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (scene.path.StartsWith($"{Folder}/Chunk_")) removed++;
            else kept.Add(scene);
        }
        EditorBuildSettings.scenes = kept.ToArray();
        Debug.Log($"Izbaceno {removed} chunk scena iz Build Profiles liste. " +
                  "Ukljuci GameObject \"ChunkStreamer (Addressables)\" i iskljuci \"ChunkStreamer\".");
    }
}
