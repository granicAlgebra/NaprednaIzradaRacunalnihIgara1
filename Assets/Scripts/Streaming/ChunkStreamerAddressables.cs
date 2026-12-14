using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

//Isti streamer kao ChunkStreamer, samo scene dolaze iz Addressablesa.
//Scena je Addressable s adresom "Chunk_x_z" i ne mora biti u Build Profiles.
//Obrazac je isti kao V9: Load i Unload idu istim handleom.
public class ChunkStreamerAddressables : MonoBehaviour
{
    [SerializeField] Transform _player;
    [SerializeField] float _chunkSize = 20f;
    [SerializeField] int _gridSize = 5;
    [SerializeField] int _loadRadius = 1;
    [SerializeField] int _unloadRadius = 2;

    // chunk -> handle (drzi i scenu i brojac referenci njezinih bundleova)
    readonly Dictionary<Vector2Int, AsyncOperationHandle<SceneInstance>> _handles = new();
    readonly List<Vector2Int> _toUnload = new();
    Vector2Int _currentCell = new(int.MinValue, int.MinValue);

    WorldState _world;   // dobiva ga od GameBootstrapa (composition root)

    public void Construct(WorldState world) => _world = world;

    void Update()
    {
        Vector2Int cell = new(
            Mathf.FloorToInt(_player.position.x / _chunkSize),
            Mathf.FloorToInt(_player.position.z / _chunkSize));
        if (cell == _currentCell) return;
        _currentCell = cell;
        Refresh();
    }

    void Refresh()
    {
        for (int x = -_loadRadius; x <= _loadRadius; x++)
            for (int z = -_loadRadius; z <= _loadRadius; z++)
            {
                Vector2Int c = _currentCell + new Vector2Int(x, z);
                if (!IsInWorld(c) || _handles.ContainsKey(c)) continue;

                AsyncOperationHandle<SceneInstance> handle =
                    Addressables.LoadSceneAsync(SceneName(c), LoadSceneMode.Additive);
                //u dictionary prije pretplate: neuspjeli handle zna zavrsiti odmah
                _handles.Add(c, handle);
                handle.Completed += Loaded;
                Debug.Log($"Load {SceneName(c)}");
            }

        _toUnload.Clear();
        foreach (KeyValuePair<Vector2Int, AsyncOperationHandle<SceneInstance>> pair in _handles)
            if (pair.Value.IsDone && Distance(pair.Key, _currentCell) > _unloadRadius)
                _toUnload.Add(pair.Key);

        foreach (Vector2Int c in _toUnload)
        {
            AsyncOperationHandle<SceneInstance> handle = _handles[c];
            _handles.Remove(c);
            //oslobadanje: scena + brojac referenci njezinih bundleova (-1)
            Addressables.UnloadSceneAsync(handle);
            Debug.Log($"Unload {SceneName(c)}");
        }
    }

    void Loaded(AsyncOperationHandle<SceneInstance> handle)
    {
        if (handle.Status != AsyncOperationStatus.Succeeded)
        {
            //adresa ne postoji: makni handle da ga Refresh ne pokusa oslobadati
            Vector2Int failed = KeyOf(handle);
            _handles.Remove(failed);
            Debug.LogError($"{SceneName(failed)} nije Addressable. Pokreni Tools -> Chunks -> Make Chunks Addressable.");
            return;
        }
        InitChunk(handle.Result.Scene);   // objekti chunka dobiju stanje svijeta
        Refresh();   // kad zavrsi: treba li ga vec maknuti?
    }

    //svakom objektu chunka preda WorldState; objekt sam odluci kako izgleda
    void InitChunk(Scene scene)
    {
        if (!scene.IsValid() || !scene.isLoaded) return;

        foreach (GameObject root in scene.GetRootGameObjects())
            foreach (IChunkObject obj in root.GetComponentsInChildren<IChunkObject>(true))
                obj.Init(EnsureWorld());
    }

    //nakon ucitavanja savea: vec ucitani chunkovi ne prolaze kroz Completed
    public void InitLoadedChunks()
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (scene.name.StartsWith("Chunk_")) InitChunk(scene);
        }
    }

    WorldState EnsureWorld()
    {
        if (_world != null) return _world;
        _world = new WorldState();
        Debug.LogWarning("ChunkStreamerAddressables: WorldState nije predan (nedostaje GameBootstrap).");
        return _world;
    }

    Vector2Int KeyOf(AsyncOperationHandle<SceneInstance> handle)
    {
        foreach (KeyValuePair<Vector2Int, AsyncOperationHandle<SceneInstance>> pair in _handles)
            if (pair.Value.Equals(handle)) return pair.Key;
        return _currentCell;
    }

    bool IsInWorld(Vector2Int c) => c.x >= 0 && c.y >= 0 && c.x < _gridSize && c.y < _gridSize;

    static int Distance(Vector2Int a, Vector2Int b) => Mathf.Max(Mathf.Abs(a.x - b.x), Mathf.Abs(a.y - b.y));

    static string SceneName(Vector2Int c) => $"Chunk_{c.x}_{c.y}";

    // zeleno = ucitano ili se ucitava, sivo = nije
    void OnDrawGizmos()
    {
        for (int x = 0; x < _gridSize; x++)
            for (int z = 0; z < _gridSize; z++)
            {
                Vector2Int c = new(x, z);
                Gizmos.color = _handles.ContainsKey(c) ? Color.cyan : Color.gray;
                Vector3 center = new((x + 0.5f) * _chunkSize, 0f, (z + 0.5f) * _chunkSize);
                Gizmos.DrawWireCube(center, new Vector3(_chunkSize, 0.1f, _chunkSize) * 0.98f);
            }
    }
}
