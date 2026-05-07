using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour {
    [Header("Level Settings")]
    [SerializeField] int levelWidth;
    [SerializeField] int levelHeight;

    [SerializeField] float levelIntensity = 10f;
    [SerializeField] float smoothness = 25.5f;

    [SerializeField] float minLevelIntensity = 10f;
    [SerializeField] float maxLevelIntensity = 20f;

    [SerializeField] float minSmoothness = 15f;
    [SerializeField] float maxSmoothness = 40f;

    [SerializeField] int maxSpikes = 5;
    [SerializeField] int minSpikes = 2;

    [SerializeField] float coinChance = 0.1f;
    [SerializeField] float coinTypeChance = 0.5f;

    [Header("Spike settings")]
    [SerializeField] float minSpikeThreshold;
    [SerializeField] float maxSpikeThreshold;

    [SerializeField] float minMaxSpikeThreshold = 0.6f;
    [SerializeField] float maxMaxSpikeThreshold = 0.9f;

    [SerializeField] float minMinSpikeThreshold = 0.2f;
    [SerializeField] float maxMinSpikeThreshold = 0.5f;
    
    [Header("Update values")]
    [SerializeField] float intensityStep = 0.2f;
    [SerializeField] float smoothnessStep = 0.4f;
    [SerializeField] float spikeThresholdStep = 0.1f;

    [Header("Required Objects")]
    [SerializeField] GameObject player, agent;
    [SerializeField] GameObject dirtTile, grassTile, spikeTile, coin, checkpoint, startZone, greatCoin;

    [SerializeField] Transform parent;
    [SerializeField] List<GameObject> allTiles;
    [SerializeField] List<GameObject> collectables;

    [Header("Other")]
    [SerializeField] List<int> coinIndex;

    [NonSerialized] public float timeLimitEnabled = 1f;

    float seedValue;
    int currentChunk;
    int maxChunks = 0;
    int currentSpikes;
    bool hasGenerated = false; // flag if the next chunk has been generated

    List<GameObject> oldTiles; // store previously generated tiles that need to be destroyed
    Checkpoint checkpointScript;

    private void Awake() {
        seedValue = UnityEngine.Random.Range(-100000000, 100000000);
        currentSpikes = maxSpikes;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {

        Instantiate(startZone);
        Generate();
        TileCheck(allTiles, currentSpikes);
        DrawTiles();
    }

    void Update() {
        // x position of player
        float furthestPosX = 0;

        if(player != null) {
            furthestPosX = Mathf.Max(furthestPosX, player.transform.position.x);
        }
        if(agent != null) {
            furthestPosX = Mathf.Max(furthestPosX, agent.transform.position.x);
        }

        // index of chunk the player/ agent is on
        int playerChunkIndex = Mathf.FloorToInt(furthestPosX / levelWidth);

        // when the player enters the next chunk of generated terrain
        if(playerChunkIndex != currentChunk) {
            //Debug.Log("player chunk index " + playerChunkIndex + "\n" + "current chunk index" + currentChunk);
            // update current chunk index and reset generation flag
            currentChunk = playerChunkIndex;
            hasGenerated = false;
        }

        UpdateLevel(furthestPosX);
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

                    TileCheck(allTiles, currentSpikes);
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
        // increase or decrease the level variables
        float probability = UnityEngine.Random.value; // random number between 0 & 1

        Debug.Log($"old values: levelIntensity: {levelIntensity}, smoothness: {smoothness}, " +
            $"maxSpikeThreshold: {maxSpikeThreshold}, minSpikeThreshold: {minSpikeThreshold}, currentSpikes {currentSpikes}");

        if(probability > 0.5) {
            levelIntensity += intensityStep;
            smoothness += smoothnessStep;
            maxSpikeThreshold += spikeThresholdStep;
            minSpikeThreshold += spikeThresholdStep;
            currentSpikes += 1; 
        }
        else {
            levelIntensity -= intensityStep;
            smoothness -= smoothnessStep;
            maxSpikeThreshold -= spikeThresholdStep;
            minSpikeThreshold -= spikeThresholdStep;
            currentSpikes -= 1;
        }

        // make sure they do not go above/below the min/max values
        // clamp will return the minimum value if the value < min
        // maximum if value > max
        // returns value if none apply
        levelIntensity = Mathf.Clamp(levelIntensity, minLevelIntensity, maxLevelIntensity);
        smoothness = Mathf.Clamp(smoothness, minSmoothness, maxSmoothness);
        maxSpikeThreshold = Mathf.Clamp(maxSpikeThreshold, minMaxSpikeThreshold, maxMaxSpikeThreshold);
        minSpikeThreshold = Mathf.Clamp(minSpikeThreshold, minMinSpikeThreshold, maxMinSpikeThreshold);
        currentSpikes = Mathf.Clamp(currentSpikes, minSpikes, maxSpikes);

        Debug.Log($"updated values: levelIntensity: {levelIntensity}, smoothness: {smoothness}, " +
            $"maxSpikeThreshold: {maxSpikeThreshold}, minSpikeThreshold: {minSpikeThreshold}, currentSpikes {currentSpikes}");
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

            allTiles.Add(tileType);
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

            // draw dirt
            for(int y = 0; y < levelHeight; y++) {
                SpawnObject(dirtTile, x, y);
            }
            // draw top tiles (grass/spikes)
            SpawnObject(allTiles[ x ], x, levelHeight);

            // spawn coins randomly
            float spawnProbability = UnityEngine.Random.value;
            
            if(spawnProbability < coinChance) {
                float typeProbability = UnityEngine.Random.value;
                // decide the type of coin that will be spawned
                //Debug.Log($"coin probability {typeProbability}");
                GameObject coinType = (typeProbability > coinTypeChance) ? greatCoin : coin;

                SpawnObject(coinType, x, levelHeight + 4);
            }
        }

        GameObject checkpointObject = Instantiate(checkpoint, new Vector2(startX + levelWidth, 0), Quaternion.identity);
        // use string interpolation to substitute the chunk number to rename the checkpoint
        checkpointObject.name = $"Checkpoint_{chunkNum}";

        // set the index of the checkpoint
        checkpointScript = checkpointObject.GetComponent<Checkpoint>();
        if(checkpointScript != null) {
            checkpointScript.checkpointIndex = chunkNum;
        }
    }

    // calculate perlin noise
    (float, int) CalculateHeight(int x) {
        float noise = Mathf.PerlinNoise(x / smoothness, seedValue);
        int height = Mathf.RoundToInt(levelIntensity * noise);

        levelHeight = height;
        return (noise, height);
    }

    void TileCheck(List<GameObject> tiles, int maxConsecutiveSpikes) {
        int spikeCount = 0;
        int lastSpikeIndex = -1;

        for(int i = 0; i < tiles.Count; i++) {
            if(tiles[ i ].name == "Spike") {
                //Debug.Log("spike found");
                spikeCount++;
                lastSpikeIndex = i;
            }
            else {
                //Debug.Log("grass found");
                spikeCount = 0;
                //Debug.Log("counter: " + spikeCount);
            }

            if(spikeCount > maxConsecutiveSpikes) {
                //Debug.Log("replacing tile: " + tiles[ i ] + "at index" + i);
                tiles[ i ] = grassTile;
                spikeCount = 0;
                //Debug.Log("counter: " + spikeCount);
            }
        }
    }

    void SpawnObject(GameObject obj, int width, int height) {
        obj = Instantiate(obj, new Vector2(width, height), Quaternion.identity);
        obj.transform.parent = parent;
    }

    public int LevelWidth {
        get {
            return levelWidth;
        }
    }

    public int LevelHeight {
        get {
            return levelHeight;
        }
    }

}