using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    InputManager inputManager;
    PlayerMovement3rd playerMovement3rd;

    private void Awake()
    {
        inputManager = GetComponent<InputManager>();
        playerMovement3rd = GetComponent<PlayerMovement3rd>();
    }

    private void Update()
    {
        inputManager.HandleAllInputs();
    }

    private void FixedUpdate()
    {
        playerMovement3rd.HandleAllMovement();
    }
}
