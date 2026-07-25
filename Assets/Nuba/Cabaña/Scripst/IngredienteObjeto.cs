using UnityEngine;

/// <summary>
/// Este script va en cada objeto ingrediente que se puede meter al recipiente.
/// Su única responsabilidad es identificar el material y decir cuánto vale.
/// </summary>
public class IngredienteObjeto : MonoBehaviour
{
    [Header("Datos del ingrediente")]
    [Tooltip("Nombre del ingrediente, solo para identificarlo fácilmente en el Inspector y en mensajes.")]
    public string nombreIngrediente;

    [Tooltip("Valor numérico que aporta este ingrediente a la suma total de la receta.")]
    public int valorIngrediente;

    [Header("Comportamiento opcional")]
    [Tooltip("Si está activado, este objeto se destruye cuando la mezcla se resuelve.")]
    public bool destruirAlUsarse = true;
}