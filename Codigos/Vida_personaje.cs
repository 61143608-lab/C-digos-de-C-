using UnityEngine;
using UnityEngine.UI; // Obligatorio para controlar las imágenes de la interfaz
using UnityEngine.SceneManagement;

public class VidaPersonaje : MonoBehaviour
{
    [Header("Configuración de Vida")]
    public int vidaMaxima = 3;
    private int vidaActual;

    [Header("Componentes de Interfaz")]
    public Image[] corazones; // Aquí arrastraremos las imágenes de los corazones (Tus espadas)

    void Start()
    {
        vidaActual = vidaMaxima;
        ActualizarInterfaz();
    }

    public void RecibirDano(int cantidad)
    {
        vidaActual -= cantidad;
        Debug.Log("¡Finn recibió daño! Vida restante: " + vidaActual);

        ActualizarInterfaz();

        if (vidaActual <= 0)
        {
            Morir();
        }
    }

    void ActualizarInterfaz()
    {
        // Activa o desactiva los corazones/espadas en pantalla según la vida actual
        for (int i = 0; i < corazones.Length; i++)
        {
            if (i < vidaActual)
            {
                corazones[i].enabled = true; // Muestra la espada si tienes esa vida
            }
            else
            {
                corazones[i].enabled = false; // Oculta la espada (daño o bloqueada)
            }
        }
    }

    // =======================================================================
    // NUEVA FUNCIÓN: Aumenta el límite máximo y te cura por completo
    // =======================================================================
    public void AumentarVidaMaxima(int cantidadNuevasVidas)
    {
        if (vidaMaxima + cantidadNuevasVidas > corazones.Length)
        {
            Debug.LogError("No hay suficientes imágenes en el Inspector.");
            return;
        }

        // 1. Aumentamos el límite máximo (ahora tu tope es 4)
        vidaMaxima += cantidadNuevasVidas;
        
        // 2. MODIFICACIÓN: En vez de rellenar todo, SOLO sumamos la nueva vida que ganaste
        // Si tenías 1, ahora tendrás 2 (y las otras 2 se quedarán apagadas por el daño)
        vidaActual += cantidadNuevasVidas; 

        Debug.Log("¡Límite aumentado! Vida actual: " + vidaActual + " / Máxima: " + vidaMaxima);

        // 3. Redibujamos la interfaz
        ActualizarInterfaz();
    }

    void Morir()
    {
        Debug.Log("Finn se ha quedado sin vidas.");
        // Reinicia el nivel actual
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}