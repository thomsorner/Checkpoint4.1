using UnityEngine;
using UnityEngine.VFX; // Necesario para controlar VFX Graph
using System.Collections; // Para activar efectos que usen corrutinas

public class PowerUpsManager : MonoBehaviour
{
    private Animator animator;
    private PlayerManager playerManager;

    [Header("VFX References")]
    [Tooltip("Efecto Visual de subida de nivel (VFX Graph)")]
    public VisualEffect vfxLevelUp;

    [Tooltip("Efecto Visual opcional para SpeedUp (puedes dejar vacío)")]
    public VisualEffect vfxSpeedUp;

    [Header("Optional Trail Effect (para SpeedUp u otros power-ups)")]
    [Tooltip("Trail de malla opcional (por ejemplo para SpeedUp)")]
    public MeshTrail meshTrail;

    private void Start()
    {
        animator = GetComponentInChildren<Animator>();
        playerManager = GetComponent<PlayerManager>();

        // Asegurarse de que los VFX no se reproduzcan al inicio
        if (vfxLevelUp != null) vfxLevelUp.Stop();
        if (vfxSpeedUp != null) vfxSpeedUp.Stop();
    }

    /// <summary>
    /// Activa el power-up correspondiente según el tipo.
    /// </summary>
    public void ActivatePowerUp(PowerUpType powerUpType)
    {
        switch (powerUpType)
        {
            case PowerUpType.LevelUp:
                TriggerLevelUp();
                break;

            case PowerUpType.SpeedUp:
                TriggerSpeedUp();
                break;

            default:
                Debug.LogWarning($"PowerUpType {powerUpType} no implementado aún.");
                break;
        }
    }

    /// <summary>
    /// Efectos activados cuando el jugador sube de nivel.
    /// </summary>
    private void TriggerLevelUp()
    {
        // Activar animación
        if (animator != null)
        {
            animator.SetTrigger("LevelUp");
        }
        else
        {
            Debug.LogWarning("No se encontró un Animator para el LevelUp.");
        }

        // Activar VFX
        if (vfxLevelUp != null)
        {
            vfxLevelUp.Play();
        }
    }

    /// <summary>
    /// Efectos activados cuando se recoge un SpeedUp.
    /// </summary>
    private void TriggerSpeedUp()
    {
        // Si el PlayerManager tiene un método específico para modificar velocidad, aquí lo llamas:
        // playerManager.ApplySpeedBoost();

        // Activar Trail
        if (meshTrail != null)
        {
            meshTrail.StartTrail();
        }
        else
        {
            Debug.LogWarning("MeshTrail no asignado en PowerUpsManager (requerido para SpeedUp).");
        }

        // Activar VFX opcional para SpeedUp
        if (vfxSpeedUp != null)
        {
            vfxSpeedUp.Play();
        }
    }

    /// <summary>
    /// Botones de prueba en el inspector (clic derecho sobre el componente).
    /// </summary>
    [ContextMenu("DEBUG: Trigger LevelUp")]
    private void DebugTriggerLevelUp() => TriggerLevelUp();

    [ContextMenu("DEBUG: Trigger SpeedUp")]
    private void DebugTriggerSpeedUp() => TriggerSpeedUp();
}
