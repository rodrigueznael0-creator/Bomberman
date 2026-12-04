using System.Collections.Generic;
using UnityEngine;

public class JugadorBomberman : MonoBehaviour
{
    public float velocidad = 4f;
    public GameObject bombaPrefab;
    public int maxBombas = 2;
    public GameManager gameManager;

    [Header("Sprites de Animación (3 por dirección)")]
    public Sprite[] caminarAbajo;
    public Sprite[] caminarArriba;
    public Sprite[] caminarIzquierda;
    public float velocidadAnimacion = 0.12f;

    [Header("Sonidos de Pasos")]
    public AudioSource fuentePasos;
    public AudioClip sonidoCaminarHorizontal;
    public AudioClip sonidoCaminarVertical;
    public float intervaloPasos = 0.22f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Vector2 movimiento;
    private Queue<GameObject> colaBombas = new Queue<GameObject>();
    private float temporizadorAnim;
    private float temporizadorPasos;
    private int frameActual;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        movimiento.x = Input.GetAxisRaw("Horizontal");
        movimiento.y = Input.GetAxisRaw("Vertical");

        if (movimiento.x != 0) movimiento.y = 0;

        ActualizarAnimacion();
        ActualizarSonidoPasos();

        while (colaBombas.Count > 0 && colaBombas.Peek() == null)
        {
            colaBombas.Dequeue();
        }

        if (Input.GetKeyDown(KeyCode.Space) && colaBombas.Count < maxBombas)
        {
            Vector2 posBomba = new Vector2(Mathf.Round(transform.position.x), Mathf.Round(transform.position.y));
            GameObject nuevaBomba = Instantiate(bombaPrefab, posBomba, Quaternion.identity);
            colaBombas.Enqueue(nuevaBomba);

            if (gameManager != null)
            {
                gameManager.ReproducirSonido(gameManager.sonidoPonerBomba);
            }
        }
    }

    void ActualizarSonidoPasos()
    {
        if (movimiento == Vector2.zero || fuentePasos == null)
        {
            temporizadorPasos = intervaloPasos; // Suena de inmediato al volver a moverse
            return;
        }

        temporizadorPasos += Time.deltaTime;
        if (temporizadorPasos >= intervaloPasos)
        {
            temporizadorPasos = 0f;
            if (movimiento.x != 0 && sonidoCaminarHorizontal != null)
            {
                fuentePasos.PlayOneShot(sonidoCaminarHorizontal);
            }
            else if (movimiento.y != 0 && sonidoCaminarVertical != null)
            {
                fuentePasos.PlayOneShot(sonidoCaminarVertical);
            }
        }
    }

    void ActualizarAnimacion()
    {
        if (movimiento == Vector2.zero)
        {
            sr.flipX = false;
            if (caminarAbajo.Length > 1) sr.sprite = caminarAbajo[1];
            return;
        }

        temporizadorAnim += Time.deltaTime;
        if (temporizadorAnim >= velocidadAnimacion)
        {
            temporizadorAnim = 0f;
            frameActual = (frameActual + 1) % 3;
        }

        if (movimiento.y < 0 && caminarAbajo.Length == 3)
        {
            sr.flipX = false;
            sr.sprite = caminarAbajo[frameActual];
        }
        else if (movimiento.y > 0 && caminarArriba.Length == 3)
        {
            sr.flipX = false;
            sr.sprite = caminarArriba[frameActual];
        }
        else if (movimiento.x < 0 && caminarIzquierda.Length == 3)
        {
            sr.flipX = false;
            sr.sprite = caminarIzquierda[frameActual];
        }
        else if (movimiento.x > 0 && caminarIzquierda.Length == 3)
        {
            sr.flipX = true;
            sr.sprite = caminarIzquierda[frameActual];
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movimiento * velocidad;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Puerta"))
        {
            gameManager.AvanzarNivel();
        }
        else if (other.CompareTag("Enemigo") || other.CompareTag("Explosion"))
        {
            gameManager.ReiniciarNivel();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemigo"))
        {
            gameManager.ReiniciarNivel();
        }
    }
}