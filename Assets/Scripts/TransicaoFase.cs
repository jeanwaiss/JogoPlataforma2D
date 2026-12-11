using UnityEngine;
using UnityEngine.SceneManagement; // Necessário para carregar cenas

public class TransicaoFase : MonoBehaviour
{
    public string nomeProximaFase; // O nome da cena que vai carregar

    void OnTriggerEnter2D(Collider2D colisao)
    {
        if (colisao.CompareTag("Player"))
        {
            // Carrega a próxima cena
            SceneManager.LoadScene(nomeProximaFase);
        }
    }
}