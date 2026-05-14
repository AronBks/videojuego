using UnityEngine;
using UnityEngine.InputSystem; // Importante para Unity 6 / Input System

public class FPS_Shoot : MonoBehaviour
{
    [Header("Configuración de Disparo")]
    public Transform cam;
    public LayerMask whatCanShoot;
    public float range = 100f; // Limitamos el rango para que sea más realista

    [Header("Efectos Visuales (Opcional)")]
    public GameObject impactEffectPrefab; // Agujero de bala o chispas
    public GameObject enemyHitEffectPrefab; // Efecto especial cuando le das a un enemigo

    private void Update()
    {
        // Detectar el clic izquierdo con el nuevo Input System
        if (Mouse.current.leftButton.wasPressedThisFrame)   
        {
            Shoot();
        }
    }
        
    void Shoot()
    {
        RaycastHit hit;
            
        // Ahora usamos 'range' en lugar de Infinity para tener más control
        if (Physics.Raycast(cam.position, cam.forward, out hit, range, whatCanShoot))
        {
            // 1. Verificamos si lo que golpeamos es un Enemigo (debes ponerle el Tag "Enemy" en el Inspector)
            if (hit.collider.CompareTag("Enemy"))
            {
                // Mensaje en ROJO para que resalte
                Debug.Log("<color=red><b>¡AHI LE DISTE!</b></color> Impacto crítico en: " + hit.collider.name);

                // Si tienes un efecto de sangre o impacto fuerte:
                if (enemyHitEffectPrefab != null)
                    Instantiate(enemyHitEffectPrefab, hit.point, Quaternion.LookRotation(hit.normal));
            }
            else
            {
                // Mensaje en GRIS/BLANCO para el terreno o decorado
                Debug.Log("<color=white>Impacto en terreno:</color> " + hit.collider.name);

                // Efecto de impacto en pared/suelo:
                if (impactEffectPrefab != null)
                    Instantiate(impactEffectPrefab, hit.point, Quaternion.LookRotation(hit.normal));
            }

            // Opcional: Dibujar una línea en la escena para debuguear (solo visible en el editor)
            Debug.DrawLine(cam.position, hit.point, Color.green, 1f);
        }
        else
        {
            Debug.Log("Disparo al aire... no impactó nada.");
        }
    }
}