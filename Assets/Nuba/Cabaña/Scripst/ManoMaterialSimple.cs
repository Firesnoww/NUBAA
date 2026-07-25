using UnityEngine;

public class ManoMaterialSimple : MonoBehaviour
{
    [Header("Punto donde aparecerá el material en la mano")]
    [Tooltip("Aquí se instanciará el prefab cuando el jugador tome un material.")]
    public Transform puntoMano;

    [Header("Estado actual")]
    [Tooltip("Material que actualmente tiene el jugador en la mano.")]
    public GameObject objetoActualEnMano;

    [Tooltip("Prefab original del material que se tomó.")]
    public GameObject prefabActual;

    // Esta propiedad nos dice si el jugador ya tiene algo en la mano
    public bool TieneMaterialEnMano
    {
        get { return objetoActualEnMano != null; }
    }

    /// <summary>
    /// Intenta tomar un material.
    /// Si ya hay un material en la mano, no permite tomar otro.
    /// </summary>
    public bool TomarMaterial(GameObject prefabMaterial)
    {
        // Si no se asignó un prefab, no hacemos nada
        if (prefabMaterial == null)
        {
            Debug.LogWarning("No hay prefab asignado para tomar.");
            return false;
        }

        // Si el jugador ya tiene un material, no puede tomar otro
        if (TieneMaterialEnMano)
        {
            Debug.Log("Ya tienes un material en la mano. No puedes tomar otro.");
            return false;
        }

        // Si no se asignó el punto de la mano, no podemos instanciar correctamente
        if (puntoMano == null)
        {
            Debug.LogWarning("No has asignado el Punto Mano en el Inspector.");
            return false;
        }

        // Guardamos la referencia del prefab que estamos tomando
        prefabActual = prefabMaterial;

        // Instanciamos el material en la posición de la mano
        objetoActualEnMano = Instantiate(prefabMaterial, puntoMano.position, puntoMano.rotation);

        // Hacemos que el objeto sea hijo del punto de la mano
        objetoActualEnMano.transform.SetParent(puntoMano);

        // Ajustamos posición y rotación local para que quede exactamente en la mano
        objetoActualEnMano.transform.localPosition = Vector3.zero;
        objetoActualEnMano.transform.localRotation = Quaternion.identity;

        Debug.Log("Material tomado: " + prefabMaterial.name);

        return true;
    }

    /// <summary>
    /// Deja el material que está en la mano en un punto específico.
    /// </summary>
    public bool DejarMaterial(Transform puntoDejar)
    {
        // Si no tengo material en la mano, no puedo dejar nada
        if (!TieneMaterialEnMano)
        {
            Debug.Log("No tienes ningún material en la mano para dejar.");
            return false;
        }

        // Si no hay punto donde dejarlo, no hacemos nada
        if (puntoDejar == null)
        {
            Debug.LogWarning("No hay punto asignado para dejar el material.");
            return false;
        }

        // Instanciamos una copia del prefab en el punto donde se debe dejar
        Instantiate(prefabActual, puntoDejar.position, puntoDejar.rotation);

        // Destruimos el objeto que estaba visualmente en la mano
        Destroy(objetoActualEnMano);

        // Limpiamos las referencias para permitir tomar otro material
        objetoActualEnMano = null;
        prefabActual = null;

        Debug.Log("Material dejado correctamente.");

        return true;
    }
}