using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour {

    PlayerInputs controls;
    PlayerInputs.PlayerInputActions playerInput;
    PlayerInputs.UIInputActions UIInput;

    // Inputs
    private Vector2 movementInput;

    // Booleans
    public bool IsMovable;
    // Set by the pause menu: no player or dialog input reaches the game while paused
    public bool IsPaused;
    // The device of the last game input, so button prompts can show keyboard keys or gamepad buttons
    public bool UsingGamepad { get; private set; }

    #region Delegates and Events

    #region Movement delegate and events
    public delegate void MovementHandler(Vector2 dir);
    public event MovementHandler OnMove;

    // Delegate for actions like jump, use, dash, etc.
    public delegate void ActionHandler();
    public event ActionHandler OnJumpButtonPressed;
    public event ActionHandler OnJumpButtonReleased;
    public event ActionHandler OnInteracting;
    public event ActionHandler OnPausePressed;
    public event ActionHandler OnDropPressed;
    #endregion

    #region UI delegates and events
    public delegate void UIHandler();
    public event UIHandler OnPassButtonPressed;
    #endregion

    #endregion

    // Singleton
    private static InputManager _instance;
    public static InputManager Instance { get { return _instance; } }

    private void Awake ()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this;
        }

        IsMovable = true;

        controls = new PlayerInputs();
        playerInput = controls.PlayerInput;
        UIInput = controls.UIInput;

        UsingGamepad = Gamepad.current != null;
        foreach (InputActionMap map in controls.asset.actionMaps)
        {
            map.actionTriggered += ctx => UsingGamepad = ctx.control.device is Gamepad;
        }

        #region Player Inputs
        // Horizontal player movement
        playerInput.Movement.performed += ctx => movementInput = ctx.ReadValue<Vector2>();
        playerInput.Movement.canceled += ctx => movementInput = Vector2.zero;

        // Jump
        playerInput.Jump.started += _ => JumpStarted();
        playerInput.Jump.canceled += _ => JumpEnded();

        // Use
        playerInput.Interact.performed += _ => { if (!IsPaused) OnInteracting?.Invoke(); };

        playerInput.Exit.performed += _ => OnPausePressed?.Invoke();

        // Drop a carried item (Q / gamepad Y)
        playerInput.Drop.performed += _ => { if (IsMovable && !IsPaused) OnDropPressed?.Invoke(); };
        #endregion

        #region UI Inputs
        UIInput.Pass.performed += _ => { if (!IsPaused) OnPassButtonPressed?.Invoke(); };
        #endregion
    }

    private void Update ()
    {
        // Send zero while locked, otherwise the player keeps the last direction and slides.
        OnMove?.Invoke(IsMovable && !IsPaused ? movementInput : Vector2.zero);
    }

    private void JumpStarted()
    {
        if(IsMovable && !IsPaused)
        {
            OnJumpButtonPressed?.Invoke();
        }
    }

    private void JumpEnded()
    {
        if(IsMovable && !IsPaused)
        {
            OnJumpButtonReleased?.Invoke();
        }
    }

    private void OnEnable ()
    {
        controls.Enable();
    }

    private void OnDestroy ()
    {
        controls.Disable();
    }
}
