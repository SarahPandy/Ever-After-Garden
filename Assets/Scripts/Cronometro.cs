using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class Cronometro : MonoBehaviour
{
    [Header("Configurações do Tempo")]
    public float tempoInicial = 80f;
    private float tempoRestante;
    private bool jaComecou = false;
    public bool cronometroAtivo = false;

    [Header("Interface (UI)")]
    public TextMeshProUGUI textoTempo;
    public Color corNormal = Color.white;
    public Color corAlerta = Color.red;

    void Start()
    {
        ReiniciarCronometro();
    }

    void Update()
    {
        // Espera o jogador apertar E (não começa durante diálogo)
        if (!jaComecou)
        {
            bool dialogoAberto = GameManager.Instance != null && !GameManager.Instance.jogoAtivo;

            if (!dialogoAberto && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                IniciarCronometro();

            return;
        }

        if (!cronometroAtivo) return;

        tempoRestante -= Time.deltaTime;

        if (tempoRestante <= 0f)
        {
            tempoRestante = 0f;
            cronometroAtivo = false;
            AtualizarInterface();
            AoAcabarOTempo();
            return;
        }

        AtualizarInterface();
    }

    void AtualizarInterface()
    {
        if (textoTempo == null) return;

        int segundos = Mathf.CeilToInt(tempoRestante);
        textoTempo.text = segundos.ToString("00");
        textoTempo.color = (segundos <= 10) ? corAlerta : corNormal;
    }

    void AoAcabarOTempo()
    {
        // Recarrega a cena atual
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void IniciarCronometro()
    {
        jaComecou = true;
        cronometroAtivo = true;
    }

    public void PausarOuRetomar(bool pausar)
    {
        cronometroAtivo = !pausar;
    }

    public void ReiniciarCronometro()
    {
        tempoRestante = tempoInicial;
        jaComecou = false;
        cronometroAtivo = false;
        AtualizarInterface();
    }

    public void AdicionarTempo(float segundosExtras)
    {
        tempoRestante += segundosExtras;
        AtualizarInterface();
    }
}