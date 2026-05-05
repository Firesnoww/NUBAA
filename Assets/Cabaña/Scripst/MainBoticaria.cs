using System.Collections.Generic;
using UnityEngine;
using TMPro;

[System.Serializable]
public class RecetaBoticaria
{
    [Header("Identificación")]
    public string nombreReceta;

    [TextArea(2, 4)]
    public string descripcionReceta;

    [Header("Validación")]
    [Tooltip("La suma exacta que debe dar la mezcla para que esta receta salga.")]
    public int sumaObjetivo;

    [Header("Resultado")]
    [Tooltip("Nombre visible del resultado que se mostrará al jugador.")]
    public string nombreResultado;

    [Tooltip("Prefab que se instanciará cuando esta receta salga correctamente.")]
    public GameObject prefabResultado;
}

public class MainBoticaria : MonoBehaviour
{
    [Header("Configuración del recipiente")]
    [Tooltip("Cantidad máxima de objetos que se pueden mezclar al mismo tiempo.")]
    public int maximoIngredientes = 10;

    [Tooltip("Si está activado, al resolver una mezcla se eliminan los ingredientes que estaban dentro.")]
    public bool consumirIngredientesAlPreparar = true;

    [Header("Recetas válidas")]
    [Tooltip("Lista de recetas válidas que este recipiente puede reconocer.")]
    public List<RecetaBoticaria> recetas = new List<RecetaBoticaria>();

    [Header("Resultado por defecto")]
    public string nombreResultadoDudoso = "Remedio dudoso";

    [TextArea(2, 4)]
    public string descripcionResultadoDudoso = "La mezcla no coincide con ninguna receta conocida.";

    [Tooltip("Prefab que se instanciará cuando la mezcla no coincida con ninguna receta.")]
    public GameObject prefabResultadoDudoso;

    [Header("Spawn del resultado")]
    [Tooltip("Lugar donde aparecerá el objeto resultado final.")]
    public Transform puntoSpawnResultado;

    [Tooltip("Si está activado, destruye el resultado anterior antes de crear uno nuevo.")]
    public bool reemplazarResultadoAnterior = true;

    [Header("UI opcional")]
    [Tooltip("Texto donde se mostrará el nombre del resultado. Puede dejarse vacío si solo quieres usar consola.")]
    public TMP_Text textoResultado;

    [Tooltip("Texto donde se mostrará la descripción del resultado. Puede dejarse vacío si solo quieres usar consola.")]
    public TMP_Text textoDescripcion;

    [Tooltip("Texto opcional para mostrar la suma actual dentro del recipiente.")]
    public TMP_Text textoSumaActual;

    [Tooltip("Texto opcional para mostrar cuántos ingredientes hay dentro.")]
    public TMP_Text textoCantidadActual;

    [Header("Depuración")]
    [Tooltip("Activa mensajes en consola para revisar qué está pasando.")]
    public bool mostrarLogs = true;

    private List<IngredienteObjeto> ingredientesDentro = new List<IngredienteObjeto>();
    private HashSet<IngredienteObjeto> ingredientesRegistrados = new HashSet<IngredienteObjeto>();

    // Guarda la última instancia creada como resultado.
    private GameObject resultadoActualInstanciado;

    private void OnTriggerEnter(Collider other)
    {
        IngredienteObjeto ingrediente = other.GetComponent<IngredienteObjeto>();

        if (ingrediente == null)
            return;

        if (ingredientesRegistrados.Contains(ingrediente))
            return;

        if (ingredientesDentro.Count >= maximoIngredientes)
        {
            if (mostrarLogs)
                Debug.Log($"No se agregó {ingrediente.nombreIngrediente} porque el recipiente ya alcanzó su máximo de {maximoIngredientes} ingredientes.", this);

            return;
        }

        ingredientesDentro.Add(ingrediente);
        ingredientesRegistrados.Add(ingrediente);

        if (mostrarLogs)
            Debug.Log($"Entró ingrediente: {ingrediente.nombreIngrediente} | Valor: {ingrediente.valorIngrediente}", this);

        ActualizarUIEstadoActual();
    }

    private void OnTriggerExit(Collider other)
    {
        IngredienteObjeto ingrediente = other.GetComponent<IngredienteObjeto>();

        if (ingrediente == null)
            return;

        if (ingredientesRegistrados.Contains(ingrediente))
        {
            ingredientesRegistrados.Remove(ingrediente);
            ingredientesDentro.Remove(ingrediente);

            if (mostrarLogs)
                Debug.Log($"Salió ingrediente: {ingrediente.nombreIngrediente} | Valor: {ingrediente.valorIngrediente}", this);

            ActualizarUIEstadoActual();
        }
    }

