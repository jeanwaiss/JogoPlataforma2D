using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Configurações de Movimento")]
    public float velocidadeAndar = 5f;
    public float velocidadeCorrer = 8f;
    public float forcaPulo = 12f;
    
    [Header("Configurações de Escalada")]
    public float velocidadeEscalada = 4f;
    public bool estaNaEscada = false;

    private Rigidbody2D rb;
    private float movimentoHorizontal;
    private float movimentoVertical;
    private bool estaNoChao;
    private bool estaCorrendo;

    public Transform checadorChao;
    public float raioChecador = 0.2f;
    public LayerMask camadaChao;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 1. Movimento Horizontal (Andar/Correr)
        movimentoHorizontal = Input.GetAxisRaw("Horizontal");
        estaCorrendo = Input.GetKey(KeyCode.LeftShift);

        // 2. Checagem de Chão
        estaNoChao = Physics2D.OverlapCircle(checadorChao.position, raioChecador, camadaChao);

        // 3. Pulo
        if (Input.GetButtonDown("Jump") && estaNoChao && !estaNaEscada)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, forcaPulo);
        }

        // 4. Movimento Vertical (Escalada)
        movimentoVertical = Input.GetAxisRaw("Vertical");
        if (estaNaEscada)
        {
            rb.gravityScale = 0f; // Desliga a gravidade na escada
        }
        else
        {
            rb.gravityScale = 1f; // Liga a gravidade normal
        }
    }

    void FixedUpdate()
    {
        // Aplica a velocidade horizontal
        float velocidadeAtual = estaCorrendo ? velocidadeCorrer : velocidadeAndar;
        rb.linearVelocity = new Vector2(movimentoHorizontal * velocidadeAtual, rb.linearVelocity.y);

        // Aplica a velocidade vertical se estiver na escada
        if (estaNaEscada)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, movimentoVertical * velocidadeEscalada);
        }
    }

    // Detecta quando entra em contato com a escada
    void OnTriggerEnter2D(Collider2D colisao)
    {
        if (colisao.CompareTag("Escada"))
        {
            estaNaEscada = true;
        }
    }

    // Detecta quando sai do contato com a escada
    void OnTriggerExit2D(Collider2D colisao)
    {
        if (colisao.CompareTag("Escada"))
        {
            estaNaEscada = false;
        }
    }
}