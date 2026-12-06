using UnityEngine;
using UnityEngine.Pool;

//Brojevi stete iz poola: stvore se jednom i ponovno koriste (umjesto Resources.Load + Instantiate po pogotku)
public class DamageNumberSpawner : MonoBehaviour
{
    [SerializeField] DamageNumber _prefab;
    [SerializeField] int _defaultCapacity = 20;
    [SerializeField] int _maxSize = 100;

    ObjectPool<DamageNumber> _pool;

    void Awake()
    {
        _pool = new ObjectPool<DamageNumber>(
            createFunc: () => Instantiate(_prefab, transform),
            actionOnGet: n => n.gameObject.SetActive(true),
            actionOnRelease: n => n.gameObject.SetActive(false),
            actionOnDestroy: n => Destroy(n.gameObject),
            collectionCheck: true,
            defaultCapacity: _defaultCapacity,
            maxSize: _maxSize);
    }

    public void Spawn(Vector3 position, int amount, Color color)
    {
        DamageNumber number = _pool.Get();
        number.Show(position, amount, color, _pool);
    }
}
