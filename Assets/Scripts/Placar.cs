using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Placar : MonoBehaviour
{
    public static Placar instancia;
    
    [Header("HUD")]
    public Text textoMoedas;
    public Text textoVidas;
    public Text textoGameOver;
    public RectTransform fundoGameOver; 
    
    [Header("Status do Jogo")]
    public int totalMoedas = 0;
    public int vidas = 6;

    private List<GameObject> moedasColetadas = new List<GameObject>();

    void Awake()
    {
        instancia = this;
    }

    void Start()
    {
        AtualizarHUD();
    }

    public void AdicionarMoeda(int quantidade)
    {
        totalMoedas += quantidade;
        AtualizarHUD();
    }

    public void PerderVida()
    {
        vidas--;
        AtualizarHUD();
        
        if (vidas <= 0)
        {
            StartCoroutine(GameOver());
        }
    }

    IEnumerator GameOver()
    {
        // TOCA O SOM DE MORTE
        AudioSource somMorte = GetComponent<AudioSource>();
        if (somMorte != null) somMorte.Play();

        GameObject jogador = GameObject.FindGameObjectWithTag("Player");
        
        // 1. Faz o INIMIGO explodir
        InimigoPerseguidor[] inimigos = FindObjectsByType<InimigoPerseguidor>(FindObjectsSortMode.None);
        foreach (InimigoPerseguidor inimigo in inimigos)
        {
            inimigo.Explodir();
        }

        // 2. Faz o JOGADOR explodir
        if (jogador != null)
        {
            PlayerMovement movimento = jogador.GetComponent<PlayerMovement>();
            if (movimento != null) movimento.enabled = false;
            
            Rigidbody2D rb = jogador.GetComponent<Rigidbody2D>();
            if (rb != null) rb.bodyType = RigidbodyType2D.Static;

            StartCoroutine(EfeitoExplosaoJogador(jogador));
        }

        // 3. Espera a animação do jogador (3.5s)
        yield return new WaitForSeconds(3.5f);

        // 4. Faz o fundo preto crescer (1s)
        if (fundoGameOver != null)
        {
            fundoGameOver.gameObject.SetActive(true);
            yield return StartCoroutine(AnimarFundo());
        }

        // 5. Mostra o texto de Game Over
        if (textoGameOver != null) textoGameOver.gameObject.SetActive(true);
        
        // 6. Espera 4.5 segundos com o texto na tela
        yield return new WaitForSeconds(4.5f);
        
        // 7. Reinicia o jogo
        vidas = 6;
        totalMoedas = 0;
        SceneManager.LoadScene("Fase1"); 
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
            fundoGameOver.sizeDelta = new Vector2(tamanho, tamanho);
            
            yield return null;
        }
    }

    IEnumerator EfeitoExplosaoJogador(GameObject jogador)
    {
        Vector3 escalaInicial = jogador.transform.localScale;
        Vector3 escalaGrande = escalaInicial * 3f; 

        float t = 0f;
        float tempoCrescer = 0.5f;
        while (t < tempoCrescer)
        {
            t += Time.deltaTime;
            jogador.transform.localScale = Vector3.Lerp(escalaInicial, escalaGrande, t / tempoCrescer);
            yield return null;
        }

        t = 0f;
        float tempoTremer = 0.5f;
        while (t < tempoTremer)
        {
            t += Time.deltaTime;
            jogador.transform.localScale = new Vector3(escalaGrande.x * 1.3f, escalaGrande.y * 0.5f, escalaGrande.z);
            jogador.transform.position += new Vector3(Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f), 0);
            yield return null;
        }

        jogador.SetActive(false);
    }

    public void RegistrarMoedaColetada(GameObject moeda)
    {
        moedasColetadas.Add(moeda);
    }

    public void DevolverUltimaMoeda()
    {
        if (moedasColetadas.Count > 0)
        {
            GameObject ultimaMoeda = moedasColetadas[moedasColetadas.Count - 1];
            Moeda scriptMoeda = ultimaMoeda.GetComponent<Moeda>();
            if (scriptMoeda != null) scriptMoeda.ResetarMoeda();
            moedasColetadas.RemoveAt(moedasColetadas.Count - 1);
        }
    }

    void AtualizarHUD()
    {
        if (textoMoedas != null) textoMoedas.text = "Moedas: " + totalMoedas;
        if (textoVidas != null) textoVidas.text = "Vidas: " + vidas;
    }
}