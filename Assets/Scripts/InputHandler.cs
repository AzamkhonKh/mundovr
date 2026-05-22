using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    public PlayerController PlayerController;
    private InputAction _moveAction, _lookAction, _jumpAction;

    void Start()
    {
        _moveAction = InputSystem.actions.FindAction("Move");
        _lookAction = InputSystem.actions.FindAction("Look");
        _jumpAction = InputSystem.actions.FindAction("Jump");

        _jumpAction.performed += OnJumpPerformed;
        _jumpAction.Enable();
        Cursor.visible = false;

    }

    void Update()
    {
        Vector2 movementVecotor = _moveAction.ReadValue<Vector2>();
        PlayerController.Move(movementVecotor);
        Vector2 rotationVector = _lookAction.ReadValue<Vector2>();
        PlayerController.Rotate(rotationVector);
    }
    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        PlayerController.Jump();
    }
}