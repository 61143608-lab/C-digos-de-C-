using UnityEngine;

public class ItemCorazon : MonoBehaviour
{
    [Header("Configuración del Objeto")]
    public int aumentoDeLimite = 1; // Cuántas espadas te dará (por defecto 1)

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verificamos si lo que tocó el objeto es el Player
        if (collision.CompareTag("Player"))
        {
            // Buscamos el script modificado en el Player
            VidaPersonaje vida = collision.GetComponent<VidaPersonaje>();

            if (vida != null)
            {
                // Llamamos a la nueva función para expandir los corazones
                vida.AumentarVidaMaxima(aumentoDeLimite);

                // Destruimos el objeto del mapa para que desaparezca al agarrarlo
                Destroy(gameObject);
            }
        }
    }
}