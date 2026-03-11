using UnityEngine;
using System.Collections.Generic;

public class test : MonoBehaviour {
    [SerializeField] GameObject dirt, spike;
    [SerializeField] List<GameObject> allTiles;

    private GameObject tempTile;

    [SerializeField] int levelLength = 40; // initial width of level
    [Range(0, 100)]
    [SerializeField] float heightValue = 10f, smoothness = 20;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {


        //InitialiseTiles();
        Generate();
    }

    public void Generate() {
        for (int x = 0; x < levelLength; x++) {
            //int minHeight = height - 1;
            //int maxHeight = height + 2;
            float height = heightValue * Mathf.PerlinNoise1D(x / smoothness);

            for (int y = 0; y < height; y++) {
                if (height < 5f) {
                    tempTile = dirt;
                    Debug.Log("this tile will be: dirt");
                }
                else if (height > 6f && height < 7f) {
                    tempTile = spike;
                    Debug.Log("this tile will be: spike");
                }
                Instantiate(tempTile, new Vector2(x, y), Quaternion.identity);
                InitialiseTiles(tempTile, height);
                //Debug.Log("current tile position: " + dirt.transform.position + "Current noise val: " + height);
            }
        }
    }

    private void InitialiseTiles(GameObject inTile, float noiseValue) {
        allTiles.Add(inTile);
        //Debug.Log("current tile position: " + dirt.transform.position + "Current noise val: " + noiseValue);

        if (noiseValue < 5f) {
            Debug.Log("this tile will be: dirt");
        }
        else if(noiseValue > 6f && noiseValue < 7f) {
            Debug.Log("this tile will be: spike");
        }
    }

    public void ClearTiles() {
        foreach (var tile in allTiles) {
            Destroy(tile);
        }
    }


    // Update is called once per frame
    void Update() {
        
    }
}