using UnityEngine;

//Kamera iznad igraca. Offset se uzima iz scene na pocetku, pa se kut
//i udaljenost namjestaju u Editoru, a ne u kodu.
public class ChunkCameraFollow : MonoBehaviour
{
    [SerializeField] Transform _player;
    [SerializeField] float _smooth = 8f;

    private Vector3 _offset;

    void Start()
    {
        _offset = transform.position - _player.position;
    }

    // LateUpdate da se kamera mice nakon igraca (inace trza)
    void LateUpdate()
    {
        Vector3 target = _player.position + _offset;
        transform.position = Vector3.Lerp(transform.position, target, _smooth * Time.deltaTime);
    }
}
