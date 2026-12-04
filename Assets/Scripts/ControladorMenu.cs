using UnityEngine;
using UnityEngine.SceneManagement;

public class ControladorMenu : MonoBehaviour
{
    public void IniciarJuego()
    {
        SceneManager.LoadScene("Nivel1");
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}