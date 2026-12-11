using System.Collections;
using UnityEngine;

public class InimigoPerseguidor : MonoBehaviour
{
    public Transform alvo;
    public float velocidade = 2f;
    
    private Vector3 posicaoInicial;
    private bool foiDerrotado = false;

    void Start()
    {
        posicaoInicial = transform.position;
        GameObject jogador = GameObject.FindGameObjectWithTag("Player");
        if (jogador != null) alvo = jogador.transform;
    }

    void Update()
    {
        if (alvo != null && !foiDerrotado)
        {
            transform.position = Vector2.MoveTowards(transform.position, alvo.position, velocidade * Time.deltaTime);
        }
    }

    void OnTriggerEnter2D(Collider2D colisao)
    {
        if (colisao.CompareTag("Player") && !foiDerrotado)
        {
            Vazio scriptVazio = FindObjectOfType<Vazio>();
            if (scriptVazio != null)
            {
                scriptVazio.AplicarDano(colisao.gameObject);
                transform.position = posicaoInicial; 
            }
        }
    }

    public void Explodir()
    {
        if (!foiDerrotado)
        {
            foiDerrotado = true;
            StartCoroutine(EfeitoExplosao());
        }
    }

    IEnumerator EfeitoExplosao()
    {
        // Pega o tamanho original do inimigo
        Vector3 escalaInicial = transform.localScale;
        Vector3 escalaGrande = escalaInicial * 3f; // Cresce 3x o tamanho

        // 1. Cresce muito rápido (0.5 segundos)
        float tempoCrescer = 0.5f;
        float t = 0f;
        while (t < tempoCrescer)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(escalaInicial, escalaGrande, t / tempoCrescer);
            yield return null;
        }

        // 2. Achata e treme (0.5 segundos)
        float tempoTremer = 0.5f;
        t = 0f;
        while (t < tempoTremer)
        {
            t += Time.deltaTime;
            
            // Achata o eixo Y e estica o X (efeito de "squash")
            transform.localScale = new Vector3(escalaGrande.x * 1.3f, escalaGrande.y * 0.5f, escalaGrande.z);
            
            // Tremer (muda a posição aleatoriamente)
            transform.position = posicaoInicial + new Vector3(
                Random.Range(-0.1f, 0.1f), 
                Random.Range(-0.1f, 0.1f), 
                0
            );
            
            yield return null;
        }

        // 3. Some
        gameObject.SetActive(false);
    }
}