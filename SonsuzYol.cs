using System.Collections.Generic;
using UnityEngine;

public class SonsuzYol : MonoBehaviour
{
    public GameObject tilePrefab;
    public Transform player;

    private float zKonum;
    private List<GameObject> activeTiles = new List<GameObject>();

    void Start()
    {
        zKonum = -3f;

        for (int i = 0; i < 10; i++)
        {
            SpawnTile();
        }
    }

    void SpawnTile()
    {
        GameObject yeniTile = Instantiate(tilePrefab, new Vector3(0, 0, zKonum), Quaternion.identity);
        activeTiles.Add(yeniTile);
        zKonum += 3f;
    }

    void Update()
    {
        if (player.position.z > zKonum - 30f)
        {
            SpawnTile();
        }

        if (activeTiles.Count > 15 && player.position.z - activeTiles[0].transform.position.z > 30f)
        {
            Destroy(activeTiles[0]);
            activeTiles.RemoveAt(0);
        }
    }
}