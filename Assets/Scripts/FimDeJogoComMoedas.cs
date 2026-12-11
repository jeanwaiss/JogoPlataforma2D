using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FimDeJogoComMoedas : MonoBehaviour
{
    public int moedasNecessarias = 2;
    public Placar placarScript;
    public Text textoAgradecimento; // Texto de vitória
    public RectTransform fundoVitoria; // Fundo animado

    void Start()
    {
        if (textoAgradecimento != null) textoAgradecimento.gameObject.SetActive(false);
        if (fundoVitoria != null) fundoVitoria.gameObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D colisao)
    {
        if (colisao.CompareTag("Player"))
        {
            if (placarScript != null && placarScript.totalMoedas >= moedasNecessarias)
            {
                StartCoroutine(FinalizarJogo(colisao.gameObject));
            }
            else
            {
                Debug.Log("Faltam moedas para finalizar o jogo!");
            }
        }
    }

    IEnumerator FinalizarJogo(GameObject jogador)
    {
        PlayerMovement movimento = jogador.GetComponent<PlayerMovement>();
        if (movimento != null) movimento.enabled = false;

        Rigidbody2D rb = jogador.GetComponent<Rigidbody2D>();
        if (rb != null) 
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Static;
        }

        Collider2D colisorJogador = jogador.GetComponent<Collider2D>();
        if (colisorJogador != null) colisorJogador.enabled = false;

        SpriteRenderer visual = jogador.GetComponent<SpriteRenderer>();
        if (visual != null) visual.enabled = false;

        // Faz o inimigo explodir
        InimigoPerseguidor[] inimigos = FindObjectsByType<InimigoPerseguidor>(FindObjectsSortMode.None);
        foreach (InimigoPerseguidor inimigo in inimigos)
        {
            inimigo.Explodir();
        }

        // Espera a animação do inimigo
        yield return new WaitForSeconds(1.5f);

        // Faz o fundo crescer
        if (fundoVitoria != null)
        {
            fundoVitoria.gameObject.SetActive(true);
            yield return StartCoroutine(AnimarFundo());
        }

        // Mostra o texto de vitória
        if (textoAgradecimento != null) textoAgradecimento.gameObject.SetActive(true);
    }

    IEnumerator AnimarFundo()
    {
        float tempo = 1f;
        float t = 0f;
        
        while (t < tempo)
        {
            t += Time.deltaTime;
            float progresso = t / tempo;
            float tamanho = Mathf.Lerp(0f, 2000f, progresso);
            fundoVitoria.sizeDelta = new Vector2(tamanho, tamanho);
            yield return null;
        }
    }
}