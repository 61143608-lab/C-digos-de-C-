using UnityEngine;
using UnityEngine.InputSystem; 
using UnityEngine.SceneManagement; 

public class MovimientoPersonaje : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float velocidad = 8f;
    public float fuerzaDeSalto = 12f;
    private float movimientoHorizontal;

    [Header("Detección de Suelo")]
    public Transform detectorSuelo;
    public float radioDeteccion = 0.3f;
    public LayerMask capaSuelo;
    private bool enElSuelo;

    // Variables de control de combate
    private bool estaAtacando = false;

    // Componentes del personaje
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator; 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>(); 
    }

    void Update()
{
    // 1. LIMPIAR MOVIMIENTO POR DEFECTO
    movimientoHorizontal = 0f;

    // 2. LEER TECLADO (¡Solo si NO está atacando!)
    // Quitamos el "return" y lo cambiamos por un condicional limpio
    if (!estaAtacando && Keyboard.current != null)
    {
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) 
            movimientoHorizontal = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) 
            movimientoHorizontal = 1f;

        // DETECTAR ATAQUE: Presionando la tecla Z o haciendo Clic Izquierdo
        if (Keyboard.current.zKey.wasPressedThisFrame || Mouse.current.leftButton.wasPressedThisFrame)
        {
            Atacar();
        }
    }

    // 3. VOLTEAR EL DIBUJO (Girar a izquierda o derecha)
    if (movimientoHorizontal > 0) spriteRenderer.flipX = false;
    else if (movimientoHorizontal < 0) spriteRenderer.flipX = true;

    // 4. DETECTAR EL SUELO
    if (detectorSuelo != null)
    {
        enElSuelo = Physics2D.OverlapCircle(detectorSuelo.position, radioDeteccion, capaSuelo);
    }

    // 5. CONTROL DEL SALTO (Barra espaciadora)
    if (!estaAtacando && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && enElSuelo)
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaDeSalto);
    }

    // 6. ENVIAR VELOCIDAD AL ANIMATOR
    if (animator != null)
    {
        animator.SetFloat("Velocidad", Mathf.Abs(movimientoHorizontal));
    }
}
    void FixedUpdate()
    {
        // 6. MOVER AL PERSONAJE (Solo si no está atacando)
        if (!estaAtacando)
        {
            rb.linearVelocity = new Vector2(movimientoHorizontal * velocidad, rb.linearVelocity.y);
        }
        else
        {
            // Si está atacando, frena en seco su velocidad horizontal
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }

    // FUNCIÓN DE ATAQUE
    private void Atacar()
    {
        if (animator != null && enElSuelo) // Solo ataca si está en el suelo
        {
            animator.SetTrigger("Atacar"); 
            estaAtacando = true;

            // Llamamos a una función para que vuelva a moverse después de 0.4 segundos 
            // (Ajusta este tiempo según lo que dure tu animación de ataque)
            Invoke("TerminarAtaque", 0.4f); 
        }
    }

    private void TerminarAtaque()
    {
        estaAtacando = false;
    }

    // 7. DETECCIÓN DE LAS ESPINAS / TRAMPAS
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Espina_0"))
        {
            Debug.Log("¡Finn tocó las espinas! Reiniciando nivel...");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void OnDrawGizmos()
    {
        if (detectorSuelo != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(detectorSuelo.position, radioDeteccion);
        }
    }
}