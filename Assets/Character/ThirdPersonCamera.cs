using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;  // Asigna el personaje aquí
    public float distance = 4f;
    public float sensitivity = 2f;
    public float minY = -30f;
    public float maxY = 60f;

    private float rotX;
    private float rotY;

    [Header("Input")]
    public Vector2 lookInput; // Este lo llenará el InputManager

    [Header("Camera Offset")]
    public Vector3 cameraOffset = new Vector3(0, 1.5f, 0); // 📌 Ajusta la altura aquí

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        // Rotación usando el input recibido
        rotX += lookInput.x * sensitivity;
        rotY -= lookInput.y * sensitivity;
        rotY = Mathf.Clamp(rotY, minY, maxY);

        // Aplicamos la rotación y colocamos la cámara detrás del jugador con offset
        Quaternion rotation = Quaternion.Euler(rotY, rotX, 0);
        transform.position = target.position + cameraOffset - rotation * Vector3.forward * distance;
        transform.LookAt(target.position + cameraOffset);
    }

    // 📌 Método para actualizar desde el InputManager
    public void UpdateLookInput(Vector2 newLookInput)
    {
        lookInput = newLookInput;
    }
}
