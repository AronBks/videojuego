using UnityEngine;
using UnityEngine.InputSystem;

public class RobotControlador : MonoBehaviour
{
    public Transform camaraPOV;
    public float velocidad = 5.0f;
    public float sensibilidadMouse = 0.1f;
    public float gravedad = -9.81f;
    public float fuerzaSalto = 1.5f;

    private CharacterController _controller;
    private Animator _animator;
    private float _rotacionX = 0f;
    private float _velocidadVertical;

    void Start()
    {
        _controller = GetComponent<CharacterController>();
        _animator = GetComponent<Animator>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // 1. ROTACIÓN
        Vector2 mouseDelta = Mouse.current.delta.ReadValue() * sensibilidadMouse;
        transform.Rotate(Vector3.up * mouseDelta.x);

        _rotacionX -= mouseDelta.y;
        _rotacionX = Mathf.Clamp(_rotacionX, -80f, 80f);

        if (camaraPOV != null)
            camaraPOV.localRotation = Quaternion.Euler(_rotacionX, 0f, 0f);

        // 2. MOVIMIENTO
        float x = (Keyboard.current.dKey.isPressed ? 1 : 0) - (Keyboard.current.aKey.isPressed ? 1 : 0);
        float z = (Keyboard.current.wKey.isPressed ? 1 : 0) - (Keyboard.current.sKey.isPressed ? 1 : 0);

        Vector3 inputDir = new Vector3(x, 0, z).normalized;
        Vector3 move = transform.right * inputDir.x + transform.forward * inputDir.z;

        // Gravedad y Salto
        if (_controller.isGrounded)
        {
            if (_velocidadVertical < 0) _velocidadVertical = -2f;

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                _velocidadVertical = Mathf.Sqrt(fuerzaSalto * -2f * gravedad);
                TrySetTrigger("Saltar");
            }
        }

        _velocidadVertical += gravedad * Time.deltaTime;
                
        Vector3 finalMove = move * velocidad;
        finalMove.y = _velocidadVertical;

        _controller.Move(finalMove * Time.deltaTime);

        // 3. ANIMACIONES
        if (_animator != null)
        {
            TrySetFloat("Velocidad", inputDir.magnitude);
            TrySetBool("EstaEnSuelo", _controller.isGrounded);
        }
    }

    // Funciones de seguridad para evitar errores en la consola
    private void TrySetFloat(string name, float value)
    {
        if (HasParameter(name)) _animator.SetFloat(name, value);
    }
    private void TrySetBool(string name, bool value)
    {
        if (HasParameter(name)) _animator.SetBool(name, value);
    }
    private void TrySetTrigger(string name)
    {
        if (HasParameter(name)) _animator.SetTrigger(name);
    }

    private bool HasParameter(string name)
    {
        if (_animator == null) return false;
        foreach (AnimatorControllerParameter param in _animator.parameters)
        {
            if (param.name == name) return true;
        }
        return false;
    }
}