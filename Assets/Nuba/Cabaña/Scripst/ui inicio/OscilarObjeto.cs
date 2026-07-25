using UnityEngine;

public class OscilarYRotarObjeto : MonoBehaviour
{
    [Header("Oscilación")]
    [Tooltip("Qué tan lejos se mueve.")]
    public float amplitud = 0.1f;

    [Tooltip("Velocidad del movimiento.")]
    public float velocidadOscilacion = 1f;

    [Tooltip("Dirección del movimiento.")]
    public Vector3 direccionMovimiento = Vector3.up;

    [Header("Rotación")]
    [Tooltip("Velocidad de rotación en X.")]
    public float rotacionX = 0f;

    [Tooltip("Velocidad de rotación en Y.")]
    public float rotacionY = 0f;

    [Tooltip("Velocidad de rotación en Z.")]
    public float rotacionZ = 20f;

    private Vector3 posicionInicial;

    private void Start()
    {
        posicionInicial = transform.localPosition;
    }

    private void Update()
    {
        // OSCILACIÓN
        float movimiento =
            Mathf.Sin(Time.time * velocidadOscilacion) * amplitud;

        transform.localPosition =
            posicionInicial +
            (direccionMovimiento.normalized * movimiento);

        // ROTACIÓN
        transform.Rotate(
            rotacionX * Time.deltaTime,
            rotacionY * Time.deltaTime,
            rotacionZ * Time.deltaTime
        );
    }
}