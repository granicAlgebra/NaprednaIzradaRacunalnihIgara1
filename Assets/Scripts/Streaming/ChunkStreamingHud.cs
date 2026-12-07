using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;

//Alatna traka za mjerenje na vjezbama:
//  1..4 = Application.backgroundLoadingPriority (slajd 14)
//  U    = Resources.UnloadUnusedAssets (slajd 15)
//  T    = teleport na nasumicnu celiju (slajd 17)
public class ChunkStreamingHud : MonoBehaviour
{
    [SerializeField] Transform _player;
    [SerializeField] float _chunkSize = 20f;
    [SerializeField] int _gridSize = 5;
    [SerializeField] ThreadPriority _startPriority = ThreadPriority.Normal;

    private float _smoothedFrameMs;

    void Awake()
    {
        Application.backgroundLoadingPriority = _startPriority;
    }

    void Update()
    {
        _smoothedFrameMs = Mathf.Lerp(_smoothedFrameMs, Time.unscaledDeltaTime * 1000f, 0.1f);

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        //koliko vremena po frameu smije ici na ucitavanje: nize = glade, ali sporije
        //(brojevi, ne F1-F4: F1 je Help a F2 Rename u Editoru pa ih Editor pojede)
        if (keyboard.digit1Key.wasPressedThisFrame) SetPriority(ThreadPriority.Low);          // ~2 ms
        if (keyboard.digit2Key.wasPressedThisFrame) SetPriority(ThreadPriority.BelowNormal);  // ~4 ms
        if (keyboard.digit3Key.wasPressedThisFrame) SetPriority(ThreadPriority.Normal);       // ~10 ms
        if (keyboard.digit4Key.wasPressedThisFrame) SetPriority(ThreadPriority.High);         // ~50 ms

        //UnloadSceneAsync unisti objekte, ali asseti ostaju u memoriji dok se ovo ne pozove
        if (keyboard.uKey.wasPressedThisFrame)
        {
            Resources.UnloadUnusedAssets();
            Debug.Log("Resources.UnloadUnusedAssets()");
        }

        //streamer mora raditi s bilo kojom celijom, ne samo sa susjednom
        if (keyboard.tKey.wasPressedThisFrame) Teleport();
    }

    void SetPriority(ThreadPriority priority)
    {
        Application.backgroundLoadingPriority = priority;
        Debug.Log($"backgroundLoadingPriority = {priority}");
    }

    void Teleport()
    {
        Vector2Int cell = new(Random.Range(0, _gridSize), Random.Range(0, _gridSize));
        Vector3 position = _player.position;
        position.x = (cell.x + 0.5f) * _chunkSize;
        position.z = (cell.y + 0.5f) * _chunkSize;
        _player.position = position;
        Debug.Log($"Teleport u celiju {cell.x}_{cell.y}");
    }

    void OnGUI()
    {
        int loadedChunks = 0;
        for (int i = 0; i < SceneManager.sceneCount; i++)
            if (SceneManager.GetSceneAt(i).name.StartsWith("Chunk_")) loadedChunks++;

        Vector2Int cell = new(
            Mathf.FloorToInt(_player.position.x / _chunkSize),
            Mathf.FloorToInt(_player.position.z / _chunkSize));

        float totalMb = Profiler.GetTotalAllocatedMemoryLong() / (1024f * 1024f);
        float reservedMb = Profiler.GetTotalReservedMemoryLong() / (1024f * 1024f);

        string text =
            $"celija: {cell.x}_{cell.y}\n" +
            $"ucitanih chunkova: {loadedChunks}\n" +
            $"frame: {_smoothedFrameMs:0.0} ms\n" +
            $"memorija: {totalMb:0} / {reservedMb:0} MB\n" +
            $"loading priority: {Application.backgroundLoadingPriority}\n" +
            "\n1-4 priority   U unload assets\nT teleport   E baci loot";

        GUI.Box(new Rect(10, 10, 260, 145), GUIContent.none);
        GUI.Label(new Rect(20, 16, 250, 135), text);
    }
}
