using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;


public class TreePlanter : MonoBehaviour
{
    [Header("Plantio")]
    [SerializeField] private GameObject treePrefab;
    [SerializeField] private LayerMask plantableLayer;
    [SerializeField] private LayerMask treeLayer;
    [SerializeField] private float minDistanceBetweenTrees = 0.5f;
    [SerializeField] private Camera mainCamera;


    [Header("Crescimento")]
    [SerializeField] private Sprite[] treeStages;
    [SerializeField, Min(0.1f)] private float growthTime = 60f;


    private sealed class TreeData
    {
        public readonly SpriteRenderer Sprite;
        public float Growth;
        public int CurrentStage;


        public TreeData(SpriteRenderer sprite) => Sprite = sprite;
    }


    private readonly List<TreeData> growingTrees = new List<TreeData>();


    private int LastStage => treeStages.Length - 1;


    private void Awake()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
    }


    private void Update()
    {
        if (WasPlantClicked())
            TryPlant();


        GrowTrees();
    }


    private static bool WasPlantClicked()
    {
        var mouse = Mouse.current;
        return mouse != null && mouse.leftButton.wasPressedThisFrame;
    }


    private void TryPlant()
    {
        if (treePrefab == null) { Debug.LogWarning("treePrefab não atribuído"); return; }
        if (treeStages == null || treeStages.Length == 0) { Debug.LogWarning("treeStages vazio"); return; }
        if (mainCamera == null) { Debug.LogWarning("mainCamera nula"); return; }


        if (GameManager.Instance != null && !GameManager.Instance.jogoAtivo)
        { Debug.LogWarning("Bloqueado: jogoAtivo = false"); return; }


        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        { Debug.LogWarning("Bloqueado: mouse sobre UI"); return; }


        Vector3 worldPos = GetMouseWorldPosition();


        if (Physics2D.OverlapPoint(worldPos, plantableLayer) == null)
        { Debug.LogWarning($"Nenhum collider plantável em {worldPos}"); return; }


        if (Physics2D.OverlapCircle(worldPos, minDistanceBetweenTrees, treeLayer) != null)
        { Debug.LogWarning("Já existe árvore perto"); return; }


        GameObject newTree = Instantiate(treePrefab, worldPos, Quaternion.identity);
        var spriteRenderer = newTree.GetComponentInChildren<SpriteRenderer>();


        if (spriteRenderer == null)
        {
            Debug.LogError($"{treePrefab.name} não possui SpriteRenderer.", treePrefab);
            Destroy(newTree);
            return;
        }


        spriteRenderer.sprite = treeStages[0];
        growingTrees.Add(new TreeData(spriteRenderer));
    }


    private Vector3 GetMouseWorldPosition()
    {
        Vector2 screenPos = Mouse.current.position.ReadValue();
        float depth = -mainCamera.transform.position.z;
        Vector3 world = mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, depth));
        world.z = 0f;
        return world;
    }


    private void GrowTrees()
    {
        if (treeStages == null || treeStages.Length == 0) return;


        for (int i = growingTrees.Count - 1; i >= 0; i--)
        {
            TreeData tree = growingTrees[i];


            // Árvore destruída por outro sistema
            if (tree.Sprite == null)
            {
                growingTrees.RemoveAt(i);
                continue;
            }


            tree.Growth += Time.deltaTime;


            float progress = Mathf.Clamp01(tree.Growth / growthTime);
            int stage = progress >= 1f
                ? LastStage
                : Mathf.FloorToInt(progress * LastStage);


            if (stage != tree.CurrentStage)
            {
                tree.CurrentStage = stage;
                tree.Sprite.sprite = treeStages[stage];
            }


            // Totalmente crescida: sai da lista de atualização
            if (tree.CurrentStage >= LastStage)
                growingTrees.RemoveAt(i);
        }
    }
}