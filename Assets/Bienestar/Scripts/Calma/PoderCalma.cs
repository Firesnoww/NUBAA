using UnityEngine;

public class PoderCalma : MonoBehaviour
{
    [Header("Configuración de Calma")]

    [Tooltip("Punto desde donde se origina el poder.")]
    [SerializeField]
    private Transform origenPoder;

    [Tooltip("Radio del área afectada.")]
    [SerializeField]
    private float radioCalma = 5f;

    [Tooltip("Capas que pueden ser afectadas por Calma.")]
    [SerializeField]
    private LayerMask capasAfectadas;

    [Tooltip("Tecla temporal para probar el poder.")]
    [SerializeField]
    private KeyCode teclaActivacion = KeyCode.Q;


    private void Awake()
    {
        if (origenPoder == null)
        {
            origenPoder = transform;
        }
    }


    private void Update()
    {
        // Esto sirve para probar el poder.
        // Después puedes llamar ActivarCalma() desde otro sistema.
        if (Input.GetKeyDown(teclaActivacion))
        {
            ActivarCalma();
        }
    }


    public void ActivarCalma()
    {
        Vector3 centroPoder = origenPoder.position;

        Collider[] objetosDetectados = Physics.OverlapSphere(
            centroPoder,
            radioCalma,
            capasAfectadas,
            QueryTriggerInteraction.Collide
        );

        foreach (Collider objetoDetectado in objetosDetectados)
        {
            MovimientoFlotante objetoFlotante =
                objetoDetectado.GetComponentInParent<MovimientoFlotante>();

            if (objetoFlotante == null)
                continue;

            objetoFlotante.Disipar(centroPoder);
        }
    }


    private void OnDrawGizmosSelected()
    {
        Transform origen =
            origenPoder != null ? origenPoder : transform;

        Gizmos.DrawWireSphere(
            origen.position,
            radioCalma
        );
    }
}