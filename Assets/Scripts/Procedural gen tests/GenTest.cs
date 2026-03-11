using System.Collections.Generic;
using UnityEngine;

public class GenTest : MonoBehaviour {
    [SerializeField] int levelWidth;
    [Range(0, 100)]
    [SerializeField] float noiseValue, smoothness;
    [SerializeField] int spikeThreshold;

    [SerializeField] List<GameObject> allTiles;
    [SerializeField] GameObject dirtTile, grassTile, spikeTile;
    [SerializeField] Transform parent;
    float seedValue;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        seedValue = Random.Range(-100000000, 100000000);
        Generate();
    }

    void Generate() {
        for(int x = 0; x < levelWidth; x++) {
            //int minHeight = levelHeight - 1;
            //int maxHeight = levelHeight + 2;
            //levelHeight = Random.Range(minHeight, maxHeight);

            // perlin noise
            int levelHeight = Mathf.RoundToInt(noiseValue * Mathf.PerlinNoise(x / smoothness, seedValue));

            for(int y = 0; y < levelHeight; y++) {
                spawnObject(dirtTile, x, y);
            }

            Debug.Log("Current noise value" + levelHeight);
            spawnObject(grassTile, x, levelHeight);
            if(levelHeight > spikeThreshold) {
                spawnObject(spikeTile, x, levelHeight + 1);
            }
        }
    }

    void InitialiseTiles(GameObject inTile) {
        allTiles.Add(inTile);
    }

    void spawnObject(GameObject obj, int width, int height) {
        obj = Instantiate(obj, new Vector2(width, height), Quaternion.identity);
        obj.transform.parent = parent;
    }
}