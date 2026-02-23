using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GenerateLevel : MonoBehaviour {
    [SerializeField] GameObject testPrefab;
    [SerializeField] GameObject player;

    List<GameObject> activePlatforms = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        Instantiate(testPrefab);
        Tilemap[] tilemaps = testPrefab.GetComponentsInChildren<Tilemap>();

        foreach(Tilemap tilemap in tilemaps) {
            Debug.Log(tilemap.name);
            //BoundsInt tilemapBounds = map.Value.cellBounds; // the border of the saved tilemap
            //// store all the positions and tiles within the boundaries of the tilemap
            //for(int x = tilemapBounds.xMin; x < tilemapBounds.xMax; x++) {
            //    for(int y = tilemapBounds.yMin; y < tilemapBounds.yMax; y++) {
            //    }
        }
    }

    // Update is called once per frame
    void Update() {

    }
}

/*public float GetPrefabWidth() {
    Tilemap[] tilemaps = GetComponentsInChildren<Tilemap>();

    if(tilemaps.Length == 0)
        return 0f;

    Bounds totalBounds = new Bounds();
    bool hasTiles = false;

    foreach(Tilemap tilemap in tilemaps) {
        // ALWAYS compress bounds first for accurate measurements
        tilemap.CompressBounds();

        // Check if this tilemap actually has tiles
        if(tilemap.cellBounds.size.x > 0 || tilemap.cellBounds.size.y > 0) {
            if(!hasTiles) {
                totalBounds = tilemap.localBounds;
                hasTiles = true;
            }
            else {
                totalBounds.Encapsulate(tilemap.localBounds);
            }
        }
    }

    return hasTiles ? totalBounds.size.x : 0f;
}*/

/*// IMPROVED version with CompressBounds
public float GetTotalWidth(GameObject prefab) {
    Tilemap[] tilemaps = prefab.GetComponentsInChildren<Tilemap>();
    Bounds totalBounds = new Bounds();
    bool boundsInitialized = false;

    foreach(Tilemap tilemap in tilemaps) {
        // IMPORTANT: Compress bounds to remove empty space
        tilemap.CompressBounds();

        // Now this accurately reflects only the area with tiles
        Bounds cellBounds = tilemap.localBounds;

        // Skip tilemaps with no tiles
        if(cellBounds.size.magnitude < 0.001f)
            continue;

        if(!boundsInitialized) {
            totalBounds = cellBounds;
            boundsInitialized = true;
        }
        else {
            totalBounds.Encapsulate(cellBounds);
        }
    }

    return boundsInitialized ? totalBounds.size.x : 0f;
}*/