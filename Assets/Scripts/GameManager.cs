using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Referencias de Escena")]
    public GameObject puertaSalida;
    public string nombreSiguienteEscena;

    [Header("Configuración del Nivel")]
    public int numeroNivel = 1;
    public int tiempoLimite = 240;

    [Header("UI Panel Derecho (Legacy Text)")]
    public Text textoNivel;
    public Text textoTiempo;
    public Text textoPuntos;

    [Header("Efectos de Sonido")]
    public AudioSource fuenteEfectos;
    public AudioClip sonidoPonerBomba;
    public AudioClip sonidoExplosion;
    public AudioClip sonidoEnemigoMuere;
    public AudioClip sonidoAvanzarNivel;
    public AudioClip sonidoPerder;

    [Header("Lista de Enemigos Activos")]
    public List<GameObject> enemigosVivos = new List<GameObject>();

    public static int puntosTotales = 0;
    private int puntosAlIniciarNivel;
    private int tiempoRestante;
    private bool nivelTerminado = false;

    void Start()
    {
        if (numeroNivel == 1)
        {
            puntosTotales = 0;
        }

        puntosAlIniciarNivel = puntosTotales;
        tiempoRestante = tiempoLimite;

        ActualizarUI();
        StartCoroutine(CuentaRegresivaTiempo());
    }

    IEnumerator CuentaRegresivaTiempo()
    {
        while (tiempoRestante > 0 && !nivelTerminado)
        {
            yield return new WaitForSeconds(1f);
            tiempoRestante--;
            ActualizarUI();
        }

        if (!nivelTerminado)
        {
            ReiniciarNivel();
        }
    }

    public void ReproducirSonido(AudioClip clip)
    {
        if (fuenteEfectos != null && clip != null)
        {
            fuenteEfectos.PlayOneShot(clip);
        }
    }

    public void RegistrarEnemigo(GameObject enemigo)
    {
        enemigosVivos.Add(enemigo);
    }

    public void EnemigoEliminado(GameObject enemigo)
    {
        if (enemigosVivos.Contains(enemigo))
        {
            enemigosVivos.Remove(enemigo);
            puntosTotales += 100;
            ActualizarUI();
            ReproducirSonido(sonidoEnemigoMuere);
        }

        if (enemigosVivos.Count == 0 && puertaSalida != null)
        {
            puertaSalida.SetActive(true);
        }
    }

    void ActualizarUI()
    {
        if (textoNivel != null) textoNivel.text = "NIVEL: " + numeroNivel;
        if (textoTiempo != null) textoTiempo.text = "TIEMPO: " + tiempoRestante;
        if (textoPuntos != null) textoPuntos.text = "PUNTOS: " + puntosTotales;
    }

    public void AvanzarNivel()
    {
        if (nivelTerminado) return;
        nivelTerminado = true;
        StartCoroutine(SecuenciaCambioEscena(sonidoAvanzarNivel, nombreSiguienteEscena));
    }

    public void ReiniciarNivel()
    {
        if (nivelTerminado) return;
        nivelTerminado = true;
        puntosTotales = puntosAlIniciarNivel;
        StartCoroutine(SecuenciaCambioEscena(sonidoPerder, SceneManager.GetActiveScene().name));
    }

    IEnumerator SecuenciaCambioEscena(AudioClip clip, string escenaDestino)
    {
        ReproducirSonido(clip);
        yield return new WaitForSeconds(0.8f);

        if (!string.IsNullOrEmpty(escenaDestino))
        {
            SceneManager.LoadScene(escenaDestino);
        }
    }
}