using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

//Alat za V11: slozi demo stanja chunkova bez rucnog klikanja po Editoru.
//  1. skrinje u tri chunka + WorldState u core sceni
//  2. teski chunk (500 objekata) + pool u core sceni
//  3. proxy plohe za daleke chunkove (napredno)
//Alat je idempotentan: ako objekt vec postoji, samo se ponovno spoje reference,
//a PersistentId se NE generira ponovno (stari save ostaje vazeci).
public static class V11Setup
{
    const float Size = 20f;
    const int Grid = 5;
    const string CoreScene = "Assets/Scenes/Core.unity";
    const string ChunkFolder = "Assets/Scenes/Chunks";
    const string V11Folder = "Assets/Vjezbe/V11_Streaming";

    //skrinje: u redu z = 2, tri celije; hod s jednog kraja reda na drugi oslobodi krajnji chunk
    static readonly Vector2Int[] ChestCells = { new(1, 2), new(2, 2), new(3, 2) };
    static readonly Vector2Int HeavyCell = new(4, 2);

    [MenuItem("Tools/V11/1. Skrinje + WorldState")]
    static void SetupChests()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        Material closedMaterial = EnsureMaterial("M_Chest_Closed", new Color(0.45f, 0.28f, 0.12f));
        Material openedMaterial = EnsureMaterial("M_Chest_Opened", new Color(0.2f, 0.75f, 0.35f));

        EditorSceneManager.OpenScene(CoreScene, OpenSceneMode.Single);
        SetupCore();
        EditorSceneManager.SaveOpenScenes();

        foreach (Vector2Int cell in ChestCells) AddChest(cell, closedMaterial, openedMaterial);

