using UnityEngine;

public class Espinas : MonoBehaviour
{
    public int danoATransmitir = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Buscamos si el objeto que entró en las espinas tiene el componente de vida
        VidaPersonaje vida = collision.GetComponent<VidaPersonaje>();

        if (vida != null)
        {
            vida.RecibirDano(danoATransmitir);
            
            // Opcional: Aquí podrías añadir un pequeño empuje físico (Knockback) 
            // para que Finn no se quede parado encima de las espinas recibiendo daño infinito.
        }
    }
}