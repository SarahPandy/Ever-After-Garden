using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class NPCDialogo : MonoBehaviour
{
    [Header("Identidade da NPC")]
    public string nomeNPC = "Flora";
    [TextArea(2, 4)]
    public string[] falas = new string[]
    {
        "Olá! Eu sou a Flora. As Indústrias derrubaram nosso bosque antigo para expandir seus galpões e despejar resíduos no lago.",
        "Sem as árvores para filtrar o ar e segurar o solo, a poluição está sufocando toda a cidade.",
        "Sua missão é rápida: recolha o lixo espalhado para conseguir sementes, plante mudas nos canteiros e regue até crescerem."
    };

    [Header("Referências de UI")]
    public GameObject painelDialogo;
    public TextMeshProUGUI textoNomeNPC;
    public TextMeshProUGUI textoFala;
    public GameObject indicadorInteracao;

    [Header("Configurações")]
    public bool iniciarAutomaticamente = true;
    public float distanciaInteracao = 2.0f;

    private int indiceFalaAtual = 0;
    private bool emDialogo = false;
    private Transform playerTransform;
    private int frameDeAbertura = -1;

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }

        if (painelDialogo != null)
            painelDialogo.SetActive(false);

        if (iniciarAutomaticamente && falas != null && falas.Length > 0)
        {
            IniciarDialogo();
        }
    }

    private void Update()
    {
        bool pertoDoNPC = false;

        if (playerTransform != null)
        {
            float distancia = Vector2.Distance(transform.position, playerTransform.position);
            pertoDoNPC = distancia <= distanciaInteracao;
        }

        if (indicadorInteracao != null)
        {
            indicadorInteracao.SetActive(pertoDoNPC && !emDialogo);
        }

        bool apertouInteragir = Keyboard.current != null &&
                                (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.eKey.wasPressedThisFrame);

        if (apertouInteragir && Time.frameCount != frameDeAbertura)
        {
            if (emDialogo)
            {
                ProximaFala();
            }
            else if (pertoDoNPC && JogoEstaAtivo())
            {
                IniciarDialogo();
            }
        }
    }

    public void IniciarDialogo()
    {
        if (falas == null || falas.Length == 0) return;

        emDialogo = true;
        indiceFalaAtual = 0;
        frameDeAbertura = Time.frameCount;
        DefinirJogoAtivo(false);

        if (painelDialogo != null) painelDialogo.SetActive(true);
        if (textoNomeNPC != null) textoNomeNPC.text = nomeNPC;
        if (textoFala != null) textoFala.text = falas[indiceFalaAtual];
    }

    public void ProximaFala()
    {
        indiceFalaAtual++;

        if (indiceFalaAtual < falas.Length)
        {
            if (textoFala != null) textoFala.text = falas[indiceFalaAtual];
        }
        else
        {
            EncerrarDialogo();
        }
    }

    private void EncerrarDialogo()
    {
        emDialogo = false;
        if (painelDialogo != null) painelDialogo.SetActive(false);

        DefinirJogoAtivo(true);
        Time.timeScale = 1f;
    }

    private bool JogoEstaAtivo()
    {
        if (GameManager.Instance != null)
            return GameManager.Instance.jogoAtivo;
        return true;
    }

    private void DefinirJogoAtivo(bool ativo)
    {
        if (GameManager.Instance != null)
            GameManager.Instance.jogoAtivo = ativo;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, distanciaInteracao);
    }
}