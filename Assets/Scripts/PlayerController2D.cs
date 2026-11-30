using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerController2D : MonoBehaviour
{
    [Header("MOVIMENTAÇÃO")]
    public float speed = 5f;

    [Header("VIDA")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("INTERFACE")]
    public Slider healthBar;

    [Header("COMPONENTES")]
    public Rigidbody2D rb;
    public SpriteRenderer sprite;

    [Header("CONTROLES")]
    public InputActionReference moveAction;

    private Vector2 moveInput;
    private bool dead;

    private void OnEnable()
    {
        if (moveAction != null)
            moveAction.action.Enable();
    }

    private void OnDisable()
    {
        if (moveAction != null)
            moveAction.action.Disable();
    }

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    private void Update()
    {
        if (dead) return;

        // Lê os eixos X e Y (WASD / Setas / Analógico)
        moveInput = moveAction.action.ReadValue<Vector2>();

        // Normaliza para evitar que o personagem ande mais rápido na diagonal
        if (moveInput.sqrMagnitude > 1f)
        {
            moveInput.Normalize();
        }

        // Vira o sprite para esquerda ou direita conforme o movimento horizontal
        if (moveInput.x != 0)
        {
            sprite.flipX = moveInput.x < 0;
        }
    }

    private void FixedUpdate()
    {
        if (dead) return;

        // Aplica movimento nos dois eixos (X e Y)
        rb.linearVelocity = moveInput * speed;
    }

    public void TakeDamage(float damage)
    {
        if (dead) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (dead) return;

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.value = currentHealth / maxHealth;
        }
    }

    private void Die()
    {
        dead = true;
        rb.linearVelocity = Vector2.zero;
        Debug.Log("Personagem morreu!");
    }
}
