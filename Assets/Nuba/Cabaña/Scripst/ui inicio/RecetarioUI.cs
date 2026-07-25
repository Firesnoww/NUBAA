using UnityEngine;
using UnityEngine.UI;

public class RecetarioSpritesTeclado : MonoBehaviour
{
    [Header("Panel principal")]
    public GameObject panelRecetario;

    [Header("Imagen donde se verá la página")]
    public Image imagenPagina;

    [Header("Sprites de páginas en orden")]
    public Sprite[] paginas;

    [Header("Teclas")]
    public KeyCode teclaAbrirCerrar = KeyCode.R;
    public KeyCode teclaAnterior = KeyCode.A;
    public KeyCode teclaSiguiente = KeyCode.D;

    [Header("Sonidos")]
    public AudioSource audioSource;
    public AudioClip sonidoAbrir;
    public AudioClip sonidoCerrar;
    public AudioClip sonidoCambiarPagina;

    [Header("Opcional: mostrar indicadores")]
    public GameObject indicadorAnterior;
    public GameObject indicadorSiguiente;

    private int paginaActual = 0;
    private bool abierto = false;

    private void Start()
    {
        if (panelRecetario != null)
            panelRecetario.SetActive(false);

        MostrarPagina(0);
    }

    private void Update()
    {
        if (Input.GetKeyDown(teclaAbrirCerrar))
        {
            if (abierto)
                CerrarRecetario();
            else
                AbrirRecetario();

            return;
        }

        if (!abierto)
            return;

        if (Input.GetKeyDown(teclaSiguiente))
            SiguientePagina();

        if (Input.GetKeyDown(teclaAnterior))
            PaginaAnterior();
    }

    public void AbrirRecetario()
    {
        abierto = true;

        if (panelRecetario != null)
            panelRecetario.SetActive(true);

        MostrarPagina(paginaActual);
        ReproducirSonido(sonidoAbrir);
    }

    public void CerrarRecetario()
    {
        abierto = false;

        if (panelRecetario != null)
            panelRecetario.SetActive(false);

        ReproducirSonido(sonidoCerrar);
    }

    private void SiguientePagina()
    {
        if (paginaActual >= paginas.Length - 1)
            return;

        paginaActual++;
        MostrarPagina(paginaActual);
        ReproducirSonido(sonidoCambiarPagina);
    }

    private void PaginaAnterior()
    {
        if (paginaActual <= 0)
            return;

        paginaActual--;
        MostrarPagina(paginaActual);
        ReproducirSonido(sonidoCambiarPagina);
    }

    private void MostrarPagina(int index)
    {
        if (imagenPagina == null || paginas == null || paginas.Length == 0)
            return;

        paginaActual = Mathf.Clamp(index, 0, paginas.Length - 1);
        imagenPagina.sprite = paginas[paginaActual];

        if (indicadorAnterior != null)
            indicadorAnterior.SetActive(paginaActual > 0);

        if (indicadorSiguiente != null)
            indicadorSiguiente.SetActive(paginaActual < paginas.Length - 1);
    }

    private void ReproducirSonido(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}