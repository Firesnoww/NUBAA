using UnityEngine;

public class MusicaFondoLoop : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip musicaFondo;

    [Header("Configuración")]
    public bool reproducirAlIniciar = true;
    public bool mantenerEntreEscenas = false;

    private void Awake()
    {
        if (mantenerEntreEscenas)
            DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.clip = musicaFondo;
        audioSource.loop = true;
        audioSource.playOnAwake = false;

        if (reproducirAlIniciar && musicaFondo != null)
            audioSource.Play();
    }
}