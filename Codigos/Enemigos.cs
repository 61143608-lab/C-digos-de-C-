using UnityEngine;
using UnityEngine.UI; // Mantengo esto por si aún usas la barra deslizante verde

public class Hongito : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float velocidadPatrulla = 2f; 
    public float velocidadPersecucion = 4f;
    public float rangoDeteccion = 5f; 

    [Header("Puntos de Patrulla")] 
    public Transform puntoA;
    public Transform puntoB;
    private Transform destinoActual;

    [Header("Configuración de Ataque")]
    public int danoAlJugador = 1;
    public float tiempoEntreAtaques = 1.5f; 
    private float cronometroAtaque;

    [Header("SISTEMA DE VIDA (Modificado a 3 Hits)")]
    public float vidaMaxima = 3f; // Cambiado a 3 de vida inicial
    private float vidaActual;
    private bool estaMuerto = false; 

    [Header("Interfaz Visual")]
    public Slider barraVida; // Puedes dejarlo vacío en el Inspector si ya no usas la barra

    [Header("Componentes")] 
    private Animator animator;
    private Transform jugador;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>(); 

        destinoActual = puntoA;

        GameObject jugadorObj = GameObject.FindWithTag("Player");
        if (jugadorObj != null)
        {
            jugador = jugadorObj.transform;
        }

        // Inicializamos la vida en 3 puntos
        vidaActual = vidaMaxima;

        if (barraVida != null)
        {
            barraVida.maxValue = vidaMaxima;
            barraVida.value = vidaMaxima;
        }
    }

    void Update()
    {
        if (estaMuerto || jugador == null) return;

        // Reducimos el cronómetro si es mayor a cero
        if (cronometroAtaque > 0)
        {
            cronometroAtaque -= Time.deltaTime;
        }

        float distanciaAlJugador = Vector2.Distance(transform.position, jugador.position);

        // ========================================================
        // BLOQUEO DE MOVIMIENTO: Si acaba de atacar, se queda quieto y mira al jugador
        // ========================================================
        bool estaEnEnfriamientoAtaque = (cronometroAtaque > 0 && distanciaAlJugador < 1.5f);

        if (estaEnEnfriamientoAtaque)
        {
            // Detenemos al hongo para que no intente correr mientras golpea
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            if (animator != null) animator.SetFloat("Speed", 0f);

            // Forzamos que mira al jugador pase lo que pase
            float direccionX = jugador.position.x - transform.position.x;
            spriteRenderer.flipX = (direccionX < 0);

            return; // Ponemos un freno aquí para que NO ejecute PerseguirJugador() ni Patrullar()
        }

        // Si no está en medio de un ataque, se mueve normalmente
        if (distanciaAlJugador <= rangoDeteccion)
        {
            PerseguirJugador();
        }
        else
        {
            Patrullar(); 
        }
    }

    void PerseguirJugador()
    {
        float direccionX = jugador.position.x - transform.position.x;

        if (animator != null) animator.SetFloat("Speed", velocidadPersecucion);

        if (direccionX > 0)
        {
            rb.linearVelocity = new Vector2(velocidadPersecucion, rb.linearVelocity.y);
            spriteRenderer.flipX = false; 
        }
        else if (direccionX < 0)
        {
            rb.linearVelocity = new Vector2(-velocidadPersecucion, rb.linearVelocity.y);
            spriteRenderer.flipX = true; 
        }
    }

    void Patrullar()
    {
        if (puntoA == null || puntoB == null)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            if (animator != null) animator.SetFloat("Speed", 0f);
            return;
        }

        if (animator != null) animator.SetFloat("Speed", velocidadPatrulla);

        float direccionX = destinoActual.position.x - transform.position.x;

        if (direccionX > 0)
        {
            rb.linearVelocity = new Vector2(velocidadPatrulla, rb.linearVelocity.y);
            spriteRenderer.flipX = false;
        }
        else if (direccionX < 0)
        {
            rb.linearVelocity = new Vector2(-velocidadPatrulla, rb.linearVelocity.y);
            spriteRenderer.flipX = true;
        }

        if (Vector2.Distance(transform.position, new Vector2(destinoActual.position.x, transform.position.y)) < 0.5f)
        {
            destinoActual = (destinoActual == puntoA) ? puntoB : puntoA;
        }
    }

    // ===================================================
    // FUNCIÓN DE DAÑO MODIFICADA (Con Activadores Visuales)
    // ===================================================
    public void RecibirDano(float cantidadDano)
    {
        if (estaMuerto) return;

        vidaActual -= cantidadDano;

        // Mandamos la señal al Animator para que ejecute la animación de dolor
        if (animator != null) animator.SetTrigger("Hit");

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
        estaMuerto = true;
        
        // 1. Evitamos que se mueva o le afecte la gravedad
        rb.linearVelocity = Vector2.zero; 
        rb.bodyType = RigidbodyType2D.Kinematic; // Evita que caiga o se mueva si lo golpean sin querer

        // 2. Quitamos el collider para que el jugador no choque con el cadáver
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // 3. Activamos la animación de muerte
        if (animator != null) animator.SetTrigger("Dead");

        // =======================================================================
        // DETECCIÓN DEL ÚLTIMO ENEMIGO Y ACTIVACIÓN DE VICTORIA
        // =======================================================================
        // Buscamos cuántos objetos con este script quedan en el nivel
        Hongito[] todosLosHongos = FindObjectsByType<Hongito>(FindObjectsSortMode.None);
        
        // Contamos cuántos de ellos siguen vivos (excluyendo a este que está muriendo)
        int hongosVivos = 0;
        foreach (Hongito hongo in todosLosHongos)
        {
            if (hongo != this && !hongo.estaMuerto)
            {
                hongosVivos++;
            }
        }

        // Si ya no queda ningún otro hongo vivo, activamos el letrero
        if (hongosVivos == 0)
        {
            // Busca un objeto en el Canvas que se llame exactamente "PantallaWin" (incluso si está apagado)
            GameObject pantallaWin = GameObject.Find("PantallaWin") ?? Resources.FindObjectsOfTypeAll<GameObject>().Length > 0 ? System.Array.Find(Resources.FindObjectsOfTypeAll<GameObject>(), g => g.name == "PantallaWin") : null;
            
            if (pantallaWin != null)
            {
                pantallaWin.SetActive(true);
                Debug.Log("¡Último enemigo derrotado! Mostrando pantalla de victoria.");
            }
            else
            {
                Debug.LogWarning("Se derrotó al último hongo, pero no encontré ningún objeto llamado 'PantallaWin' en la escena.");
            }
        }

        // 4. Destruimos el objeto después de 1 segundo
        Destroy(gameObject, 1.0f); 
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (estaMuerto) return;

        // 1. Verificamos que sea el jugador y que el hongo pueda atacar
        if (collision.gameObject.CompareTag("Player") && cronometroAtaque <= 0)
        {
            // 2. Girar para mirar al jugador ANTES de atacar
            float direccionX = jugador.position.x - transform.position.x;
            if (direccionX > 0)
            {
                spriteRenderer.flipX = false; // Mira a la derecha
            }
            else if (direccionX < 0)
            {
                spriteRenderer.flipX = true; // Mira a la izquierda
            }

            // =======================================================================
            // SOLUCIÓN DEFINITIVA: Le manda el daño directamente al objeto Player.
            // Va a buscar CUALQUIER función que se llame "RecibirDano" o "TomarDano".
            // =======================================================================
            collision.gameObject.SendMessage("RecibirDano", danoAlJugador, SendMessageOptions.DontRequireReceiver);
            
            // Por si acaso tu función en el script de la espada se llama en inglés:
            collision.gameObject.SendMessage("TakeDamage", danoAlJugador, SendMessageOptions.DontRequireReceiver);

            // 3. Activamos la animación de ataque del hongo y reiniciamos el reloj
            if (animator != null) animator.SetTrigger("Attack"); 
            cronometroAtaque = tiempoEntreAtaques; 
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, rangoDeteccion);
    }
}