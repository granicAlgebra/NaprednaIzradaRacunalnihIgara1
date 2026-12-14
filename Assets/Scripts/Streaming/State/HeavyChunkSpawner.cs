using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Teski chunk: 500 objekata pri ulasku.
//  _sliced iskljuceno -> sve u jednom frameu: spike koji se vidi u Profileru
//  _sliced ukljuceno  -> najvise _budgetMs po frameu, posao se razlije kroz nekoliko frameova
public class HeavyChunkSpawner : MonoBehaviour
{
    [SerializeField] int _count = 500;
    [SerializeField] bool _sliced = true;
    [SerializeField] float _budgetMs = 2f;
    [SerializeField] float _area = 18f;
    [SerializeField] float _height = 1f;

    readonly List<GameObject> _spawned = new();
    CubePool _pool;

    void Start()
    {
        _pool = FindFirstObjectByType<CubePool>();
        if (_pool == null)
        {
            Debug.LogError("HeavyChunkSpawner: nema CubePool u core sceni " +
                "(Tools -> V11 -> 2. Teski chunk).");
            return;
        }

        List<Vector3> points = Points();
        if (_sliced) StartCoroutine(SpawnSliced(points));
        else SpawnAll(points);
    }

    List<Vector3> Points()
    {
        //Random.InitState: iste pozicije pri svakom ulasku u chunk, da se mjerenja mogu usporediti
        Random.State state = Random.state;
        Random.InitState(name.GetHashCode());
        List<Vector3> points = new List<Vector3>(_count);
        for (int i = 0; i < _count; i++)
            points.Add(transform.position + new Vector3(
                Random.Range(-_area, _area) * 0.5f, _height, Random.Range(-_area, _area) * 0.5f));
        Random.state = state;
        return points;
    }

    void SpawnAll(List<Vector3> points)
    {
        foreach (Vector3 p in points) Spawn(p);
        Debug.Log($"{name}: {_spawned.Count} objekata odjednom (spike u Profileru)");
    }

    IEnumerator SpawnSliced(List<Vector3> points)
    {
        System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
        int frames = 1;
        foreach (Vector3 p in points)
        {
            Spawn(p);
            if (watch.Elapsed.TotalMilliseconds > _budgetMs)
            {
                yield return null;   // ostatak u sljedecem frameu
                frames++;
                watch.Restart();
            }
        }
        Debug.Log($"{name}: {_spawned.Count} objekata kroz {frames} frameova (budzet {_budgetMs} ms)");
    }

    void Spawn(Vector3 position)
    {
        GameObject instance = _pool.Get();
        instance.transform.position = position;
        _spawned.Add(instance);
    }

    //chunk se oslobada: instance iz poola su u CORE sceni i ne nestaju same -
    //bez ovoga ostaju zombiji bez chunka
    void OnDestroy()
    {
        if (_pool == null) return;
        foreach (GameObject instance in _spawned) _pool.Release(instance);
        _spawned.Clear();
    }
}
