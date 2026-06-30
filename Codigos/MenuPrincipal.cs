
using UnityEngine;
using UnityEngine.SceneManagement; 

public class MenuPrincipal : MonoBehaviour
{
    public void IniciarJuego()
    {
        // Unity buscará tu primer nivel para cargarlo.
        // Si tu primer nivel se llama de otra forma, cambia "SampleScene" por ese nombre.
        SceneManager.LoadScene("SampleScene"); 
    }

    public void SalirDelJuego()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit(); 
    }
}