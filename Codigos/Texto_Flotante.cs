using UnityEngine;
using TMPro; // Obligatorio para usar TextMeshPro

public class TextoFlotante : MonoBehaviour
{
    public float velocidadSubida = 1.5f;
    public float tiempoDeVida = 0.8f;
    private TextMeshProUGUI textoTMP;

    void Start()
    {
        // Buscamos el componente de texto en los hijos
        textoTMP = GetComponentInChildren<TextMeshProUGUI>();
        
        // Destruye todo el Canvas del texto después de que pase su tiempo de vida
        Destroy(gameObject, tiempoDeVida);
    }

    void Update()
    {
        // Hace que el texto suba constantemente en el eje Y
        transform.Translate(Vector2.up * velocidadSubida * Time.deltaTime);
    }

    // Esta función servirá para cambiar el número desde el script del enemigo
    public void EstablecerTexto(string cantidadDano)
    {
        if (textoTMP == null) textoTMP = GetComponentInChildren<TextMeshProUGUI>();
        textoTMP.text = cantidadDano;
    }
}