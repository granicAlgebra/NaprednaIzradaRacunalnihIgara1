using UnityEngine;
using UnityEngine.Pool;

//Pool zivi u CORE sceni - instance zato prezive unload chunka i mogu se ponovno iskoristiti.
//Chunk ga trazi s FindFirstObjectByType i vraca sve svoje instance u OnDestroy.
public class CubePool : MonoBehaviour
{
    [SerializeField] Material _material;
    [SerializeField] int _defaultCapacity = 600;

    ObjectPool<GameObject> _pool;

    public int CountActive => _pool?.CountActive ?? 0;
    public int CountInactive => _pool?.CountInactive ?? 0;

    void Awake()
    {
        _pool = new ObjectPool<GameObject>(
            createFunc: Create,
            actionOnGet: o => o.SetActive(true),
            actionOnRelease: o => o.SetActive(false),
            actionOnDestroy: Destroy,
            defaultCapacity: _defaultCapacity);
    }

    GameObject Create()
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "Pooled";
        cube.transform.SetParent(transform, false);
        cube.transform.localScale = Vector3.one * 0.5f;
        Destroy(cube.GetComponent<Collider>());   // demo je samo crtanje, fizika nije potrebna
        if (_material != null) cube.GetComponent<Renderer>().sharedMaterial = _material;
        return cube;
    }

    public GameObject Get() => _pool.Get();

    public void Release(GameObject instance)
    {
        if (instance == null) return;
        instance.transform.SetParent(transform, false);
        _pool.Release(instance);
    }
}
