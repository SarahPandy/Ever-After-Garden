using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;


public class NPCDialogo : MonoBehaviour
{
    [Header("Identidade da NPC")]
    [SerializeField] private string nomeNPC = "Flora";
    [SerializeField, TextArea(2, 4)]
    private string[] falas =
    {
        "Olá! Eu sou a Flora. Sua missão é rápida: recolha o lixo espalhado para conseguir sementes, plante mudas nos canteiros e regue até crescerem."
    };


    [Header("Referências de UI")]
    [SerializeField] private GameObject painelDialogo;
    [SerializeField] private TextMeshProUGUI textoNomeNPC;
    [SerializeField] private TextMeshProUGUI textoFala;
    [SerializeField] private GameObject indicadorInteracao;


    [Header("Configurações")]
    [SerializeField] private bool iniciarAutomaticamente = true;
    [SerializeField] private float distanciaInteracao = 2f;


    private int indiceFalaAtual;
    private bool emDialogo;
    private Transform playerTransform;
    private int frameUltimaTroca = -1; // abertura OU fechamento


    private float DistanciaQuadrada => distanciaInteracao * distanciaInteracao;


    private void Start()
    {
        BuscarPlayer();


        if (painelDialogo != null) painelDialogo.SetActive(false);
        if (indicadorInteracao != null) indicadorInteracao.SetActive(false);


        if (iniciarAutomaticamente && TemFalas())
            IniciarDialogo();
    }


    private void Update()
    {
        if (playerTransform == null)
        {
            BuscarPlayer(); // tenta de novo se o player surgiu depois
            return;
        }


        bool perto = EstaPerto();
        AtualizarIndicador(perto);


        if (!ApertouInteragir() || Time.frameCount == frameUltimaTroca) return;


        if (emDialogo)
            ProximaFala();
        else if (perto && JogoEstaAtivo())
            IniciarDialogo();
    }


    private void OnDisable()
    {
        // Evita travar o jogo se o NPC for desativado no meio da conversa
        if (emDialogo) EncerrarDialogo();
    }


    public void IniciarDialogo()
    {
        if (emDialogo || !TemFalas()) return;


        emDialogo = true;
        indiceFalaAtual = 0;
        frameUltimaTroca = Time.frameCount;
        DefinirJogoAtivo(false);


        if (painelDialogo != null) painelDialogo.SetActive(true);
        if (textoNomeNPC != null) textoNomeNPC.text = nomeNPC;
        MostrarFalaAtual();
    }


    public void ProximaFala()
    {
        if (!emDialogo) return;


        indiceFalaAtual++;
        if (indiceFalaAtual < falas.Length)
            MostrarFalaAtual();
        else
            EncerrarDialogo();
    }


    private void EncerrarDialogo()
    {
        emDialogo = false;
        frameUltimaTroca = Time.frameCount; // impede que o mesmo input vire outra ação
        if (painelDialogo != null) painelDialogo.SetActive(false);
        DefinirJogoAtivo(true);
    }


    // ---------- Helpers ----------


    private void MostrarFalaAtual()
    {
        if (textoFala != null) textoFala.text = falas[indiceFalaAtual];
    }


    private bool TemFalas() => falas != null && falas.Length > 0;


    private void BuscarPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTransform = player.transform;
    }


    private bool EstaPerto()
    {
        Vector2 delta = transform.position - playerTransform.position;
        return delta.sqrMagnitude <= DistanciaQuadrada;
    }


    private void AtualizarIndicador(bool perto)
    {
        if (indicadorInteracao == null) return;


        bool deveMostrar = perto && !emDialogo;
        if (indicadorInteracao.activeSelf != deveMostrar)
            indicadorInteracao.SetActive(deveMostrar);
    }


    private static bool ApertouInteragir()
    {
        var kb = Keyboard.current;
        return kb != null && (kb.spaceKey.wasPressedThisFrame || kb.eKey.wasPressedThisFrame);
    }


    private static bool JogoEstaAtivo()
        => GameManager.Instance == null || GameManager.Instance.jogoAtivo;


    private static void DefinirJogoAtivo(bool ativo)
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