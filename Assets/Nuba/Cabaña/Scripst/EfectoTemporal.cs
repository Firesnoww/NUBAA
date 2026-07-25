using UnityEngine;

public class EfectoTemporal : MonoBehaviour
{
    [Header("Duración antes de destruirse")]
    public float duracion = 2f;

    private void Start()
    {
        Destroy(gameObject, duracion);
    }
}