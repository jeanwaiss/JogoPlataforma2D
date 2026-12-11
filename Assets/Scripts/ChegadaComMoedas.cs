using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChegadaComMoedas : MonoBehaviour
{
    public int moedasNecessarias = 2;
    public string nomeProximaFase = "Fase2";
    public Placar placarScript;

    void OnTriggerEnter2D(Collider2D colisao)
    {
        if (colisao.CompareTag("Player"))
        {
            if (placarScript != null && placarScript.totalMoedas >= moedasNecessarias)
            {
                StartCoroutine(FinalizarFase(colisao.gameObject));
            }
            else
            {
                Debug.Log("Faltam moedas para abrir a chegada!");
            }
        }
    }

    IEnumerator FinalizarFase(GameObject jogador)
    {
        // 1. Para o jogador completamente
        PlayerMovement movimento = jogador.GetComponent<PlayerMovement>();
        if (movimento != null) movimento.enabled = false;

        Rigidbody2D rb = jogador.GetComponent<Rigidbody2D>();
        if (rb != null) 
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Static; // Congela a física do jogador
        }

        // 2. Desativa o colisor do jogador para ele não acionar o Vazio
        Collider2D colisorJogador = jogador.GetComponent<Collider2D>();
        if (colisorJogador != null) colisorJogador.enabled = false;

        // 3. Esconde o jogador
        SpriteRenderer visual = jogador.GetComponent<SpriteRenderer>();
        if (visual != null) visual.enabled = false;

        // 4. Faz o inimigo explodir
        InimigoPerseguidor[] inimigos = FindObjectsByType<InimigoPerseguidor>(FindObjectsSortMode.None);
        foreach (InimigoPerseguidor inimigo in inimigos)
        {
            inimigo.Explodir();
        }

        // 5. Espera a animação do inimigo (1.5 segundos)
        yield return new WaitForSeconds(1.5f);

        // 6. Carrega a próxima fase
        SceneManager.LoadScene(nomeProximaFase);
    }
}