using UnityEngine;
using UnityEngine.InputSystem;

public class Lixeira : MonoBehaviour
{
    [SerializeField] private float distancia = 2f;

    private SistemaColeta sistemaColeta;

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) sistemaColeta = player.GetComponent<SistemaColeta>();

        if (sistemaColeta == null)
            Debug.LogWarning("Não achei o Player com o script SistemaColeta.");
    }

    private void Update()
    {
        if (sistemaColeta == null || !sistemaColeta.TemLixoNaMao()) return;
        if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame) return;

        if (Vector2.Distance(transform.position, sistemaColeta.transform.position) <= distancia)
            sistemaColeta.DescartarLixo();
    }
}
