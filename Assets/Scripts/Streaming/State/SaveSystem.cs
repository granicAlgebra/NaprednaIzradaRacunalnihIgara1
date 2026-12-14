using System.Collections.Generic;
using System.IO;
using UnityEngine;

//Svijet se ne sprema - sprema se samo razlika u odnosu na scene (WorldState) i pozicija igraca.
[System.Serializable]
public class SaveData
{
    public List<string> DoneIds = new();
    public Vector3 PlayerPosition;
}

public static class SaveSystem
{
    public static string FilePath => Path.Combine(Application.persistentDataPath, "save.json");

    public static void Save(WorldState world, Vector3 playerPosition)
    {
        SaveData data = new SaveData { DoneIds = world.ToList(), PlayerPosition = playerPosition };
        File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
    }

    public static bool TryLoad(WorldState world, out Vector3 playerPosition)
    {
        playerPosition = default;
        if (!File.Exists(FilePath)) return false;

        SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
        world.Load(data.DoneIds);
        playerPosition = data.PlayerPosition;
        return true;
    }
}
