using UnityEngine;

public class GenTest : MonoBehaviour {
    [SerializeField] int levelWidth;
    [Range(0, 100)]
    [SerializeField] float noiseValue, smoothness;

    [SerializeField] GameObject dirtTile, grassTile;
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
            spawnObject(grassTile, x, levelHeight);
        }
    }

    void spawnObject(GameObject obj, int width, int height) {
        obj = Instantiate(obj, new Vector2(width, height), Quaternion.identity);
        obj.transform.parent = parent;
    }
}