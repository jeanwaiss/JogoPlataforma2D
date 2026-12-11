using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FimDeJogo : MonoBehaviour
{
    public Text textoAgradecimento;

    void Start()
    {
        if (textoAgradecimento != null)
        {
            textoAgradecimento.gameObject.SetActive(false); // Esconde o texto no começo
        }
    }

    void OnTriggerEnter2D(Collider2D colisao)
    {
        if (colisao.CompareTag("Player"))
        {
            StartCoroutine(FinalizarJogo(colisao.gameObject));
        }
    }

    IEnumerator FinalizarJogo(GameObject jogador)
    {
        // 1. Desliga o script de movimento (para ele parar de andar)
        PlayerMovement movimento = jogador.GetComponent<PlayerMovement>();
        if (movimento != null) movimento.enabled = false;

        // 2. Pega a física para ele parar de cair
        Rigidbody2D rb = jogador.GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        // 3. Faz a bolinha sumir (desliga o Sprite Renderer)
        SpriteRenderer visual = jogador.GetComponent<SpriteRenderer>();
        if (visual != null) visual.enabled = false;

        // 4. Faz uma pequena pausa dramática de meio segundo antes de mostrar o texto
        yield return new WaitForSeconds(0.5f);

        // 5. Mostra o texto
        if (textoAgradecimento != null)
        {
            textoAgradecimento.gameObject.SetActive(true);
        }
    }
}