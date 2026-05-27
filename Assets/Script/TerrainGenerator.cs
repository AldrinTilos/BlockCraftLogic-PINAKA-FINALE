using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerrainGenerator : MonoBehaviour
{
    [Header("Block Prefabs")]
    public GameObject dirtPrefab;
    public GameObject stonePrefab;
    public GameObject bedrockPrefab;
    public GameObject treePrefab;

    [Header("Hidden Treasures")]
    [Tooltip("Add all your logic gate prefabs (AND, OR, NAND, etc.) here so they can spawn underground!")]
    public List<GameObject> logicGatePrefabs;

    [Tooltip("The percentage chance that a stone block will be replaced by a hidden gate (e.g., 0.01 = 1% chance).")]
    public float gateSpawnChance = 0.01f;

    [Header("Terrain Dimensions")]
    public int chunkSize = 32;
    public float noiseScale = 0.1f;
    public int terrainHeight = 10;
    public float treeSpawnChance = 0.05f;

    private void Start()
    {
        GenerateTerrain();
    }

    void GenerateTerrain()
    {
        int halfChunkSize = chunkSize / 2;

        for (int x = -halfChunkSize; x < halfChunkSize; x++)
        {
            for (int z = -halfChunkSize; z < halfChunkSize; z++)
            {
                int totalHeight = (int)(Mathf.PerlinNoise((x + halfChunkSize) * noiseScale, (z + halfChunkSize) * noiseScale) * terrainHeight);

                for (int y = 0; y <= totalHeight; y++)
                {
                    GameObject newBlock = null;

                    // 1. Bedrock Layer (Bottom)
                    if (y == 0)
                    {
                        newBlock = Instantiate(bedrockPrefab, new Vector3(x, y, z), Quaternion.identity);
                    }
                    // 2. Dirt/Grass Layer (Surface Top)
                    else if (y == totalHeight)
                    {
                        newBlock = Instantiate(dirtPrefab, new Vector3(x, y, z), Quaternion.identity);

                        if (UnityEngine.Random.value < treeSpawnChance)
                        {
                            GameObject newTree = Instantiate(treePrefab, new Vector3(x, y + 1, z), Quaternion.identity);
                            newTree.transform.parent = transform;
                        }
                    }
                    // 3. Underground Stone Layer (The Treasure Zone!)
                    else
                    {
                        // Check if we should bury a logic gate here instead of stone
                        if (logicGatePrefabs != null && logicGatePrefabs.Count > 0 && UnityEngine.Random.value < gateSpawnChance)
                        {
                            // Pick a random logic gate from your list
                            int randomIndex = UnityEngine.Random.Range(0, logicGatePrefabs.Count);

                            // Spawn the logic gate item inside the stone cavity
                            newBlock = Instantiate(logicGatePrefabs[randomIndex], new Vector3(x, y, z), Quaternion.identity);
                        }
                        else
                        {
                            // Otherwise, spawn normal solid stone
                            newBlock = Instantiate(stonePrefab, new Vector3(x, y, z), Quaternion.identity);
                        }
                    }

                    if (newBlock != null)
                    {
                        newBlock.transform.parent = this.transform;
                    }
                }
            }
        }
    }
}