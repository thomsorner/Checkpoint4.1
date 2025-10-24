using UnityEngine;

public class PowerUpObject : MonoBehaviour
{
    public PowerUpType powerUpType; // Puedes elegir qué power up es desde el inspector

    private void OnTriggerEnter(Collider other)
    {
        // Verifica que el objeto que entra es el jugador
        if (other.CompareTag("Player"))
        {
            PowerUpsManager powerUpsManager = other.GetComponent<PowerUpsManager>();

            if (powerUpsManager != null)
            {
                powerUpsManager.ActivatePowerUp(powerUpType);
            }

            // Destruye el objeto del mundo después de activarlo
            Destroy(gameObject);
        }
    }
}
