using UnityEngine;

public class Coins : MonoBehaviour, Item
{
    public void Collect() {
        Destroy(gameObject);
    }
}