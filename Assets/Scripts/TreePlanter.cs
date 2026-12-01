using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;


public class TreePlanter : MonoBehaviour
{
    [Header("PLANTIO")]
    public GameObject treePrefab;
    public LayerMask plantableLayer;
    public Camera mainCamera;


    [Header("CRESCIMENTO")]
    public Sprite[] treeStages;
    public float growthTime = 60f;


    private class TreeData
    {
        public GameObject tree;
        public SpriteRenderer sprite;
        public float growth;
        public int currentStage;
    }


    private List<TreeData> plantedTrees = new List<TreeData>();


    private void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
    }


    private void Update()
    {
        // PLANTAR COM CLIQUE DO MOUSE
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            PlantTree();
        }


        // ATUALIZAR CRESCIMENTO
        GrowTrees();
    }


    private void PlantTree()
    {
        if (treePrefab == null || treeStages.Length == 0)
            return;


        Vector2 mousePosition = Mouse.current.position.ReadValue();


        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(
            new Vector3(
                mousePosition.x,
                mousePosition.y,
                -mainCamera.transform.position.z
            )
        );


        worldPosition.z = 0;


        // VERIFICAR SE O LOCAL PERMITE PLANTIO
        Collider2D ground = Physics2D.OverlapPoint(
            worldPosition,
            plantableLayer
        );


        if (ground == null)
            return;


        // CRIAR ÁRVORE
        GameObject newTree = Instantiate(
            treePrefab,
            worldPosition,
            Quaternion.identity
        );


        SpriteRenderer renderer =
            newTree.GetComponentInChildren<SpriteRenderer>();


        if (renderer == null)
        {
            Destroy(newTree);
            return;
        }


        renderer.sprite = treeStages[0];


        TreeData data = new TreeData();


        data.tree = newTree;
        data.sprite = renderer;
        data.growth = 0;
        data.currentStage = 0;


        plantedTrees.Add(data);


        Debug.Log("Árvore plantada!");
    }


    private void GrowTrees()
    {
        foreach (TreeData tree in plantedTrees)
        {
            if (tree.tree == null)
                continue;


            if (tree.currentStage >= treeStages.Length - 1)
                continue;


            tree.growth += Time.deltaTime;


            float progress = Mathf.Clamp01(
                tree.growth / growthTime
            );


            int stage = Mathf.Clamp(
                Mathf.FloorToInt(progress * treeStages.Length),
                0,
                treeStages.Length - 1
            );


            if (stage != tree.currentStage)
            {
                tree.currentStage = stage;
                tree.sprite.sprite = treeStages[stage];


                Debug.Log("Árvore cresceu!");
            }
        }
    }
}