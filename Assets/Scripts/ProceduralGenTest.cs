using System.Collections.Generic;
using UnityEngine;

public class ProceduralGenTest : MonoBehaviour {
    [SerializeField] GameObject tile;
    //[SerializeField] List<GameObject> tileTypes;

    private List<GameObject> allTiles;

    int levelLength = 30;
    float heightValue = 5;
    float smoothness = 20;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        for(int x = 0; x < levelLength; x++) {
            float height = heightValue * Mathf.PerlinNoise1D(x / smoothness);
            for(int y = 0; y < height; y++) {
                Instantiate(tile, new Vector2(x, y), Quaternion.identity);
            }
        }
    }

    // Update is called once per frame
    void Update() {

    }
}
