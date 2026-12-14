using UnityEngine;
using UnityEngine.InputSystem;

//Interakcija igraca: F otvara najblizu skrinju u dometu.
//Igrac je u core sceni, skrinje u chunk scenama - zato se traze po tipu, bez referenci.
public class ChestInteractor : MonoBehaviour
{
    [SerializeField] float _range = 4f;

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.fKey.wasPressedThisFrame) return;

        Chest nearest = null;
        float nearestDistance = _range;
        foreach (Chest chest in FindObjectsByType<Chest>(FindObjectsSortMode.None))
        {
            float distance = Vector3.Distance(transform.position, chest.transform.position);
            if (distance > nearestDistance) continue;
            nearest = chest;
            nearestDistance = distance;
        }

        if (nearest == null)
        {
            Debug.Log("Nema skrinje u dometu.");
            return;
        }

        nearest.Open();
        Debug.Log($"Otvorena {nearest.name} ({nearest.gameObject.scene.name})");
    }
}
