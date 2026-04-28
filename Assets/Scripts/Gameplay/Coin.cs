using System;
using UnityEngine;

public class Coin : MonoBehaviour, IItem {
    public static event Action<int> OnCoinCollect;
    public int value = 5;

    public void Collect() {
        // sets up an event other scripts can subscribe to
        // when the coin is collected, another script handles its value
        OnCoinCollect.Invoke(value);
        Destroy(gameObject);
    }
}