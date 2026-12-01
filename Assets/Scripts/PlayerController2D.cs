using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController2D : MonoBehaviour
{
    [Header("Movimentação")]
    public float velocidade = 5f;

    [Header("Colisão sem Rigidbody")]
    public LayerMask camadaObstaculos; // Marque "Obstaculos" no Inspector
    public Vector2 tamanhoColisor = new Vector2(0.7f, 0.4f); // Largura e altura da área de colisão
    public Vector2 offsetColisor = new Vector2(0f, -0.3f);  // Posição (geralmente nos pés do player)

    [Header("Controles")]
    public InputActionReference moveAction;
    public SpriteRenderer sprite;

    private Vector2 inputMovimento;

    private void Awake()
    {
        if (sprite == null) sprite = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        if (moveAction != null && moveAction.action != null)
            moveAction.action.Enable();
    }

    private void OnDisable()
    {
        if (moveAction != null && moveAction.action != null)
            moveAction.action.Disable();
    }

    private void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.jogoAtivo)
        {
            inputMovimento = Vector2.zero;
            return;
        }

        if (moveAction != null && moveAction.action != null)
        {
            inputMovimento = moveAction.action.ReadValue<Vector2>();
        }
        else if (Keyboard.current != null)
        {
            float x = (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed ? 1f : 0f) -
                      (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed ? 1f : 0f);
            float y = (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed ? 1f : 0f) -
                      (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed ? 1f : 0f);
            inputMovimento = new Vector2(x, y);
        }

        if (inputMovimento.sqrMagnitude > 1f)
            inputMovimento.Normalize();

        if (inputMovimento.x != 0 && sprite != null)
            sprite.flipX = inputMovimento.x < 0;

        MoverComColisao();
    }

    private void MoverComColisao()
    {
        if (inputMovimento == Vector2.zero) return;

        Vector2 deslocamento = inputMovimento * velocidade * Time.deltaTime;

        // Testa movimento no eixo X
        Vector2 posicaoTesteX = (Vector2)transform.position + offsetColisor + new Vector2(deslocamento.x, 0f);
        if (Physics2D.OverlapBox(posicaoTesteX, tamanhoColisor, 0f, camadaObstaculos) == null)
        {
            transform.position += new Vector3(deslocamento.x, 0f, 0f);
        }

        // Testa movimento no eixo Y
        Vector2 posicaoTesteY = (Vector2)transform.position + offsetColisor + new Vector2(0f, deslocamento.y);
        if (Physics2D.OverlapBox(posicaoTesteY, tamanhoColisor, 0f, camadaObstaculos) == null)
        {
            transform.position += new Vector3(0f, deslocamento.y, 0f);
        }
    }

    // Desenha uma caixa verde na aba Scene para você enxergar a área de colisão do Player
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube((Vector2)transform.position + offsetColisor, tamanhoColisor);
    }
}