using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

//Ucitava chunk scene oko igraca i oslobada one koje su dovoljno daleko.
//Chunk scene se zovu Chunk_x_z i moraju biti u Build Profiles listi.
public class ChunkStreamer : MonoBehaviour
{
    [SerializeField] Transform _player;
    [SerializeField] float _chunkSize = 20f;
    [SerializeField] int _gridSize = 5;       // svijet je 5 x 5 chunkova
    [SerializeField] int _loadRadius = 1;     // 3 x 3 oko igraca
    [SerializeField] int _unloadRadius = 2;   // histereza

    // chunk -> operacija ucitavanja (postoji dok je chunk ucitan ili se ucitava)
    readonly Dictionary<Vector2Int, AsyncOperation> _chunks = new();
    readonly List<Vector2Int> _toUnload = new();
    Vector2Int _currentCell = new(int.MinValue, int.MinValue);

    void Update()
    {
        Vector2Int cell = new(
            Mathf.FloorToInt(_player.position.x / _chunkSize),
            Mathf.FloorToInt(_player.position.z / _chunkSize));
        if (cell == _currentCell) return;   // radi samo kad igrac prijede granicu
        _currentCell = cell;
        Refresh();
    }

    void Refresh()
    {
        for (int x = -_loadRadius; x <= _loadRadius; x++)
            for (int z = -_loadRadius; z <= _loadRadius; z++)
            {
                Vector2Int c = _currentCell + new Vector2Int(x, z);
                if (!IsInWorld(c) || _chunks.ContainsKey(c)) continue;
                AsyncOperation op = SceneManager.LoadSceneAsync(SceneName(c), LoadSceneMode.Additive);
                //scena koja nije u Build Profiles vrati null (tipicna greska sa slajda 17);
                //bez ove provjere slijedi NullReferenceException u sljedecem retku
                if (op == null)
                {
                    Debug.LogError($"{SceneName(c)} nije u Build Profiles. " +
                        "Tools -> Chunks -> Add Chunks To Build Profiles " +
                        "(ili koristi GameObject \"ChunkStreamer (Addressables)\").");
                    continue;
                }
                op.completed += _ => Refresh();   // kad zavrsi: treba li ga vec maknuti?
                _chunks.Add(c, op);
                Debug.Log($"Load {SceneName(c)}");
            }

        _toUnload.Clear();
        foreach (KeyValuePair<Vector2Int, AsyncOperation> pair in _chunks)
            if (pair.Value.isDone && Distance(pair.Key, _currentCell) > _unloadRadius)
                _toUnload.Add(pair.Key);

        foreach (Vector2Int c in _toUnload)
        {
            _chunks.Remove(c);
            SceneManager.UnloadSceneAsync(SceneName(c));
            Debug.Log($"Unload {SceneName(c)}");
        }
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
                Gizmos.color = _chunks.ContainsKey(c) ? Color.green : Color.gray;
                Vector3 center = new((x + 0.5f) * _chunkSize, 0f, (z + 0.5f) * _chunkSize);
                Gizmos.DrawWireCube(center, new Vector3(_chunkSize, 0.1f, _chunkSize) * 0.98f);
            }
    }
}
