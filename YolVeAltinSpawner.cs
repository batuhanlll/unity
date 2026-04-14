using System.Collections.Generic;
using UnityEngine;

public class YolVeAltinSpawner : MonoBehaviour
{
    [Header("Yol Ayarları")]
    public GameObject[] tilePrefabs;
    public Transform player;
    public int initialTiles = 10;
    public float tileLength = 3f;

    [Header("Altın Ayarları")]
    public GameObject altinPrefab;
    public float coinHeight = 1f;
    public int minCoinsPerTile = 1;
    public int maxCoinsPerTile = 3;

    private float zSpawn = 0f;
    private List<GameObject> activeTiles = new List<GameObject>();
    private int prefabIndex = 0;

    void Start()
    {
        zSpawn = -tileLength / 2f;

        for (int i = 0; i < initialTiles; i++)
            SpawnTile();
    }

    void Update()
    {
        if (player.position.z + (initialTiles * tileLength) > zSpawn)
            SpawnTile();

        if (activeTiles.Count > initialTiles)
        {
            if (player.position.z > activeTiles[0].transform.position.z + tileLength)
                RemoveOldTile();
        }
    }

    void SpawnTile()
    {
        GameObject newTile = Instantiate(tilePrefabs[prefabIndex], new Vector3(0, 0, zSpawn), Quaternion.identity);
        activeTiles.Add(newTile);

        prefabIndex = (prefabIndex + 1) % tilePrefabs.Length;

        // Altın spawn
        int coinCount = Random.Range(minCoinsPerTile, maxCoinsPerTile + 1);
        for (int i = 0; i < coinCount; i++)
        {
            int lane = Random.Range(0, 3);
            float xPos = (lane - 1) * 1f;
            float zOffset = Random.Range(0.5f, tileLength - 0.5f);

            Vector3 coinPos = new Vector3(xPos, coinHeight, zSpawn + zOffset);
            Instantiate(altinPrefab, coinPos, Quaternion.identity);
        }

        zSpawn += tileLength;
    }

    void RemoveOldTile()
    {
        Destroy(activeTiles[0]);
        activeTiles.RemoveAt(0);
    }
}