using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour {
    [Header("Level Settings")]
    [SerializeField] int levelWidth;

    [Range(10, 20)]
    [SerializeField] float levelIntensity;
    [Range(10, 50)]
    [SerializeField] float smoothness;

    [SerializeField] float minSpikeThreshold;
    [SerializeField] float maxSpikeThreshold;

    [Header("Required Objects")]
    [SerializeField] List<GameObject> allTiles;
    [SerializeField] List<GameObject> collectables;
    [SerializeField] GameObject player;
    [SerializeField] GameObject dirtTile, grassTile, spikeTile, coin, startZone;
    [SerializeField] Transform parent;

    float seedValue;

    int currentChunk;
    int maxChunks = 0;
    bool hasGenerated = false; // flag if the next chunk has been generated

    List<GameObject> oldTiles; // store previously generated tiles that need to be destroyed
    public List<int> coinIndex;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        seedValue = Random.Range(-100000000, 100000000);

        Instantiate(startZone);
        Generate();
        TileCheck(allTiles);
        DrawTiles();
    }

    void Update() {
        // x position of player
        float playerPosX = player.GetComponent<Transform>().position.x;
        // index of chunk the player is on
        int playerChunkIndex = Mathf.FloorToInt(playerPosX / levelWidth);

        // when the player enters the next chunk of generated terrain
        if(playerChunkIndex != currentChunk) {
            //Debug.Log("player chunk index " + playerChunkIndex + "\n" + "current chunk index" + currentChunk);
            // update current chunk index and reset generation flag
            currentChunk = playerChunkIndex;
            hasGenerated = false;
        }

        UpdateLevel(playerPosX);
    }

    void UpdateLevel(float playerX) {
        // check if this chunk hasn't been generated
        if(!hasGenerated) {
            int chunkStartX = currentChunk * levelWidth;
            float halfwayPoint = chunkStartX + (levelWidth / 2);

            //Debug.Log("x position of current chunk" + chunkStartX + 
            //            " \n" + 
            //            "halfway point of chunk" + halfwayPoint);

            // if player reaches halfway through the chunk
            if(playerX >= halfwayPoint) {
                int nextChunk = currentChunk + 1;
                // if the next chunk is less than the max, it has not been
                // generated yet
                if(nextChunk > maxChunks) {
                    UpdateIntensity();

                    Generate(nextChunk);

                    TileCheck(allTiles);
                    DrawTiles(nextChunk);

                    maxChunks = nextChunk;
                    //Debug.Log("most chunks generated" + maxChunks);
                    // stop generation
                    hasGenerated = true;
                }
            }
        }
    }

    void UpdateIntensity() {
        // increase or decrease the intensity and smoothness of the level
        float probability = Random.value; // random number between 0 & 1
        float changeValue = Random.Range(5, 10);

        if(probability > 0.5 ) {
            levelIntensity += changeValue;
            smoothness += changeValue;
        }
        else {
            levelIntensity -= changeValue;
            smoothness -= changeValue;
        }
    }

    void Generate(int chunkNum = 0) {
        int startX = chunkNum * levelWidth;

        for(int i = startX; i < startX + levelWidth; i++) {
            GameObject tileType;
            // noise value to determine the tile type
            var (noiseValue, num) = CalculateHeight(i);
            //float noiseValue = Mathf.PerlinNoise(i / smoothness, seedValue);

            // Debug.Log("Current noise value" + noiseValue);
            if(noiseValue > minSpikeThreshold && noiseValue < maxSpikeThreshold) {
                tileType = spikeTile;
            }
            else {
                tileType = grassTile;
            }

            AddTiles(allTiles, tileType);
        }
    }

    void DrawTiles(int chunkNum = 0) {
        int startX = chunkNum * levelWidth;

        // draw tiles from the new chunk only
        for(int x = startX; x < startX + levelWidth; x++) {
            // skip tiles with no type
            if(x >= allTiles.Count) {
                continue; 
            }
            var (noiseValue, levelHeight) = CalculateHeight(x);

            for(int y = 0; y < levelHeight; y++) {
                SpawnObject(dirtTile, x, y);
            }
            SpawnObject(allTiles[x], x, levelHeight);
            //SpawnObject(collectables[x], x, levelHeight + 5);
        }

        // draw coins
        for(int x = startX; x < startX + collectables.Count; x++) {
            var (noiseValue, levelHeight) = CalculateHeight(x);
            SpawnObject(collectables[x], coinIndex[ x ], levelHeight + 5);
            Debug.Log("Current coin: " + collectables[ x ] + "spawned at xPos " + coinIndex[ x ]);
        }
    }

    // calculate perlin noise
    (float, int) CalculateHeight(int x) {
        float noise = Mathf.PerlinNoise(x / smoothness, seedValue);
        int height = Mathf.RoundToInt(levelIntensity * noise);
        
        return (noise,  height);
    }
    
    void AddTiles(List<GameObject> tileList, GameObject inTile) {
        //Debug.Log(inTile.name);
        tileList.Add(inTile);
    }

    void TileCheck(List<GameObject> tiles) {
        int spikeCount = 0;

        for(int i = 0; i < tiles.Count; i++) {
            if(tiles[i].name == "Spike") {
                //Debug.Log("spike found");
                spikeCount++;
            }
            else {
                //Debug.Log("grass found");
                spikeCount = 0;
                //Debug.Log("counter: " + spikeCount);
            }

            if(spikeCount > 4) {
                //Debug.Log("replacing tile: " + tiles[ i ] + "at index" + i);
                tiles[i] = grassTile;
                spikeCount = 0;
                // add a coin to collectable array
                AddTiles(collectables, coin);
                coinIndex.Add(i);
                //Debug.Log("counter: " + spikeCount);
            }
        }
    }

    void SpawnObject(GameObject obj, int width, int height) {
        obj = Instantiate(obj, new Vector2(width, height), Quaternion.identity);
        obj.transform.parent = parent;
    }
}