using System;
using UnityEngine;

public class Coin : MonoBehaviour, IItem {
    public static event Action<int, GameObject> OnCoinCollect;
    public int value = 5;

    public void Collect(GameObject collector) {
        // sets up an event other scripts can subscribe to
        // when the coin is collected, another script handles its value
        OnCoinCollect.Invoke(value, collector);

        SoundEffectManager.Play("Coin");
        Destroy(gameObject);
    }
}