    public void PrepararMezcla()
    {
        LimpiarReferenciasNulas();

        if (ingredientesDentro.Count == 0)
        {
            MostrarResultado(nombreResultadoDudoso, "No hay ingredientes dentro del recipiente.");
            InstanciarResultado(prefabResultadoDudoso);

            if (mostrarLogs)
                Debug.Log("Intentaste preparar una mezcla sin ingredientes.", this);

            return;
        }

        int sumaActual = CalcularSumaActual();

        if (mostrarLogs)
            Debug.Log($"Preparando mezcla. Cantidad de ingredientes: {ingredientesDentro.Count} | Suma total: {sumaActual}", this);

        RecetaBoticaria recetaEncontrada = BuscarRecetaPorSuma(sumaActual);

        if (recetaEncontrada != null)
        {
            MostrarResultado(recetaEncontrada.nombreResultado, recetaEncontrada.descripcionReceta);
            InstanciarResultado(recetaEncontrada.prefabResultado);

            if (mostrarLogs)
                Debug.Log($"Receta encontrada: {recetaEncontrada.nombreReceta} | Resultado: {recetaEncontrada.nombreResultado}", this);
        }
        else
        {
            MostrarResultado(nombreResultadoDudoso, descripcionResultadoDudoso);
            InstanciarResultado(prefabResultadoDudoso);

            if (mostrarLogs)
                Debug.Log("La suma no coincide con ninguna receta. Resultado: Remedio dudoso.", this);
        }

        if (consumirIngredientesAlPreparar)
        {
            ConsumirIngredientes();
        }
        else
        {
            LimpiarMezclaInterna();
        }

        ActualizarUIEstadoActual();
    }

    public void CancelarMezcla()
    {
        LimpiarMezclaInterna();
        ActualizarUIEstadoActual();

        if (mostrarLogs)
            Debug.Log("La mezcla fue cancelada y el recipiente se limpió internamente.", this);
    }

    private int CalcularSumaActual()
    {
        int suma = 0;

        for (int i = 0; i < ingredientesDentro.Count; i++)
        {
            if (ingredientesDentro[i] != null)
            {
                suma += ingredientesDentro[i].valorIngrediente;
            }
        }

        return suma;
    }

    private RecetaBoticaria BuscarRecetaPorSuma(int sumaActual)
    {
        for (int i = 0; i < recetas.Count; i++)
        {
            if (recetas[i] != null && recetas[i].sumaObjetivo == sumaActual)
            {
                return recetas[i];
            }
        }

        return null;
    }

    private void MostrarResultado(string nombre, string descripcion)
    {
        if (textoResultado != null)
            textoResultado.text = nombre;

        if (textoDescripcion != null)
            textoDescripcion.text = descripcion;

        Debug.Log($"RESULTADO FINAL: {nombre}\nDESCRIPCIÓN: {descripcion}", this);
    }

    private void InstanciarResultado(GameObject prefabAInstanciar)
    {
        if (prefabAInstanciar == null)
        {
            if (mostrarLogs)
                Debug.LogWarning("No hay prefab asignado para este resultado.", this);

            return;
        }

        if (puntoSpawnResultado == null)
        {
            if (mostrarLogs)
                Debug.LogWarning("No se asignó un punto de spawn para el resultado.", this);

            return;
        }

        if (reemplazarResultadoAnterior && resultadoActualInstanciado != null)
        {
            Destroy(resultadoActualInstanciado);
        }

        resultadoActualInstanciado = Instantiate(
            prefabAInstanciar,
            puntoSpawnResultado.position,
            puntoSpawnResultado.rotation
        );
    }

    private void ConsumirIngredientes()
    {
        for (int i = 0; i < ingredientesDentro.Count; i++)
        {
            if (ingredientesDentro[i] != null && ingredientesDentro[i].destruirAlUsarse)
            {
                Destroy(ingredientesDentro[i].gameObject);
            }
        }

        LimpiarMezclaInterna();
    }

    private void LimpiarMezclaInterna()
    {
        ingredientesDentro.Clear();
        ingredientesRegistrados.Clear();
    }

    private void LimpiarReferenciasNulas()
    {
        ingredientesDentro.RemoveAll(item => item == null);
        ingredientesRegistrados.RemoveWhere(item => item == null);
    }

    private void ActualizarUIEstadoActual()
    {
        LimpiarReferenciasNulas();

        if (textoSumaActual != null)
            textoSumaActual.text = "Suma actual: " + CalcularSumaActual();

        if (textoCantidadActual != null)
            textoCantidadActual.text = "Ingredientes: " + ingredientesDentro.Count;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            PrepararMezcla();
        }

        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            CancelarMezcla();
        }
    }
}