using UnityEngine;
using UnityEngine.InputSystem;

public class Player : BaseBehaviour {
    int score = 0;

    private void OnEnable() {
        // player listens for event
        Coin.OnCoinCollect += OnCoinCollected;
    }

    private void OnDisable() {
        // player stop listening for event
        Coin.OnCoinCollect -= OnCoinCollected;
    }

    void OnCoinCollected(int amount) {
        score += amount;
        Debug.Log("player's score: " + score);
    }

    public void Move(InputAction.CallbackContext context) {
        horizontalMovement = context.ReadValue<Vector2>().x;
    }

    public void Jump(InputAction.CallbackContext context) {
        if(context.performed) {
            JumpInput(true);
        }
        else if(context.canceled) {
            JumpInput(false);
        }
    }
}