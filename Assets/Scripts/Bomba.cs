using System.Collections;
using UnityEngine;

public class Bomba : MonoBehaviour
{
    public GameObject explosionPrefab;
    public float tiempoDetonacion = 2.2f;
    public LayerMask capaParedFija;

    [Header("Sprites de Animación (3 frames)")]
    public Sprite[] framesBomba;
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        StartCoroutine(AnimarBomba());
        StartCoroutine(CuentaRegresiva());
    }

    IEnumerator AnimarBomba()
    {
        int indice = 0;
        while (true)
        {
            if (framesBomba != null && framesBomba.Length > 0)
            {
                sr.sprite = framesBomba[indice];
                indice = (indice + 1) % framesBomba.Length;
            }
            yield return new WaitForSeconds(0.2f);
        }
    }

    IEnumerator CuentaRegresiva()
    {
        yield return new WaitForSeconds(tiempoDetonacion);
        Explotar();
        Destroy(gameObject);
    }

    void Explotar()
    {
        GameManager gm = FindFirstObjectByType<GameManager>();
        if (gm != null)
        {
            gm.ReproducirSonido(gm.sonidoExplosion);
        }

        GameObject exp = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        Destroy(exp, 0.5f);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GetComponent<Collider2D>().isTrigger = false;
        }
    }
}