        AssetDatabase.SaveAssets();
        Debug.Log("V11: skrinje i WorldState spremni. Play -> F otvara skrinju, F5/F9 save/load.");
    }

    [MenuItem("Tools/V11/2. Teski chunk (500 objekata)")]
    static void SetupHeavyChunk()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        Material material = EnsureMaterial("M_Heavy", new Color(0.85f, 0.75f, 0.2f));

        EditorSceneManager.OpenScene(CoreScene, OpenSceneMode.Single);
        GameObject poolObject = Find("CubePool") ?? new GameObject("CubePool");
        CubePool pool = poolObject.GetComponent<CubePool>();
        if (pool == null) pool = poolObject.AddComponent<CubePool>();
        SetRef(pool, "_material", material);
        EditorSceneManager.SaveOpenScenes();

        string path = $"{ChunkFolder}/Chunk_{HeavyCell.x}_{HeavyCell.y}.unity";
        Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);

        HeavyChunkSpawner spawner = FindInScene<HeavyChunkSpawner>(scene);
        if (spawner == null)
        {
            GameObject go = new GameObject("HeavyChunk");
            SceneManager.MoveGameObjectToScene(go, scene);
            go.transform.position = Center(HeavyCell);
            spawner = go.AddComponent<HeavyChunkSpawner>();
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorSceneManager.CloseScene(scene, true);

        Debug.Log($"V11: teski chunk je Chunk_{HeavyCell.x}_{HeavyCell.y} (desni kraj reda). " +
            "Kvacica Sliced na HeavyChunkSpawneru pali/gasi time slicing.");
    }

    [MenuItem("Tools/V11/3. Proxy plohe (napredno)")]
    static void SetupProxies()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        EditorSceneManager.OpenScene(CoreScene, OpenSceneMode.Single);

        GameObject old = Find("Proxies");
        if (old != null) Object.DestroyImmediate(old);
        GameObject parent = new GameObject("Proxies");

        for (int x = 0; x < Grid; x++)
            for (int z = 0; z < Grid; z++)
            {
                GameObject proxy = GameObject.CreatePrimitive(PrimitiveType.Plane);
                proxy.name = $"Proxy_{x}_{z}";
                proxy.transform.SetParent(parent.transform);
                proxy.transform.position = new Vector3((x + 0.5f) * Size, 0f, (z + 0.5f) * Size);
                proxy.transform.localScale = new Vector3(Size / 10f, 1f, Size / 10f);
                Object.DestroyImmediate(proxy.GetComponent<Collider>());   // proxy je samo silueta

                Material chunkMaterial =
                    AssetDatabase.LoadAssetAtPath<Material>($"{ChunkFolder}/M_Chunk_{x}_{z}.mat");
                if (chunkMaterial != null) proxy.GetComponent<Renderer>().sharedMaterial = chunkMaterial;

                proxy.AddComponent<ChunkProxy>().Setup(x, z);
            }

        EditorSceneManager.MarkAllScenesDirty();
        EditorSceneManager.SaveOpenScenes();
        Debug.Log($"V11: {Grid * Grid} proxy ploha u core sceni. " +
            "Ucitan chunk sakrije svoj proxy, oslobodjen ga vrati.");
    }

    //--- core scena -------------------------------------------------------

    static void SetupCore()
    {
        ChunkStreamer streamer = Object.FindFirstObjectByType<ChunkStreamer>(FindObjectsInactive.Include);
        ChunkStreamerAddressables addressables =
            Object.FindFirstObjectByType<ChunkStreamerAddressables>(FindObjectsInactive.Include);
        ChunkPlayerMove player = Object.FindFirstObjectByType<ChunkPlayerMove>(FindObjectsInactive.Include);

        if (streamer == null && addressables == null)
            Debug.LogWarning("V11: u core sceni nema streamera - provjeri Core.unity.");

        GameObject bootstrapObject = Find("GameBootstrap") ?? new GameObject("GameBootstrap");
        GameBootstrap bootstrap = bootstrapObject.GetComponent<GameBootstrap>();
        if (bootstrap == null) bootstrap = bootstrapObject.AddComponent<GameBootstrap>();

        SetRef(bootstrap, "_streamer", streamer);
        SetRef(bootstrap, "_streamerAddressables", addressables);
        SetRef(bootstrap, "_player", player != null ? player.transform : null);

        if (player != null && player.GetComponent<ChestInteractor>() == null)
            player.gameObject.AddComponent<ChestInteractor>();

        EditorSceneManager.MarkAllScenesDirty();
    }

    //--- skrinja ----------------------------------------------------------

    static void AddChest(Vector2Int cell, Material closedMaterial, Material openedMaterial)
    {
        string path = $"{ChunkFolder}/Chunk_{cell.x}_{cell.y}.unity";
        Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);

        Chest chest = FindInScene<Chest>(scene);
        if (chest != null)
        {
            Debug.Log($"V11: {scene.name} vec ima skrinju - ID ostaje isti.");
            EditorSceneManager.CloseScene(scene, true);
            return;
        }

        GameObject root = new GameObject("Chest");
        SceneManager.MoveGameObjectToScene(root, scene);
        root.transform.position = Center(cell);

        GameObject closed = Box("Closed", root.transform, new Vector3(1.2f, 1f, 1.2f),
            new Vector3(0f, 0.5f, 0f), closedMaterial);
        GameObject opened = Box("Opened", root.transform, new Vector3(1.2f, 0.4f, 1.2f),
            new Vector3(0f, 0.2f, 0f), openedMaterial);
        opened.SetActive(false);

        //PersistentId dodan kodom ne prolazi kroz Reset() - ID se upisuje rucno
        PersistentId id = root.AddComponent<PersistentId>();
        SetString(id, "_id", System.Guid.NewGuid().ToString("N"));

        chest = root.AddComponent<Chest>();
        SetRef(chest, "_closed", closed);
        SetRef(chest, "_opened", opened);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorSceneManager.CloseScene(scene, true);
        Debug.Log($"V11: skrinja u {scene.name}, ID {id.Id}");
    }

    static GameObject Box(string name, Transform parent, Vector3 scale, Vector3 localPosition, Material material)
    {
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.SetParent(parent, false);
        box.transform.localPosition = localPosition;
        box.transform.localScale = scale;
        Object.DestroyImmediate(box.GetComponent<Collider>());
        if (material != null) box.GetComponent<Renderer>().sharedMaterial = material;
        return box;
    }

    //--- pomocne ----------------------------------------------------------

    static Vector3 Center(Vector2Int cell) => new((cell.x + 0.5f) * Size, 0f, (cell.y + 0.5f) * Size);

    static GameObject Find(string name)
    {
        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            if (root.name == name) return root;
        return null;
    }

    static T FindInScene<T>(Scene scene) where T : Component
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            T found = root.GetComponentInChildren<T>(true);
            if (found != null) return found;
        }
        return null;
    }

    //privatna [SerializeField] polja se iz alata postavljaju preko SerializedObjecta
    static void SetRef(Object target, string property, Object value)
    {
        SerializedObject so = new SerializedObject(target);
        so.FindProperty(property).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void SetString(Object target, string property, string value)
    {
        SerializedObject so = new SerializedObject(target);
        so.FindProperty(property).stringValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static Material EnsureMaterial(string name, Color color)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Vjezbe")) AssetDatabase.CreateFolder("Assets", "Vjezbe");
        if (!AssetDatabase.IsValidFolder(V11Folder)) AssetDatabase.CreateFolder("Assets/Vjezbe", "V11_Streaming");

        string path = $"{V11Folder}/{name}.mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null) return material;

        material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = color };
        AssetDatabase.CreateAsset(material, path);
        return material;
    }
}
