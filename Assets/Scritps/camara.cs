using UnityEngine;
using UnityEngine.InputSystem;

public class FPS_Controls : MonoBehaviour
{
    [Header("Referencias")]
    public Transform camaraPOV; // Arrastra aquí tu RobotCamera

    [Header("Ajustes")]
    public float velocidad = 5.0f;
    public float sensibilidadMouse = 0.1f; // Ajusta según necesites

    private CharacterController _controller;
    private float _rotacionX = 0f;

    void Start()
    {
        _controller = GetComponent<CharacterController>();

        // Bloquear el mouse en el centro
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // --- 1. ROTACIÓN (POV) ---
        Vector2 mouseDelta = Mouse.current.delta.ReadValue() * sensibilidadMouse;

        // Rotación Horizontal (Gira todo el robot)
        transform.Rotate(Vector3.up * mouseDelta.x);

        // Rotación Vertical (Solo la cámara mira arriba/abajo)
        _rotacionX -= mouseDelta.y;
        _rotacionX = Mathf.Clamp(_rotacionX, -80f, 80f); // Limitar para no romperse el cuello

        if (camaraPOV != null)
        {
            camaraPOV.localRotation = Quaternion.Euler(_rotacionX, 0f, 0f);
        }

        // --- 2. MOVIMIENTO ---
        float moveX = 0;
        float moveZ = 0;

        if (Keyboard.current.wKey.isPressed) moveZ = 1;
        if (Keyboard.current.sKey.isPressed) moveZ = -1;
        if (Keyboard.current.aKey.isPressed) moveX = -1;
        if (Keyboard.current.dKey.isPressed) moveX = 1;

        Vector3 move = transform.right * moveX + transform.forward * moveZ;

        // Aplicar movimiento y gravedad
        _controller.Move((move * velocidad + Vector3.down * 9.81f) * Time.deltaTime);
    }
}