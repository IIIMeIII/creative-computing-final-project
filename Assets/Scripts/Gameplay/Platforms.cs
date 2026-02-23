using UnityEngine;

public class Platforms : MonoBehaviour {
    [SerializeField] int platformWidth;

    public int PlatformWidth {
        get { 
            return platformWidth; 
        }

        set { 
            platformWidth = value; 
        }
    }
}