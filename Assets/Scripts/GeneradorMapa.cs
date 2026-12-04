using UnityEngine;

public class GeneradorMapa : MonoBehaviour
{
    [Header("Prefabs del Nivel")]
    public GameObject paredFijaPrefab;
    public GameObject bloqueRompiblePrefab;
    public GameObject jugadorPrefab;
    public GameObject enemigoPrefab;
    public GameObject puertaPrefab;

    [Header("Referencias")]
    public GameManager gameManager;
    public int numeroNivel = 1;

    // 0 = Vacío, 1 = Pared Fija, 2 = Bloque Rompible, 3 = Jugador, 4 = Enemigo, 5 = Puerta oculta bajo bloque
    private int[,] mapa;

    void Start()
    {
        CargarDisenoNivel();
        ConstruirMapa();
    }

    void CargarDisenoNivel()
    {
        if (numeroNivel == 1)
        {
            mapa = new int[,] {
                {1,1,1,1,1,1,1,1,1,1,1},
                {1,3,0,2,0,2,0,2,0,4,1},
                {1,0,1,0,1,0,1,0,1,0,1},
                {1,2,0,2,0,0,0,2,0,2,1},
                {1,0,1,0,1,2,1,0,1,0,1},
                {1,0,2,0,4,0,2,0,2,5,1},
                {1,1,1,1,1,1,1,1,1,1,1}
            };
        }
        else if (numeroNivel == 2)
        {
            mapa = new int[,] {
                {1,1,1,1,1,1,1,1,1,1,1,1,1},
                {1,3,0,2,2,0,2,0,4,0,2,0,1},
                {1,0,1,2,1,0,1,2,1,0,1,0,1},
                {1,2,0,0,4,0,2,0,0,2,0,2,1},
                {1,0,1,0,1,2,1,0,1,2,1,0,1},
                {1,4,2,0,2,0,0,2,2,5,0,4,1},
                {1,2,1,2,1,0,1,0,1,2,1,0,1},
                {1,2,0,2,2,0,2,0,2,0,2,0,1},
                {1,1,1,1,1,1,1,1,1,1,1,1,1}
            };
        }
        else
        {
            mapa = new int[,] {
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
                {1,3,0,2,0,4,0,2,0,4,2,0,2,0,2,2,1},
                {1,0,1,2,1,0,1,2,1,0,1,0,1,0,1,4,1},
                {1,2,2,0,2,0,2,0,2,0,0,2,2,0,0,0,1},
                {1,0,1,0,1,2,1,0,1,0,1,2,1,2,1,2,1},
                {1,4,0,2,0,2,0,2,4,0,2,0,5,2,0,2,1},
                {1,0,1,0,1,0,1,0,1,2,1,2,1,0,1,0,1},
                {1,2,0,2,2,2,0,2,0,2,0,2,0,2,2,2,1},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1}
            };
        }
    }

    void ConstruirMapa()
    {
        int filas = mapa.GetLength(0);
        int columnas = mapa.GetLength(1);

        for (int f = 0; f < filas; f++)
        {
            for (int c = 0; c < columnas; c++)
            {
                // Invertimos 'f' para que la fila 0 quede arriba
                Vector2 pos = new Vector2(c, -f);
                int celda = mapa[f, c];

                if (celda == 1)
                {
                    Instantiate(paredFijaPrefab, pos, Quaternion.identity, transform);
                }
                else if (celda == 2)
                {
                    Instantiate(bloqueRompiblePrefab, pos, Quaternion.identity, transform);
                }
                else if (celda == 3)
                {
                    GameObject jugador = Instantiate(jugadorPrefab, pos, Quaternion.identity);
                    jugador.GetComponent<JugadorBomberman>().gameManager = gameManager;
                }
                else if (celda == 4)
                {
                    GameObject enemigo = Instantiate(enemigoPrefab, pos, Quaternion.identity);
                    enemigo.GetComponent<EnemigoPatrulla>().gameManager = gameManager;
                    gameManager.RegistrarEnemigo(enemigo);
                }
                else if (celda == 5)
                {
                    // Instancia la puerta desactivada (se activa al eliminar enemigos) y un bloque encima
                    GameObject puerta = Instantiate(puertaPrefab, pos, Quaternion.identity);
                    puerta.SetActive(false);
                    gameManager.puertaSalida = puerta;

                    Instantiate(bloqueRompiblePrefab, pos, Quaternion.identity, transform);
                }
            }
        }
    }
}