using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class GeradorDeLixo : MonoBehaviour
{
    [Header("As 2 Opções de Sprites de Lixo")]
    [Tooltip("Arraste as 2 imagens (Sprites) dos lixos para cá")]
    public Sprite[] spritesDeLixo = new Sprite[2];

    [Header("Quantidade Fixa")]
    public int quantidadeExata = 12;

    [Header("Configuração Visual e Física do Lixo")]
    public int orderInLayer = 1;
    public Vector2 tamanhoColisor = new Vector2(0.8f, 0.8f);
    public LayerMask camadaObstaculos;
    public float raioVerificacao = 0.5f;

    private BoxCollider2D areaSpawn;

    private void Awake()
    {
        areaSpawn = GetComponent<BoxCollider2D>();
        areaSpawn.isTrigger = true;
    }

    private void Start()
    {
        GerarLixos();
    }

    public void GerarLixos()
    {
        if (spritesDeLixo == null || spritesDeLixo.Length == 0)
        {
            Debug.LogWarning("Coloque os sprites de lixo no Inspector do GeradorDeLixo!");
            return;
        }

        Bounds limites = areaSpawn.bounds;
        int gerados = 0;
        int tentativas = 0;

        while (gerados < quantidadeExata && tentativas < 500)
        {
            tentativas++;

            Vector2 posicao = new Vector2(
                Random.Range(limites.min.x, limites.max.x),
                Random.Range(limites.min.y, limites.max.y));

            if (Physics2D.OverlapCircle(posicao, raioVerificacao, camadaObstaculos) == null)
            {
                CriarObjetoLixo(posicao, gerados + 1);
                gerados++;
            }
        }

        // se não achou espaço livre, cria o restante no centro
        while (gerados < quantidadeExata)
        {
            CriarObjetoLixo(limites.center, gerados + 1);
            gerados++;
        }
    }

    private void CriarObjetoLixo(Vector2 posicao, int numero)
    {
        GameObject novoLixo = new GameObject("Lixo_" + numero);
        novoLixo.transform.position = posicao;
        novoLixo.tag = "Lixo";

        SpriteRenderer sr = novoLixo.AddComponent<SpriteRenderer>();
        sr.sprite = spritesDeLixo[Random.Range(0, spritesDeLixo.Length)];
        //sr.sortingOrder = orderInLayer;
        sr.sortingLayerName = "Foreground";

        BoxCollider2D col = novoLixo.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = tamanhoColisor;
    }
}