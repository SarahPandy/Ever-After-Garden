using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class TreePlanter : MonoBehaviour
{
    [Header("Plantio")]
    [SerializeField] private GameObject treePrefab;
    [SerializeField] private LayerMask plantableLayer;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Transform player;
    [SerializeField] private float maxPlantDistance = 2f;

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

    // qual árvore está em cada collider
    private readonly Dictionary<Collider2D, GameObject> occupied = new Dictionary<Collider2D, GameObject>();

    private int LastStage => treeStages.Length - 1;

    private void Awake()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (player == null)
        {
            GameObject obj = GameObject.FindGameObjectWithTag("Player");
            if (obj != null) player = obj.transform;
        }
    }

    private void Update()
    {
        var mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            TryPlant();

        GrowTrees();
    }

    private void TryPlant()
    {
        if (treePrefab == null || treeStages == null || treeStages.Length == 0 ||
            mainCamera == null || player == null)
        {
            Debug.LogWarning("Confira Tree Prefab, Tree Stages, Main Camera e Player no Inspector.");
            return;
        }

        if (GameManager.Instance != null && !GameManager.Instance.jogoAtivo) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        Collider2D spot = Physics2D.OverlapPoint(GetMouseWorldPosition(), plantableLayer);
        if (spot == null) { Debug.Log("Clique em um local de plantio."); return; }

        if (occupied.TryGetValue(spot, out GameObject existing) && existing != null)
        {
            Debug.Log("Esse local já tem uma árvore.");
            return;
        }

        Vector3 position = spot.bounds.center;
        position.z = 0f;

        if (Vector2.Distance(player.position, position) > maxPlantDistance)
        {
            Debug.Log("Chegue mais perto para plantar.");
            return;
        }

        GameObject newTree = Instantiate(treePrefab, position, Quaternion.identity);
        var spriteRenderer = newTree.GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            Debug.LogError($"{treePrefab.name} não possui SpriteRenderer.", treePrefab);
            Destroy(newTree);
            return;
        }

        spriteRenderer.sprite = treeStages[0];
        occupied[spot] = newTree;
        growingTrees.Add(new TreeData(spriteRenderer));
    }

    private Vector2 GetMouseWorldPosition()
    {
        Vector3 screenPos = Mouse.current.position.ReadValue();
        screenPos.z = -mainCamera.transform.position.z;
        return mainCamera.ScreenToWorldPoint(screenPos);
    }

    private void GrowTrees()
    {
        for (int i = growingTrees.Count - 1; i >= 0; i--)
        {
            TreeData tree = growingTrees[i];

            if (tree.Sprite == null)
            {
                growingTrees.RemoveAt(i);
                continue;
            }

            tree.Growth += Time.deltaTime;

            float progress = Mathf.Clamp01(tree.Growth / growthTime);
            int stage = Mathf.FloorToInt(progress * LastStage);

            if (stage != tree.CurrentStage)
            {
                tree.CurrentStage = stage;
                tree.Sprite.sprite = treeStages[stage];
            }

            if (progress >= 1f)
                growingTrees.RemoveAt(i);
        }
    }
}