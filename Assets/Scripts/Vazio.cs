using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Vazio : MonoBehaviour
{
    public Placar placarScript;
    public Transform pontoDeRenascimento;

    void OnTriggerEnter2D(Collider2D colisao)
    {
        if (colisao.CompareTag("Player"))
        {
            AplicarDano(colisao.gameObject);
        }
    }

    public void AplicarDano(GameObject jogador)
    {
        // TOCA O SOM DE MORTE (pega o AudioSource que está no próprio Jogador)
        AudioSource somMorte = jogador.GetComponent<AudioSource>();
        if (somMorte != null) somMorte.Play();

        // Toca a animação de explosão
        Animator anim = jogador.GetComponent<Animator>();
        if (anim != null) anim.SetTrigger("Explodir");

        if (placarScript != null)
        {
            placarScript.PerderVida(); 
            
            if (placarScript.totalMoedas > 0)
            {
                placarScript.AdicionarMoeda(-1);
                placarScript.DevolverUltimaMoeda();
            }
        }
        StartCoroutine(Renascer(jogador));
    }

    IEnumerator Renascer(GameObject jogador)
    {
        Rigidbody2D rb = jogador.GetComponent<Rigidbody2D>();
        PlayerMovement movimento = jogador.GetComponent<PlayerMovement>();

        if (rb != null) rb.linearVelocity = Vector2.zero;
        if (movimento != null) movimento.enabled = false;

        yield return new WaitForSeconds(0.25f); 

        // FORÇANDO O JOGADOR A IR PARA O INICIO
        if (pontoDeRenascimento != null)
        {
            Debug.Log("Teleportando para: " + pontoDeRenascimento.position);
            jogador.transform.position = pontoDeRenascimento.position;
        }
        else
        {
            Debug.LogError("ERRO: O Ponto de Renascimento não está conectado no Vazio!");
        }

        jogador.transform.localScale = new Vector3(1f, 1f, 1f);

        Animator anim = jogador.GetComponent<Animator>();
        if (anim != null) anim.Rebind();

        SpriteRenderer visual = jogador.GetComponent<SpriteRenderer>();
        
        for (int i = 0; i < 5; i++)
        {
            if (visual != null) visual.enabled = false;
            yield return new WaitForSeconds(0.1f);
            if (visual != null) visual.enabled = true;
            yield return new WaitForSeconds(0.1f);
        }

        if (movimento != null) movimento.enabled = true;
    }
}