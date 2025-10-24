using System.Collections;
using UnityEngine;

public class MeshTrail : MonoBehaviour
{
    [Header("Trail Settings")]
    public float activeTime = 2f;
    public float meshRefreshRate = 0.1f;
    public float meshDestroyDelay = 3f;

    [Header("Spawn Settings")]
    public Transform positionToSpawn;

    [Header("Material Animation")]
    public Material mat;
    public string shaderVarRef;
    public float shaderVarRate = 0.1f;
    public float shaderVarFreshRate = 0.05f;

    private bool isTrailActive;
    private SkinnedMeshRenderer[] skinnedMeshRenderers;

    // ✅ Método para activar el trail desde otro script (ej: PowerUpsManager)
    public void StartTrail()
    {
        if (!isTrailActive)
            StartCoroutine(ActivateTrail(activeTime));
    }

    private IEnumerator ActivateTrail(float timeActive)
    {
        isTrailActive = true;

        // Obtener todos los skinned mesh renderers si aún no se han asignado
        if (skinnedMeshRenderers == null || skinnedMeshRenderers.Length == 0)
            skinnedMeshRenderers = GetComponentsInChildren<SkinnedMeshRenderer>();

        while (timeActive > 0)
        {
            timeActive -= meshRefreshRate;

            for (int i = 0; i < skinnedMeshRenderers.Length; i++)
            {
                // Crear objeto vacío para el mesh horneado
                GameObject cloneObj = new GameObject("MeshTrailClone");
                cloneObj.transform.SetPositionAndRotation(positionToSpawn.position, positionToSpawn.rotation);
                cloneObj.transform.localScale = skinnedMeshRenderers[i].transform.lossyScale;

                // Añadir componentes de renderizado
                MeshRenderer mr = cloneObj.AddComponent<MeshRenderer>();
                MeshFilter mf = cloneObj.AddComponent<MeshFilter>();

                // Hornear la malla para congelar su pose actual
                Mesh mesh = new Mesh();
                skinnedMeshRenderers[i].BakeMesh(mesh);
                mf.mesh = mesh;
                mr.material = new Material(mat); // instancia independiente

                // Animar parámetro del shader
                StartCoroutine(AnimateMaterialFloat(mr.material, 0f, shaderVarRate, shaderVarFreshRate));

                // Destruir el objeto después del tiempo asignado
                Destroy(cloneObj, meshDestroyDelay);
            }

            yield return new WaitForSeconds(meshRefreshRate);
        }

        isTrailActive = false;
    }

    private IEnumerator AnimateMaterialFloat(Material mat, float goal, float rate, float refreshRate)
    {
        float valueToAnimate = mat.GetFloat(shaderVarRef);

        while (valueToAnimate > goal)
        {
            valueToAnimate -= rate;
            mat.SetFloat(shaderVarRef, valueToAnimate);
            yield return new WaitForSeconds(refreshRate);
        }

        mat.SetFloat(shaderVarRef, goal); // asegurar valor final
    }
}
