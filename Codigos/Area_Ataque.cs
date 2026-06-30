using UnityEngine;

public class AreaAtaque : MonoBehaviour
{
    [Header("Ajustes de Daño")]
    public float puntosDeDano = 1f; // <--- ASEGÚRATE DE QUE DICE 1f AQUÍ

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Si usas el script "Hongito", deja esta sección:
        Hongito hongo = collision.GetComponent<Hongito>();
        if (hongo != null)
        {
            hongo.RecibirDano(puntosDeDano);
            return; // Termina aquí si encontró al hongo
        }

        // Si usas el script "VidaEnemigo", deja esta sección:
        VidaEnemigo vidaEnemigo = collision.GetComponent<VidaEnemigo>();
        if (vidaEnemigo != null)
        {
            vidaEnemigo.RecibirDano(puntosDeDano);
        }
    }
}