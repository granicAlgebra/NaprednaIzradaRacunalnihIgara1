using UnityEngine;
using UnityEngine.InputSystem;

//Composition root core scene: stvara WorldState i predaje ga streameru.
//Chunk ne zna za core, core ne zna za pojedine objekte - samo za ID-jeve.
//Izvrsava se prije ostalih skripti da streamer u prvom Updateu vec ima WorldState.
[DefaultExecutionOrder(-100)]
public class GameBootstrap : MonoBehaviour
{
    [SerializeField] ChunkStreamer _streamer;
    [SerializeField] ChunkStreamerAddressables _streamerAddressables;
    [SerializeField] Transform _player;
    [SerializeField] bool _loadSaveOnStart;
    [SerializeField] bool _showHud = true;

    public WorldState World { get; private set; }

    void Awake()
    {
        World = new WorldState();

        //ovisnost se predaje, objekt je ne trazi; reference izmedu scena se ne spremaju
        //u Inspectoru - zato se predaje u igri
        if (_streamer != null) _streamer.Construct(World);
        if (_streamerAddressables != null) _streamerAddressables.Construct(World);

        if (_loadSaveOnStart) Load();
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.f5Key.wasPressedThisFrame) Save();
        if (keyboard.f9Key.wasPressedThisFrame) Load();
    }

    void Save()
    {
        SaveSystem.Save(World, _player != null ? _player.position : Vector3.zero);
        Debug.Log($"Spremljeno ({World.Count} promjena): {SaveSystem.FilePath}");
    }

    void Load()
    {
        if (!SaveSystem.TryLoad(World, out Vector3 playerPosition))
        {
            Debug.Log("Nema save.json - ucitavanje preskoceno.");
            return;
        }

        if (_player != null) _player.position = playerPosition;

        //vec ucitani chunkovi ne prolaze kroz op.completed - stanje im se primjenjuje rucno
        if (_streamer != null) _streamer.InitLoadedChunks();
        if (_streamerAddressables != null) _streamerAddressables.InitLoadedChunks();
        Debug.Log($"Ucitano ({World.Count} promjena).");
    }

    void OnGUI()
    {
        if (!_showHud) return;
        GUI.Box(new Rect(10, 165, 260, 58), GUIContent.none);
        GUI.Label(new Rect(20, 171, 250, 48),
            $"promjena u WorldStateu: {World.Count}\n" +
            "F otvori skrinju\nF5 spremi   F9 ucitaj");
    }
}
