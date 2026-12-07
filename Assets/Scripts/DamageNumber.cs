using UnityEngine;
using UnityEngine.Pool;
using TMPro;

//Broj stete koji odleti iznad glave i nestane. Stvara ga DamageNumberSpawner iz poola.
public class DamageNumber : MonoBehaviour
{
    public float Lifetime = 0.9f;
    public float RiseSpeed = 1.6f;

    private TextMeshPro text;
    private float age;
    private Vector3 drift;
    private Vector3 baseScale;
    private IObjectPool<DamageNumber> pool;

    void Awake()
    {
        text = GetComponent<TextMeshPro>();
        baseScale = transform.localScale;
    }

    //Poziva ga spawner nakon Get - objekt iz poola nije nov, pa se ovdje postavlja SVE stanje
    public void Show(Vector3 position, int amount, Color color, IObjectPool<DamageNumber> pool)
    {
        this.pool = pool;
        age = 0;
        drift = new Vector3(Random.Range(-0.4f, 0.4f), 0, 0);
        transform.position = position;
        transform.localScale = baseScale;
        text.SetText("{0}", amount);
        text.color = color;
        text.alpha = 1;
    }

    void LateUpdate()
    {
        age += Time.deltaTime;
        float t = age / Lifetime;
        if (t >= 1)
        {
            pool.Release(this); //umjesto Destroy
            return;
        }
        transform.position += (Vector3.up * RiseSpeed * (1 - t) + drift) * Time.deltaTime;
        //kratki "pop" na pocetku
        float pop = t < 0.15f ? Mathf.Lerp(0.6f, 1.3f, t / 0.15f) : Mathf.Lerp(1.3f, 1f, (t - 0.15f) / 0.85f);
        transform.localScale = baseScale * pop;
        text.alpha = t < 0.6f ? 1 : 1 - (t - 0.6f) / 0.4f;
        //okreni prema kameri
        if (Camera.main != null)
        {
            transform.rotation = Camera.main.transform.rotation;
        }
    }

    internal static void Spawn(Vector3 vector3, int taken, Color color)
    {
        //throw new System.NotImplementedException();
    }
}
