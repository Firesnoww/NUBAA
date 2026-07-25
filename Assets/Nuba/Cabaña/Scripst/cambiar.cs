using UnityEngine;
using UnityEngine.SceneManagement;

public class cambiar : MonoBehaviour
{
    [Header("Escena a cargar")]
    [Tooltip("Nombre exacto de la escena que quieres cargar.")]
    public string nombreEscenaSiguiente;

    [Header("Configuración")]
    [Tooltip("Evita que se cargue varias veces si el usuario presiona muchas teclas.")]
    public bool bloquearDespuesDePresionar = true;

    private bool yaPresiono;

    private void Update()
    {
        if (bloquearDespuesDePresionar && yaPresiono)
            return;

        if (Input.anyKeyDown)
        {
            yaPresiono = true;
            SceneManager.LoadScene(nombreEscenaSiguiente);
        }
    }
}
