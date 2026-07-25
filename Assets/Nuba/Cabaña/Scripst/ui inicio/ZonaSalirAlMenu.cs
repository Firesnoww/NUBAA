using UnityEngine;
using UnityEngine.SceneManagement;

public class ZonaSalirAlMenu : MonoBehaviour
{
    public string nombreEscenaMenu = "Menu";
    public KeyCode teclaSalir = KeyCode.E;
    public GameObject interfazSalir;

    private bool jugadorDentro;
    private bool yaCambioEscena;

    private void Start()
    {
        if (interfazSalir != null)
            interfazSalir.SetActive(false);
    }

    private void Update()
    {
        if (!jugadorDentro || yaCambioEscena)
            return;

        if (Input.GetKeyDown(teclaSalir))
        {
            yaCambioEscena = true;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            SceneManager.LoadScene(nombreEscenaMenu);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        jugadorDentro = true;
        if (interfazSalir != null) interfazSalir.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        jugadorDentro = false;
        if (interfazSalir != null) interfazSalir.SetActive(false);
    }
}