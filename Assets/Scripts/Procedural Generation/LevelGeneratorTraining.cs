using System;
using System.Collections.Generic;
using Unity.MLAgents;
using UnityEngine;

public class LevelGeneratorTraining : MonoBehaviour {
    [Header("Level Settings")]
    [SerializeField] int levelWidth;
    [SerializeField] int levelHeight;

    [SerializeField] float levelIntensity = 10f;
    [SerializeField] float smoothness = 25.5f;

    [SerializeField] float minSpikeThreshold;
    [SerializeField] float maxSpikeThreshold;
    [SerializeField] float coinChance = 0.1f;

    [Header("Curriculum Settings")]
    // These values are used to train agent and are not saved in the scene.
    // This prevents them from being overwritten when the scene is loaded
    [NonSerialized] public float spikeThresholdChange = 0f;
    [NonSerialized] public int maxConsecutiveSpikes = 2;
    [NonSerialized] public float enableSpikes = 1f;
    [NonSerialized] public float timeLimitEnabled = 1f;

    [Header("Update values")]
    [SerializeField] float intensityStep = 0.2f;
    [SerializeField] float smoothnessStep = 0.4f;
    [SerializeField] float minLevelIntensity = 10f;
    [SerializeField] float maxLevelIntensity = 20f;
    [SerializeField] float minSmoothness = 15f;
    [SerializeField] float maxSmoothness = 40f;

    [Header("Required Objects")]
    [SerializeField] List<GameObject> allTiles;
    [SerializeField] GameObject agent;
    [SerializeField] GameObject dirtTile, grassTile, spikeTile, coin, startZone, checkpoint, greatCoin;
    [SerializeField] Transform parent;

    float seedValue;

    int currentChunk;
    int maxChunks = 0;
    bool hasGenerated = false; // flag if the next chunk has been generated

    List<GameObject> oldTiles; // store previously generated tiles that need to be destroyed
    List<int> greatCoinPositions = new List<int>(); // store previously generated tiles that need to be destroyed
    Checkpoint checkpointScript;


    private void Awake() {
        seedValue = UnityEngine.Random.Range(-100000000, 100000000);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        // set curriculum variables
        spikeThresholdChange = Academy.Instance.EnvironmentParameters.GetWithDefault("spikeThresholdChange", -1f);
        maxConsecutiveSpikes = (int)Academy.Instance.EnvironmentParameters.GetWithDefault("maxConsecutiveSpikes", -1);
        enableSpikes = Academy.Instance.EnvironmentParameters.GetWithDefault("enableSpikes", 1f);
        timeLimitEnabled = Academy.Instance.EnvironmentParameters.GetWithDefault("timeLimitEnabled", 1f);

        // clear arrays
        allTiles.Clear();
        greatCoinPositions.Clear();

        // generate firt chunk and starting area
        Instantiate(startZone);
        GenerateCurrentChunk();
    }

    void Update() {
        // update curriculum variables
        float currentSpikeChange = Academy.Instance.EnvironmentParameters.GetWithDefault("spikeThresholdChange", 0f);
        int currentMaxSpikes = (int)Academy.Instance.EnvironmentParameters.GetWithDefault("maxConsecutiveSpikes", 4);
        float currentEnableSpikes = Academy.Instance.EnvironmentParameters.GetWithDefault("enableSpikes", 1f);
        float currentTimeLimit = Academy.Instance.EnvironmentParameters.GetWithDefault("timeLimitEnabled", 1f);

        if(Mathf.Abs(currentTimeLimit - timeLimitEnabled) > 0.01f) {
            timeLimitEnabled = currentTimeLimit;
            Debug.Log($"timeLimitEnabled updated to: {timeLimitEnabled}");
        }

        // calculate the non negative difference between the new and current value
        if(Mathf.Abs(currentSpikeChange - spikeThresholdChange) > 0.01f) {
            // only update if change is larger tha threshold
            spikeThresholdChange = currentSpikeChange;
            Debug.Log($"spikeThresholdChange updated to: {spikeThresholdChange}");
        }

        // calculate the non negative difference between the new and current value
        if(Mathf.Abs(currentEnableSpikes - enableSpikes) > 0.01f) {
            // only update if change is larger tha threshold
            enableSpikes = currentEnableSpikes;
            Debug.Log($"maxConsecutiveSpikes updated to: {maxConsecutiveSpikes}");
        }

        if(currentMaxSpikes != maxConsecutiveSpikes) {
            maxConsecutiveSpikes = currentMaxSpikes;
            Debug.Log($"enableSpikes updated to: {enableSpikes}");
        }
        // ============================================================================================================

        // x position of agent
        float furthestPosX = 0;

        if(agent != null) {
            furthestPosX = Mathf.Max(furthestPosX, agent.transform.position.x);
        }

        // index of chunk the agent/ agent is on
        int agentChunkIndex = Mathf.FloorToInt(furthestPosX / levelWidth);

        // when the agent enters the next chunk of generated terrain
        if(agentChunkIndex != currentChunk) {
            //Debug.Log("agent chunk index " + agentChunkIndex + "\n" + "current chunk index" + currentChunk);
            // update current chunk index and reset generation flag
            currentChunk = agentChunkIndex;
            hasGenerated = false;
        }

        UpdateLevel(furthestPosX);
    }

