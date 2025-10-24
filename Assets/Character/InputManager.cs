using UnityEngine;

public class InputManager : MonoBehaviour
{
    PlayerControls3rd playerControls;
    AnimatorManager3rd animatorManager;
    PlayerMovement3rd playerMovement3rd;

    public Vector2 movementInput;
    public Vector2 cameraInput; // <--- Nuevo valor para cámara

    private float moveAmount;

    public float verticalInput;
    public float horizontalInput;
    public float mouseXInput; // <--- Se usa para rotaciones horizontales de cámara
    public float mouseYInput; // <--- Se usa para rotaciones verticales de cámara
    public bool shiftInput;

    private void Awake()
    {
        animatorManager = GetComponent<AnimatorManager3rd>();
        playerMovement3rd = GetComponent<PlayerMovement3rd>();
    }

    private void OnEnable()
    {
        if (playerControls == null)
        {
            playerControls = new PlayerControls3rd();

            // Movimiento
            playerControls.PlayerMovement.Movement.performed += ctx => movementInput = ctx.ReadValue<Vector2>();

            // Correr
            playerControls.PlayerActions.Shift.performed += ctx => shiftInput = true;
            playerControls.PlayerActions.Shift.canceled += ctx => shiftInput = false;

            // Cámara (nuevo)
            playerControls.PlayerCamera.Look.performed += ctx => cameraInput = ctx.ReadValue<Vector2>();
            playerControls.PlayerCamera.Look.canceled += ctx => cameraInput = Vector2.zero;
        }
        playerControls.Enable();
    }

    private void OnDisable()
    {
        playerControls.Disable();
    }

    public void HandleAllInputs()
    {
        HandleMovementInput();
        HandleRunningInput();
        HandleCameraInput(); // <--- Ahora también manejamos cámara
    }

    private void HandleMovementInput()
    {
        verticalInput = movementInput.y;
        horizontalInput = movementInput.x;

        moveAmount = Mathf.Clamp01(Mathf.Abs(horizontalInput) + Mathf.Abs(verticalInput));
        animatorManager.UpdateAnimatorValues(0, moveAmount, playerMovement3rd.isRunning);
    }

    private void HandleRunningInput()
    {
        if (shiftInput && moveAmount > 0.5f)
        {
            playerMovement3rd.isRunning = true;
        }
        else
        {
            playerMovement3rd.isRunning = false;
        }
    }

    // Nuevo método para procesar el movimiento de cámara
    private void HandleCameraInput()
    {
        mouseXInput = cameraInput.x;
        mouseYInput = cameraInput.y;
        FindObjectOfType<ThirdPersonCamera>().UpdateLookInput(cameraInput);

    }
}
