using UnityEngine;
using UnityEngine.InputSystem;

public class Player : BaseBehaviour {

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