    void GenerateCurrentChunk(int chunkNum = 0) {
        Generate(chunkNum);
        TileCheck(allTiles, maxConsecutiveSpikes);
        DrawTiles(chunkNum);
    }

    void UpdateLevel(float agentX) {
        // check if this chunk hasn't been generated
        if(!hasGenerated) {
            int chunkStartX = currentChunk * levelWidth;
            float halfwayPoint = chunkStartX + (levelWidth / 2);

            //Debug.Log("x position of current chunk" + chunkStartX +
            //            " \n" +
            //            "halfway point of chunk" + halfwayPoint);

            // if agent reaches halfway through the chunk
            if(agentX >= halfwayPoint) {
                int nextChunk = currentChunk + 1;
                // if the next chunk is less than the max, it has not been
                // generated yet
                if(nextChunk > maxChunks) {
                    UpdateIntensity();

                    GenerateCurrentChunk(nextChunk);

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
        float probability = UnityEngine.Random.value; // random number between 0 & 1

        if(probability > 0.5) {
            levelIntensity += intensityStep;
            smoothness += smoothnessStep;
        }
        else {
            levelIntensity -= intensityStep;
            smoothness -= smoothnessStep;
        }

        // make sure they do not go above/below the min/max values
        // clamp will return the minimum value if the value < min
        // maximum if value > max
        // returns value if none apply
        levelIntensity = Mathf.Clamp(levelIntensity, minLevelIntensity, maxLevelIntensity);
        smoothness = Mathf.Clamp(smoothness, minSmoothness, maxSmoothness);
    }

    void Generate(int chunkNum = 0) {
        int startX = chunkNum * levelWidth;
        // update spike state based on changes from the curriculum
        float currentEnableSpikes = enableSpikes;

        for(int i = startX; i < startX + levelWidth; i++) {
            GameObject tileType = grassTile;
            // noise value to determine the tile type
            var (noiseValue, num) = CalculateHeight(i);

            if(currentEnableSpikes > 0.5f) {
                // update the thresholds based on the changes the curriculum makes
                float updatedMin = minSpikeThreshold - spikeThresholdChange;
                float updatedMax = maxSpikeThreshold + spikeThresholdChange;

                // Debug.Log("Current noise value" + noiseValue);
                if(noiseValue > updatedMin && noiseValue < updatedMax) {
                    tileType = spikeTile;
                }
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
            float probability = UnityEngine.Random.value;
            if(probability < coinChance) {
                SpawnObject(coin, x, levelHeight + 4);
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

        SpawnGreatCoin();
    }

    // calculate perlin noise
    (float, int) CalculateHeight(int x) {
        float noise = Mathf.PerlinNoise(x / smoothness, seedValue);
        int height = Mathf.RoundToInt(levelIntensity * noise);

        levelHeight = height;
        return (noise, height);
    }

    void TileCheck(List<GameObject> tiles, int maxAllowedSpikes) {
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

            if(spikeCount > maxAllowedSpikes) {
                //Debug.Log("replacing tile: " + tiles[ i ] + "at index" + i);
                tiles[ i ] = grassTile;
                int rewardZoneIndex = i;

                spikeCount = 0;
                //Debug.Log("counter: " + spikeCount);
                greatCoinPositions.Add(i);
            }
        }
    }

    void SpawnGreatCoin() {
        foreach(int i in greatCoinPositions) {
            if(i < allTiles.Count) {
                var (noise, height) = CalculateHeight(i);
                float xPos = i;
                float yPos = height + 1;

                GameObject reward = Instantiate(greatCoin, new Vector2(xPos, yPos), Quaternion.identity);
            }
        }
    }

    void SpawnObject(GameObject obj, int width, int height) {
        obj = Instantiate(obj, new Vector2(width, height), Quaternion.identity);
        obj.transform.parent = parent;
    }

    // getters to be used by agent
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