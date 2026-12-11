using System.Collections;
using UnityEngine;

public class Moeda : MonoBehaviour
{
    public int valor = 1;
    private bool foiColetada = false;

    void OnTriggerEnter2D(Collider2D colisao)
    {
        if (colisao.CompareTag("Player") && !foiColetada)
        {
            foiColetada = true;
            
            if (Placar.instancia != null)
            {
                Placar.instancia.AdicionarMoeda(valor);
                Placar.instancia.RegistrarMoedaColetada(this.gameObject);
            }

            // Toca o som
            AudioSource som = GetComponent<AudioSource>();
            if (som != null) som.Play();

            // --- ÚNICA LINHA ADICIONADA: Ativa o Animator do jogador para piscar ---
            Animator anim = colisao.GetComponent<Animator>();
            if (anim != null) anim.SetTrigger("Piscar");

            // Inicia a rotina que esconde a moeda após um pequeno atraso
            StartCoroutine(DesativarMoeda());
        }
    }

    IEnumerator DesativarMoeda()
    {
        // Desliga o colisor e o desenho para a moeda sumir visualmente na hora
        Collider2D colisor = GetComponent<Collider2D>();
        if (colisor != null) colisor.enabled = false;

        SpriteRenderer visual = GetComponent<SpriteRenderer>();
        if (visual != null) visual.enabled = false;
        
        // Espera meio segundo (tempo para o som terminar de tocar)
        yield return new WaitForSeconds(0.5f);
        
        // Só depois desativa o objeto inteiro
        gameObject.SetActive(false); 
    }

    public void ResetarMoeda()
    {
        foiColetada = false;
        gameObject.SetActive(true); 
        
        // Ao resetar, precisamos ligar o colisor e o desenho de volta
        Collider2D colisor = GetComponent<Collider2D>();
        if (colisor != null) colisor.enabled = true;

        SpriteRenderer visual = GetComponent<SpriteRenderer>();
        if (visual != null) visual.enabled = true;
    }
}