using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuInicial : MonoBehaviour
{
    public void IniciarJogo()
    {
        // Carrega a primeira fase do jogo
        SceneManager.LoadScene("Fase1");
    }
}