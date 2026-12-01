using UnityEngine;
using UnityEngine.InputSystem;
using System;

// Singleton that reads Unity Input System actions and exposes them as events for other scripts to subscribe to
public class PlayerInputManager : MonoBehaviour
{
    public static PlayerInputManager Instance { get; private set; }
    private InputSystem_Actions inputSystemActions;
    public event Action<Vector2> OnMove;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        inputSystemActions = new InputSystem_Actions();
    }

    // Enables the input asset and binds action callbacks
    private void OnEnable()
    {
        inputSystemActions.Enable();
        inputSystemActions.Player.Move.performed += HandleMove;
    }

    // Unbinds callbacks and disables the input asset to stop receiving input
    private void OnDisable()
    {
        inputSystemActions.Player.Move.performed -= HandleMove;
        inputSystemActions.Disable();
    }

    // Forwards the movement vector from the input action to subscribers
    private void HandleMove(InputAction.CallbackContext context)
    {
        OnMove?.Invoke(context.ReadValue<Vector2>());
    }
}