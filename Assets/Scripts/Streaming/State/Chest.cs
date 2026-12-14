using UnityEngine;

//Skrinja u chunk sceni: izgled se cita iz WorldStatea, ne iz scene.
//Otvaranje javlja core sceni (MarkDone) - inace se promjena izgubi pri unloadu.
[RequireComponent(typeof(PersistentId))]
public class Chest : MonoBehaviour, IChunkObject
{
    [SerializeField] GameObject _closed;
    [SerializeField] GameObject _opened;

    WorldState _world;
    string _id;

    public bool IsOpen => _world != null && _world.IsDone(_id);

    public void Init(WorldState world)
    {
        _world = world;
        _id = GetComponent<PersistentId>().Id;
        Show(_world.IsDone(_id));   // stanje iz WorldStatea, ne iz scene
    }

    //zove interakcija igraca (ChestInteractor, tipka F)
    public void Open()
    {
        if (_world == null)
        {
            Debug.LogError($"{name}: Init jos nije pozvan - streamer nije predao WorldState.");
            return;
        }
        _world.MarkDone(_id);
        Show(true);
    }

    void Show(bool opened)
    {
        if (_closed != null) _closed.SetActive(!opened);
        if (_opened != null) _opened.SetActive(opened);
    }
}
