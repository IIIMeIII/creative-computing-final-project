using UnityEngine;

public class DistanceTracker : MonoBehaviour {
    float totalDistance = 0;
    float bestDistance = 0;
    float furthestXPos = 0;

    Vector3 lastPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        lastPosition = transform.position;
        furthestXPos = transform.position.x;
    }

    // Update is called once per frame
    void Update() {
        // calculate the distance traveled forwards each frame
        Vector3 currentPosition = transform.position;
        float currentX = transform.position.x;
        float distanceTraveled = Vector3.Distance(currentPosition, lastPosition);

        if(currentX > furthestXPos) {
            float progress = currentX - furthestXPos;
            totalDistance += progress;

            furthestXPos = currentX;

            if(totalDistance > bestDistance) {
                bestDistance = totalDistance;
                //Debug.Log($"{gameObject.name}'s best distance is: {bestDistance}");
            }
        }

        lastPosition = currentPosition;
    }

    public void ResetDistance() {
        totalDistance = 0;
        bestDistance = 0;
        furthestXPos = transform.position.x;
        lastPosition = transform.position;
    }

    public float TotalDistance {
        get {
            return totalDistance;
        }
    }

    public float BestDistance {
        get {
            return bestDistance;
        }
    }
}