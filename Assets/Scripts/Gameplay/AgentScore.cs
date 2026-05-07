using System;
using UnityEngine;

public static class AgentScore {
    public static event Action<int> OnAgentCoinCollect;

    public static void IncreaseAgentScore(int amount) {
        OnAgentCoinCollect?.Invoke(amount);
    }
}