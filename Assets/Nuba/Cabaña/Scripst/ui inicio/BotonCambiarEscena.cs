using UnityEngine;
using UnityEngine.SceneManagement;

public class BotonCambiarEscena : MonoBehaviour
{
    [Header("Escena a cargar")]
    public string nombreEscena;

    public void CambiarEscena()
    {
        if (string.IsNullOrEmpty(nombreEscena))
        {
            Debug.LogWarning("No hay nombre de escena asignado.");
            return;
        }

        SceneManager.LoadScene(nombreEscena);
    }
}