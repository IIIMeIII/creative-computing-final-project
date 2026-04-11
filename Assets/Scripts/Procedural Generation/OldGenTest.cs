using UnityEngine;
using UnityEngine.Tilemaps;

public class ProceduralLevelGenerator : MonoBehaviour
{
    [SerializeField] int maxRepeats;

    [SerializeField] int width;
    [SerializeField] int height;
    [SerializeField] int minHeight;
    [SerializeField] int maxHeight;

    [SerializeField] int PlatformHeight;
    [SerializeField] int PlatformWidth;

    [SerializeField] Tilemap tilemap;
    [SerializeField] TileBase tileBase;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LevelGeneration();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void LevelGeneration() {
        // COULD DELETE TILES BELOW CERTAIN THRESHOLD TO CREATE DEATH PIT
        int repeatValue = 0;
        // create a new game object for the set width and height
        for(int x = 0; x < width; x++) {
            if(repeatValue == 0) {
                // first generate ground at random height then set repeat value
                height = Random.Range(minHeight, maxHeight);
                GenerateGround(x);
                repeatValue = maxRepeats;
            }
            else { 
                // continue to generate ground at the random height until repeat value = 0
                GenerateGround(x);
                repeatValue--;
            }
        }

        //GeneratePlatforms();
    }

    private void GenerateGround(int x) {
        for(int y = 0; y < height; y++) {
            //spawnObject(dirt, x, y);
            SpawnTile(tilemap, tileBase, x, y);
        }
    }

    //private void GeneratePlatforms() {
    //    int maxPlatforms = Random.Range(1, 5);
    //    Debug.Log(maxPlatforms);

    //    int platformGap = 10;

    //    int minPlatformHeight = PlatformHeight - 1;
    //    int maxPlatformHeight = PlatformHeight + 3;

    //    PlatformHeight = Random.Range(minPlatformHeight, maxPlatformHeight);

    //    for(int i = 0; i < maxPlatforms; i++) {
    //        for(int x = 0; x < PlatformWidth; x++) {
    //            //spawnObject(platform, x + platformGap, PlatformHeight);
    //        }
    //    }
    //}

    private void SpawnTile(Tilemap targetTilemap, TileBase tile, int x, int y) {
        targetTilemap.SetTile(new Vector3Int(x, y, 0), tile);
    }
}

/* TESTING FOR GENERATING PLATFORMS
        * 
        * int minPlatformHeight = PlatformHeight - 1;
       int maxPlatformHeight = PlatformHeight + 3;

       PlatformHeight = Random.Range(minPlatformHeight, maxPlatformHeight);

       for(int x = 0; x < PlatformWidth; x++) { 
           spawnObject(platform, x, PlatformHeight);
       }*/