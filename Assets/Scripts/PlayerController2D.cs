using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController2D : MonoBehaviour
{
    [SerializeField] private float velocidade = 5f;


    private Rigidbody2D rb;
    private Vector2 direcao;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }


    private void Update()
    {
        if (!JogoEstaAtivo())
        {
            direcao = Vector2.zero;
            return;
        }


        var kb = Keyboard.current;
        if (kb == null) { direcao = Vector2.zero; return; }


        float x = 0f, y = 0f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) y -= 1f;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) y += 1f;


        direcao = new Vector2(x, y).normalized;
    }


    private void FixedUpdate()
    {
        // Unity 6: linearVelocity. Em versões anteriores, use rb.velocity
        rb.linearVelocity = direcao * velocidade;
    }


    private static bool JogoEstaAtivo()
        => GameManager.Instance == null || GameManager.Instance.jogoAtivo;
}