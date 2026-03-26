using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GenTest : MonoBehaviour {
    [SerializeField] int levelWidth;
    [Range(0, 100)]
    [SerializeField] float levelIntensity, smoothness;
    [SerializeField] float minSpikeThreshold;
    [SerializeField] float maxSpikeThreshold;

    [SerializeField] List<GameObject> allTiles;
    [SerializeField] GameObject dirtTile, grassTile, spikeTile, startZone;
    [SerializeField] Transform parent;

    float seedValue;
    float startZoneWidth;
    //TilemapCollider2D startZoneCollider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        seedValue = Random.Range(-100000000, 100000000);

        //startZoneCollider = startZone.GetComponentInChildren<TilemapCollider2D>();
        //startZoneWidth = startZoneCollider.bounds.size.y;
        //Debug.Log("zone prefab bounds x: " + startZoneWidth);

        GenerateStartZone();
        Generate();
        tileCheck(allTiles);
    }

    private void GenerateStartZone() {
        Instantiate(startZone);
    }

    void Generate() {
        for(int x = 16; x < levelWidth; x++) {
            GameObject tileType;
            // perlin noise used for height of ground
            float noiseValue = Mathf.PerlinNoise(x / smoothness, seedValue);
            int levelHeight = Mathf.RoundToInt(levelIntensity * noiseValue);
        
            for(int y = 0; y < levelHeight; y++) {
                spawnObject(dirtTile, x + (int)startZoneWidth, y);
            }

            //Debug.Log("Current noise value" + noiseValue);
            spawnObject(grassTile, x, levelHeight);
            tileType = grassTile;

            if(noiseValue > minSpikeThreshold && noiseValue < maxSpikeThreshold) {
                tileType = spikeTile;
                spawnObject(spikeTile, x, levelHeight + 1);
            }

            InitialiseTiles(tileType);
        }
    }

    void InitialiseTiles(GameObject inTile) {
        allTiles.Add(inTile);
    }

    void tileCheck(List<GameObject> tiles) {
        int spikeCount = 0;
        foreach(var tile in tiles) {
            if(tile.name == "Spike") {
                Debug.Log("current spike count: " + spikeCount);
                spikeCount++;
            }

            if(spikeCount > 3) {
                Debug.Log("removing spike");
                tiles.Remove(tile);
                spikeCount = 0;
            }
        }
    }

    void spawnObject(GameObject obj, int width, int height) {
        obj = Instantiate(obj, new Vector2(width, height), Quaternion.identity);
        obj.transform.parent = parent;
    }
}