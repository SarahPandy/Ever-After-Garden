using UnityEngine;
using UnityEngine.InputSystem;

public class SistemaColeta : MonoBehaviour
{
    [Header("Configurações de Coleta")]
    [Tooltip("Objeto vazio filho do Player (na mão ou acima da cabeça)")]
    public Transform maoDoJogador;
    public float distanciaParaPegar = 1.5f;

    private GameObject lixoNaMao;

    private void Update()
    {
        // Não coleta enquanto um diálogo estiver aberto
        if (GameManager.Instance != null && !GameManager.Instance.jogoAtivo) return;

        if (lixoNaMao == null && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            PegarLixo();
        }
    }

    private void PegarLixo()
    {
        Collider2D[] objetosPerto = Physics2D.OverlapCircleAll(transform.position, distanciaParaPegar);

        Collider2D maisPerto = null;
        float menorDistancia = float.MaxValue;

        foreach (Collider2D col in objetosPerto)
        {
            if (!col.CompareTag("Lixo")) continue;

            float distancia = Vector2.Distance(transform.position, col.transform.position);
            if (distancia < menorDistancia)
            {
                menorDistancia = distancia;
                maisPerto = col;
            }
        }

        if (maisPerto == null) return;

        lixoNaMao = maisPerto.gameObject;
        maisPerto.enabled = false;

        // Desenha o lixo na frente do jogador
        SpriteRenderer srLixo = lixoNaMao.GetComponent<SpriteRenderer>();
        SpriteRenderer srPlayer = GetComponentInChildren<SpriteRenderer>();
        if (srLixo != null && srPlayer != null)
        {
            srLixo.sortingLayerID = srPlayer.sortingLayerID;
            srLixo.sortingOrder = srPlayer.sortingOrder + 1;
        }

        Transform ponto = maoDoJogador != null ? maoDoJogador : transform;
        lixoNaMao.transform.SetParent(ponto);
        lixoNaMao.transform.localPosition = Vector3.zero;
        lixoNaMao.transform.localRotation = Quaternion.identity;

        Debug.Log("Lixo recolhido!");
    }

    public bool TemLixoNaMao()
    {
        return lixoNaMao != null;
    }

    public void DescartarLixo()
    {
        if (lixoNaMao == null) return;

        Destroy(lixoNaMao);
        lixoNaMao = null;
        Debug.Log("Lixo descartado!");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, distanciaParaPegar);
    }
}