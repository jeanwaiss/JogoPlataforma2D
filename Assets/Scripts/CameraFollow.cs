using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform alvo; // Onde vamos arrastar o Jogador
    public float suavidade = 5f; // Deixa o movimento da câmera mais macio

    void LateUpdate()
    {
        if (alvo != null)
        {
            // Pega a posição do jogador, mas mantém a câmera no fundo (Z -10)
            Vector3 posicaoDesejada = new Vector3(alvo.position.x, alvo.position.y, -10f);
            
            // Move a câmera suavemente até a posição do jogador
            transform.position = Vector3.Lerp(transform.position, posicaoDesejada, suavidade * Time.deltaTime);
        }
    }
}