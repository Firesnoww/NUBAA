using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SecuenciaDialogoSprites : MonoBehaviour
{
    [Header("Primera imagen UI")]
    public Image imagenDialogo;

    [Header("Sprites de la primera imagen en orden")]
    public Sprite[] spritesDialogo;

    [Header("Segunda imagen UI")]
    public Image imagenDialogoSecundaria;

    [Header("Sprites de la segunda imagen en orden")]
    public Sprite[] spritesDialogoSecundarios;

    [Header("Objeto a desactivar al terminar")]
    public GameObject objetoADesactivarAlFinal;

    [Header("Al terminar")]
    public bool cambiarEscenaAlFinal = false;
    public string nombreEscenaSiguiente;

    public bool ocultarImagenAlFinal = true;

    private int indiceActual = 0;
    private bool dialogoTerminado = false;

    private void Start()
    {
        MostrarImagenActual();
    }

    private void Update()
    {
        if (dialogoTerminado)
            return;

        if (Input.anyKeyDown || Input.GetMouseButtonDown(0))
        {
            SiguienteDialogo();
        }
    }

    public void SiguienteDialogo()
    {
        indiceActual++;

        int cantidadMaxima = Mathf.Max(
            spritesDialogo != null ? spritesDialogo.Length : 0,
            spritesDialogoSecundarios != null ? spritesDialogoSecundarios.Length : 0
        );

        if (indiceActual < cantidadMaxima)
        {
            MostrarImagenActual();
        }
        else
        {
            TerminarDialogo();
        }
    }

    private void MostrarImagenActual()
    {
        if (imagenDialogo != null && spritesDialogo != null && indiceActual < spritesDialogo.Length)
        {
            imagenDialogo.sprite = spritesDialogo[indiceActual];
            imagenDialogo.gameObject.SetActive(true);
        }
        else if (imagenDialogo != null)
        {
            imagenDialogo.gameObject.SetActive(false);
        }

        if (imagenDialogoSecundaria != null && spritesDialogoSecundarios != null && indiceActual < spritesDialogoSecundarios.Length)
        {
            imagenDialogoSecundaria.sprite = spritesDialogoSecundarios[indiceActual];
            imagenDialogoSecundaria.gameObject.SetActive(true);
        }
        else if (imagenDialogoSecundaria != null)
        {
            imagenDialogoSecundaria.gameObject.SetActive(false);
        }
    }

    private void TerminarDialogo()
    {
        dialogoTerminado = true;

        if (objetoADesactivarAlFinal != null)
            objetoADesactivarAlFinal.SetActive(false);

        if (ocultarImagenAlFinal)
        {
            if (imagenDialogo != null)
                imagenDialogo.gameObject.SetActive(false);

            if (imagenDialogoSecundaria != null)
                imagenDialogoSecundaria.gameObject.SetActive(false);
        }

        if (cambiarEscenaAlFinal && !string.IsNullOrEmpty(nombreEscenaSiguiente))
            SceneManager.LoadScene(nombreEscenaSiguiente);
    }
}