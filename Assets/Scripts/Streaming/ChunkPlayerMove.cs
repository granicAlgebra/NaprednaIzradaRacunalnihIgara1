using UnityEngine;
using UnityEngine.InputSystem;

//Kocka-igrac za demonstraciju streaminga: WASD / strelice, shift = brze
//(da se brzo prijede preko vise chunkova odjednom).
public class ChunkPlayerMove : MonoBehaviour
{
    [SerializeField] float _speed = 12f;
    [SerializeField] float _sprintMultiplier = 3f;

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        Vector3 direction = Vector3.zero;
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) direction += Vector3.forward;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) direction += Vector3.back;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) direction += Vector3.left;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) direction += Vector3.right;
        if (direction == Vector3.zero) return;

        float speed = _speed;
        if (keyboard.leftShiftKey.isPressed) speed = speed * _sprintMultiplier;
        transform.position += direction.normalized * (speed * Time.deltaTime);
    }
}
