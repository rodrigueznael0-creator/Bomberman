using System.Collections;
using UnityEngine;

public class EnemigoPatrulla : MonoBehaviour
{
    public float velocidad = 2f;
    public GameManager gameManager;

    [Header("Modo 1: Animación continua (Nivel 1 y 2)")]
    public Sprite[] framesEnemigo;

    [Header("Modo 2: Direccional sin animación (Nivel 3)")]
    public bool usarSpritesPorDireccion = false;
    public Sprite spriteFrente;
    public Sprite spriteIzquierda; // Si el sprite original mira a la derecha, avísame o márcalo abajo
    public bool spriteMiraDerechaPorDefecto = false;

    private Vector2 direccionActual;
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        StartCoroutine(CambiarDireccionRutina());

        if (!usarSpritesPorDireccion)
        {
            StartCoroutine(AnimarEnemigo());
        }
    }

    IEnumerator AnimarEnemigo()
    {
        int indice = 0;
        while (true)
        {
            if (framesEnemigo != null && framesEnemigo.Length > 0)
            {
                sr.sprite = framesEnemigo[indice];
                indice = (indice + 1) % framesEnemigo.Length;
            }
            yield return new WaitForSeconds(0.25f);
        }
    }

    IEnumerator CambiarDireccionRutina()
    {
        Vector2[] direcciones = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
        while (true)
        {
            CambiarDireccion(direcciones[Random.Range(0, direcciones.Length)]);
            yield return new WaitForSeconds(1.5f);
        }
    }

    void CambiarDireccion(Vector2 nuevaDir)
    {
        direccionActual = nuevaDir;

        if (usarSpritesPorDireccion)
        {
            if (direccionActual == Vector2.left && spriteIzquierda != null)
            {
                sr.sprite = spriteIzquierda;
                sr.flipX = spriteMiraDerechaPorDefecto;
            }
            else if (direccionActual == Vector2.right && spriteIzquierda != null)
            {
                sr.sprite = spriteIzquierda;
                sr.flipX = !spriteMiraDerechaPorDefecto;
            }
            else if (spriteFrente != null)
            {
                // Tanto para arriba como para abajo muestra el de frente
                sr.sprite = spriteFrente;
                sr.flipX = false;
            }
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = direccionActual * velocidad;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        Vector2[] direcciones = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
        CambiarDireccion(direcciones[Random.Range(0, direcciones.Length)]);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Explosion"))
        {
            gameManager.EnemigoEliminado(gameObject);
            Destroy(gameObject);
        }
    }
}