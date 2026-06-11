using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using static GameInputAction;

[System.Serializable]
public class Vector2Event : UnityEvent<Vector2> { }

public class InputManager : MonoBehaviour, IPlayerActions
{
    [SerializeField]
    private PlayerCharacterMovement playerMovement;

    // Variable untuk menyimpan reference object input action
    private GameInputAction _inputAction;

    private void Awake()
    {
        // Membuat object GameInputAction
        _inputAction = new GameInputAction();

        // Mengaktifkan input action
        _inputAction.Enable();

        // Mengaktifkan action map Player
        _inputAction.Player.Enable();

        // Menghubungkan callback
        _inputAction.Player.SetCallbacks(this);

        TestEvent.Invoke(true);
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("Interact");
        }
    }

    [System.Serializable]
    public class BoolEvent : UnityEvent<bool> { }

    public BoolEvent TestEvent;

    public BoolEvent OnSprintInput;
    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("SPRINT PERFORMED");
            playerMovement.SetSprint(true);
        }

        if (context.canceled)
        {
            Debug.Log("SPRINT CANCELED");
            playerMovement.SetSprint(false);
        }
    }

    public Vector2Event OnMoveInput;

    public void OnMove(InputAction.CallbackContext context)
    {
        OnMoveInput?.Invoke(context.ReadValue<Vector2>());
    }
}