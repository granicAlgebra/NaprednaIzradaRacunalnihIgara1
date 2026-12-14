using UnityEngine;
using UnityEngine.SceneManagement;

//Jeftina verzija chunka (jedan mesh, jedan materijal, bez skripti) koja stalno stoji u CORE sceni.
//Chunk ucitan -> proxy se sakrije; chunk oslobodjen -> proxy se pokaze, pa horizont nije prazan.
public class ChunkProxy : MonoBehaviour
{
    [SerializeField] int _x;
    [SerializeField] int _z;
    [SerializeField] float _interval = 0.25f;   // provjera nekoliko puta u sekundi je dosta

    Renderer _renderer;
    string _sceneName;
    float _next;

    public void Setup(int x, int z)
    {
        _x = x;
        _z = z;
    }

    void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _sceneName = $"Chunk_{_x}_{_z}";
    }

    void LateUpdate()
    {
        if (Time.unscaledTime < _next) return;
        _next = Time.unscaledTime + _interval;

        Scene scene = SceneManager.GetSceneByName(_sceneName);
        bool loaded = scene.IsValid() && scene.isLoaded;
        if (_renderer.enabled == loaded) _renderer.enabled = !loaded;
    }
}
