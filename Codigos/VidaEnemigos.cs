using UnityEngine;
using UnityEngine.UI; // Mantenemos esto por si aún usas la barra deslizante verde

public class VidaEnemigo : MonoBehaviour
{
    [Header("Configuración de Vida (Modificado a 3 Hits)")]
    public float vidaMaxima = 3f; // <--- Cambiado a 3 de vida inicial
    private float vidaActual;

    [Header("Interfaz Visual")]
    public Slider barraVida; // Puedes dejarlo vacío en el Inspector si ya no usas la barra

    void Start()
    {
        // Inicializamos la vida en 3 puntos
        vidaActual = vidaMaxima;

        if (barraVida != null)
        {
            barraVida.maxValue = vidaMaxima;
            barraVida.value = vidaMaxima;
        }
    }

    // ==========================================
    // FUNCIÓN DE DAÑO LIMPIA (Sin textos de daño)
    // ==========================================
    public void RecibirDano(float cantidadDano)
    {
        vidaActual -= cantidadDano;

        if (barraVida != null)
        {
            barraVida.value = vidaActual;
        }

        Debug.Log(gameObject.name + " recibió un golpe. Vida restante: " + vidaActual);

        if (vidaActual <= 0)
        {
            Morir();
        }
    }

    private void Morir()
    {
        Destroy(gameObject);
    }
}