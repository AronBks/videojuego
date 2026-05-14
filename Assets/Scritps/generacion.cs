using UnityEngine;
using System.Collections.Generic;

public class Generacion : MonoBehaviour
{
    [System.Serializable]
    public class ObjetoConfig
    {
        public string nombre;
        public GameObject prefab;
        [Range(0, 100)] public int probabilidad = 50; // Qué tan común es
        public float escalaMin = 0.8f;
        public float escalaMax = 1.5f;
        public bool rotacionAleatoriaY = true;
        public float radioColision = 2f; // Espacio libre necesario alrededor
        public float espacioMinimoAdicional = 0.5f; // Espacio extra para evitar solapamientos
        public bool usarBoundsReales = true; // Calcular tamaño real del prefab
    }

    [Header("Configuracion de Objetos")]
    public List<ObjetoConfig> objetosAGenerar;

    [Header("Parametros de Area")]
    public int cantidadTotal = 50;        // Cuantos objetos queremos en total
    public float radioGeneracion = 50f;   // Distancia desde el centro
    public float radioSeguridadPlayer = 5f; // No generar nada cerca del player
    public LayerMask capaSuelo;           // Para detectar donde poner el objeto
    public LayerMask capaObstaculos;      // Para evitar poner objetos sobre otros

    [Header("Referencia")]
    public Transform player;

    // Lista para rastrear objetos ya generados y sus radios ocupados
    private List<GeneratedObject> objetosGenerados = new List<GeneratedObject>();

    private class GeneratedObject
    {
        public Vector3 posicion;
        public float radioEfectivo;
    }

    void Start()
    {
        if (player == null) player = GameObject.FindWithTag("Player").transform;

        GenerarEntorno();
    }

    void GenerarEntorno()
    {
        objetosGenerados.Clear();
        int generados = 0;
        int intentos = 0;
        int maxIntentos = cantidadTotal * 15; // Más intentos para encontrar sitios libres

        while (generados < cantidadTotal && intentos < maxIntentos)
        {
            intentos++;

            // 1. Calcular posicion aleatoria
            Vector2 puntoRandom = Random.insideUnitCircle * radioGeneracion;
            Vector3 posicionIntento = new Vector3(
                player.position.x + puntoRandom.x,
                player.position.y + 100f,
                player.position.z + puntoRandom.y
            );

            // 2. Comprobar distancia al jugador
            if (Vector3.Distance(new Vector3(posicionIntento.x, player.position.y, posicionIntento.z), player.position) < radioSeguridadPlayer)
                continue;

            // 3. Raycast que detecta el suelo
            if (Physics.Raycast(posicionIntento, Vector3.down, out RaycastHit hit, 200f, capaSuelo))
            {
                ObjetoConfig config = SeleccionarObjetoAleatorio();
                if (config != null && config.prefab != null)
                {
                    // Calcular el espacio real que ocupa el objeto
                    float radioEfectivo = CalcularRadioEfectivo(config);

                    // 4. VALIDACIÓN ANTI-SOLAPAMIENTO
                    bool hayConflicto = false;

                    // A) Comprobar contra objetos ya puestos en esta ejecución
                    foreach (var objGen in objetosGenerados)
                    {
                        float distanciaEntre = Vector3.Distance(hit.point, objGen.posicion);
                        // Sumamos los radios de ambos + un pequeño margen
                        float espacioNecesario = radioEfectivo + objGen.radioEfectivo + 0.2f;

                        if (distanciaEntre < espacioNecesario)
                        {
                            hayConflicto = true;
                            break;
                        }
                    }

                    if (hayConflicto) continue;

                    // B) Comprobar contra colliders físicos (árboles manuales, rocas, etc.)
                    Collider[] collidersCerca = Physics.OverlapSphere(hit.point, radioEfectivo);
                    foreach (var col in collidersCerca)
                    {
                        if (col != hit.collider && col.transform != player)
                        {
                            hayConflicto = true;
                            break;
                        }
                    }

                    if (hayConflicto) continue;

                    // 5. Instanciar
                    GameObject nuevoObjeto = Instantiate(config.prefab, hit.point, Quaternion.identity, transform);

                    // Cambiar capa para que los siguientes raycasts no lo detecten como suelo
                    SetLayerRecursive(nuevoObjeto, 2); // Capa 2 es 'Ignore Raycast'

                    // MEJORA DE ESCALA
                    float eMin = config.escalaMin <= 0 ? 0.8f : config.escalaMin;
                    float eMax = config.escalaMax <= 0 ? 1.2f : config.escalaMax;
                    float escala = Random.Range(eMin, eMax);
                    nuevoObjeto.transform.localScale = Vector3.one * escala;

                    if (config.rotacionAleatoriaY)
                    {
                        nuevoObjeto.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360f), 0);
                    }

                    // Guardar datos para que el siguiente objeto sepa que aquí ya hay algo
                    objetosGenerados.Add(new GeneratedObject
                    {
                        posicion = hit.point,
                        radioEfectivo = radioEfectivo
                    });

                    generados++;
                }
            }
        }

        Debug.Log($"<color=green>Generación completa:</color> {generados}/{cantidadTotal} objetos creados.");
    }

    // Esta función mide el tamaño real del prefab (incluyendo tejados y ramas)
    float CalcularRadioEfectivo(ObjetoConfig config)
    {
        if (config.usarBoundsReales && config.prefab != null)
        {
            Renderer[] renderers = config.prefab.GetComponentsInChildren<Renderer>();
            if (renderers.Length > 0)
            {
                Bounds bounds = renderers[0].bounds;
                foreach (var r in renderers) bounds.Encapsulate(r.bounds);

                // Retornamos la mitad de la diagonal mayor más el margen extra
                return (bounds.extents.magnitude * config.escalaMax) + config.espacioMinimoAdicional;
            }
        }
        return config.radioColision + config.espacioMinimoAdicional;
    }

    ObjetoConfig SeleccionarObjetoAleatorio()
    {
        int totalProb = 0;
        foreach (var obj in objetosAGenerar) totalProb += obj.probabilidad;
        if (totalProb <= 0) return null;

        int randomPoint = Random.Range(0, totalProb);
        int currentProb = 0;
        foreach (var obj in objetosAGenerar)
        {
            currentProb += obj.probabilidad;
            if (randomPoint <= currentProb) return obj;
        }
        return null;
    }

    void SetLayerRecursive(GameObject obj, int newLayer)
    {
        if (obj == null) return;
        obj.layer = newLayer;
        foreach (Transform child in obj.transform) SetLayerRecursive(child.gameObject, newLayer);
    }

    private void OnDrawGizmosSelected()
    {
        if (player == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(player.position, radioGeneracion);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(player.position, radioSeguridadPlayer);
    }
}