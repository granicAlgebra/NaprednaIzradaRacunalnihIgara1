using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

//Slajd 13: Instantiate u igri stvara objekt u AKTIVNOJ sceni (core), ne u chunku.
//Loot iz zombija tako ostaje u core sceni i ne nestaje kad se chunk oslobodi.
//E = baci loot kod igraca. Kvacica _moveToChunkScene pokazuje razliku:
//  iskljuceno -> loot ostaje u Core i gomila se kroz cijelu igru
//  ukljuceno  -> SceneManager.MoveGameObjectToScene ga stavi u chunk scenu
public class ChunkSpawnDemo : MonoBehaviour
{
    [SerializeField] Transform _player;
    [SerializeField] float _chunkSize = 20f;
    [SerializeField] bool _moveToChunkScene = true;
    [SerializeField] Material _lootMaterial;

    void OnEnable()
    {
        Debug.Log($"ChunkSpawnDemo spreman, E baca loot. _player = " +
                  (_player == null ? "NIJE POSTAVLJEN" : _player.name));
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;
        if (!keyboard.eKey.wasPressedThisFrame) return;

        if (_player == null)
        {
            Debug.LogError("ChunkSpawnDemo: _player nije postavljen u Inspectoru.");
            return;
        }

        GameObject loot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        loot.name = "Loot";
        loot.transform.localScale = Vector3.one;
        loot.transform.position = _player.position + new Vector3(
            Random.Range(-2.5f, 2.5f), 0.5f, Random.Range(-2.5f, 2.5f));
        if (_lootMaterial != null) loot.GetComponent<Renderer>().sharedMaterial = _lootMaterial;

        Scene chunk = SceneManager.GetSceneByName(ChunkNameAt(loot.transform.position));
        if (_moveToChunkScene && chunk.IsValid() && chunk.isLoaded)
        {
            SceneManager.MoveGameObjectToScene(loot, chunk);
            Debug.Log($"Loot je u {chunk.name} - nestat ce zajedno s chunkom");
        }
        else
        {
            Debug.Log($"Loot je u {loot.scene.name} - ostaje dok traje igra");
        }
    }

    string ChunkNameAt(Vector3 position)
    {
        int x = Mathf.FloorToInt(position.x / _chunkSize);
        int z = Mathf.FloorToInt(position.z / _chunkSize);
        return $"Chunk_{x}_{z}";
    }
}
