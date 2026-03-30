using System.Collections.Generic;
using UnityEngine;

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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        seedValue = Random.Range(-100000000, 100000000);

        GenerateStartZone();
        Generate();
        TileCheck(allTiles);
        DrawTiles();
    }

    private void GenerateStartZone() {
        Instantiate(startZone);
    }

    void Generate() {
        for(int i = 0; i < levelWidth; i++) {
            GameObject tileType;
            // noise value to determine the tile type
            float noiseValue = Mathf.PerlinNoise(i / smoothness, seedValue);

            // Debug.Log("Current noise value" + noiseValue);
            if(noiseValue > minSpikeThreshold && noiseValue < maxSpikeThreshold) {
                tileType = spikeTile;
            }
            else {
                tileType = grassTile;
            }

            InitialiseTiles(tileType);
        }
    }

    void DrawTiles() {
        for(int x = 0; x < allTiles.Count; x++) {
            float noiseValue = Mathf.PerlinNoise(x / smoothness, seedValue);
            int levelHeight = Mathf.RoundToInt(levelIntensity * noiseValue);

            for(int y = 0; y < levelHeight; y++) {
                SpawnObject(dirtTile, x, y);
            }
            SpawnObject(allTiles[x], x, levelHeight);

        }
    }
    
    void InitialiseTiles(GameObject inTile) {
        //Debug.Log(inTile.name);
        allTiles.Add(inTile);
    }

    void TileCheck(List<GameObject> tiles) {
        int spikeCount = 0;
        for(int i = 0; i < allTiles.Count; i++) {
            if(allTiles[ i ].name == "Spike") {
                //Debug.Log("spike found");
                spikeCount++;
            }
            else {
                //Debug.Log("grass found");
                spikeCount = 0;
                //Debug.Log("counter: " + spikeCount);
            }

            if(spikeCount > 4) {
                //Debug.Log("replacing tile: " + allTiles[ i ] + "at index" + i);
                allTiles[ i ] = grassTile;
                spikeCount = 0;
                //Debug.Log("counter: " + spikeCount);
            }
        }
    }

    void SpawnObject(GameObject obj, int width, int height) {
        obj = Instantiate(obj, new Vector2(width, height), Quaternion.identity);
        obj.transform.parent = parent;
    }
}