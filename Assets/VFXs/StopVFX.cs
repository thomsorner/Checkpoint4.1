using UnityEngine;
using UnityEngine.VFX;

public class StopVFX : MonoBehaviour
{
    [Header("Duración del efecto")]
    public float stopDelay = 1f;

    [Header("Parámetro principal (ej: partículas base)")]
    public string mainSpawnRateParam = "SpawnRate";
    public float mainInitialRate = 1000f;

    [Header("Parámetro secundario (ej: humo)")]
    public string smokeSpawnRateParam = "smokeSpawnRate";
    public float smokeInitialRate = 32f;

    private VisualEffect vfx;

    void Start()
    {
        vfx = GetComponent<VisualEffect>();

        if (vfx == null)
        {
            Debug.LogWarning("No se encontró un VisualEffect en este GameObject.");
            return;
        }

        // Establecer valores iniciales si existen los parámetros
        if (vfx.HasFloat(mainSpawnRateParam))
            vfx.SetFloat(mainSpawnRateParam, mainInitialRate);

        if (vfx.HasFloat(smokeSpawnRateParam))
            vfx.SetFloat(smokeSpawnRateParam, smokeInitialRate);

        // Lanzar el VFX si no se ha activado aún
        vfx.Play();

        // Detener el spawneo después del tiempo
        Invoke(nameof(StopSpawning), stopDelay);
    }

    void StopSpawning()
    {
        if (vfx == null) return;

        // Apagar los parámetros si existen
        if (vfx.HasFloat(mainSpawnRateParam))
            vfx.SetFloat(mainSpawnRateParam, 0f);

        if (vfx.HasFloat(smokeSpawnRateParam))
            vfx.SetFloat(smokeSpawnRateParam, 0f);
    }
}
