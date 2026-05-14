using UnityEngine;
using UnityEngine.InputSystem;

public class movimiento : MonoBehaviour
{
    public float velocidad = 5f;   
    public float rotacion = 200f;
    // Update is called once per frame
    void Update()
    {
        float moverZ = Input.GetAxis("Vertical");
        float rotarX = Input.GetAxis("Horizontal");


        transform.Translate(Vector3.forward * moverZ * velocidad * Time.deltaTime);
        transform.Rotate(Vector3.up * rotarX * rotacion * Time.deltaTime);
    }
}
