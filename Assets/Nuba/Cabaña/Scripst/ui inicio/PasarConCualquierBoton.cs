using UnityEngine;
using UnityEngine.SceneManagement;

public class PasarConCualquierBoton : MonoBehaviour
{
    [Header("Nombre exacto de la escena")]
    public string nombreEscena;

    public void IrAEscena()
    {
        if (string.IsNullOrEmpty(nombreEscena))
        {
            Debug.LogWarning("No se asignó ninguna escena.");
            return;
        }

        SceneManager.LoadScene(nombreEscena);
    }
}