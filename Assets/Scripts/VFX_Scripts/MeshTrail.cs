using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeshTrail : MonoBehaviour
{
    [Header("Time Settings")]
    public float activeTime = 2f;              // Duration in seconds for how long the trail effect stays active
    public float meshLifeTime = 3f;            // How long each ghost stays visible before returning to the pool
    private bool isTrailActive;

    [Header("Spawn Settings")]
    public float meshRefreshRate = 0.1f;       // Spawn interval for generating new trail meshes
    public Transform positionToSpawn;          // Reference transform for positioning the spawned trail

    [Header("Material & Shader Settings")]
    public Material mat;                       // Material assigned to trail objects (e.g., Fresnel/Glow shader)
    public string shaderVarRef = "_Alpha";     // Shader reference name for animating transparency
    public float shaderVarRate = 0.1f;         // Rate of alpha reduction per step
    public float shaderVarRefreshRate = 0.05f; // Step rate for the alpha fade-out loop

    [Header("Object Pooling Settings")]
    public int poolSize = 30;                  // Total pre-spawned ghost objects in the pool
    private Queue<GameObject> trailPool = new Queue<GameObject>();
    private Transform poolContainer;

    void Start()
    {
        InitializePool();
    }

    // Initialize and pre-spawn ghost objects at the beginning
    void InitializePool()
    {
        poolContainer = new GameObject("MeshTrail_PoolContainer").transform;

        for (int i = 0; i < poolSize; i++)
        {
            GameObject ghostObj = new GameObject("Pooled_Ghost");
            ghostObj.transform.SetParent(poolContainer);

            ghostObj.AddComponent<MeshFilter>();
            MeshRenderer mr = ghostObj.AddComponent<MeshRenderer>();
            mr.material = mat;

            ghostObj.SetActive(false);
            trailPool.Enqueue(ghostObj);
        }
    }

    // Get a ghost object from the pool (or reuse if available)
    GameObject GetPooledObject()
    {
        if (trailPool.Count > 0)
        {
            GameObject ghostObj = trailPool.Dequeue();
            ghostObj.SetActive(true);
            return ghostObj;
        }
        else
        {
            // Fallback if pool runs out: dynamically create a new one
            GameObject ghostObj = new GameObject("Pooled_Ghost_Extra");
            ghostObj.transform.SetParent(poolContainer);
            ghostObj.AddComponent<MeshFilter>();
            MeshRenderer mr = ghostObj.AddComponent<MeshRenderer>();
            mr.material = mat;
            return ghostObj;
        }
    }

    // Return a ghost object back to the pool
    void ReturnToPool(GameObject ghostObj)
    {
        ghostObj.SetActive(false);
        trailPool.Enqueue(ghostObj);
    }

    void Update()
    {
        // Trigger trail effect on Spacebar press if not currently active
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!isTrailActive)
            {
                StartCoroutine(ActivateTrail(activeTime));
            }
        }
    }

    IEnumerator ActivateTrail(float timeActive)
    {
        isTrailActive = true;

        while (timeActive > 0)
        {
            timeActive -= meshRefreshRate;

            SkinnedMeshRenderer[] skinnedMeshRenderers = GetComponentsInChildren<SkinnedMeshRenderer>();

            // 1. Process Skinned Mesh Renderers using Object Pooling
            foreach (var skinnedMesh in skinnedMeshRenderers)
            {
                if (skinnedMesh == null) continue;

                GameObject ghostObj = GetPooledObject();
                ghostObj.transform.SetPositionAndRotation(positionToSpawn.position, positionToSpawn.rotation);

                MeshFilter mf = ghostObj.GetComponent<MeshFilter>();
                MeshRenderer mr = ghostObj.GetComponent<MeshRenderer>();

                Mesh mesh = new Mesh();
                skinnedMesh.BakeMesh(mesh);
                mf.mesh = mesh;

                // Reset material alpha back to full before animating
                ResetMaterialAlpha(mr.material);

                // Start fade out and return to pool after duration
                StartCoroutine(AnimateAndReturn(ghostObj, mr.material, meshLifeTime));
            }

            MeshRenderer[] meshRenderers = GetComponentsInChildren<MeshRenderer>();

            // 2. Process Static Mesh Renderers using Object Pooling
            foreach (var meshRend in meshRenderers)
            {
                if (meshRend == null) continue;
                if (meshRend.transform.name.Contains("Ghost")) continue;

                MeshFilter mfOriginal = meshRend.GetComponent<MeshFilter>();
                if (mfOriginal != null && mfOriginal.sharedMesh != null)
                {
                    GameObject ghostObj = GetPooledObject();
                    ghostObj.transform.position = meshRend.transform.position;
                    ghostObj.transform.rotation = meshRend.transform.rotation;
                    ghostObj.transform.localScale = meshRend.transform.localScale;

                    MeshFilter mf = ghostObj.GetComponent<MeshFilter>();
                    MeshRenderer mr = ghostObj.GetComponent<MeshRenderer>();

                    mf.mesh = mfOriginal.sharedMesh;

                    ResetMaterialAlpha(mr.material);
                    StartCoroutine(AnimateAndReturn(ghostObj, mr.material, meshLifeTime));
                }
            }

            yield return new WaitForSeconds(meshRefreshRate);
        }

        isTrailActive = false;
    }

    // Reset shader alpha property back to 1 (fully visible) when reused from pool
    void ResetMaterialAlpha(Material material)
    {
        if (material != null)
        {
            material.SetFloat(shaderVarRef, 1f);
        }
    }

    // Coroutine to fade out material alpha and return the object to the pool
    IEnumerator AnimateAndReturn(GameObject ghostObj, Material material, float duration)
    {
        float elapsedTime = 0f;
        float startAlpha = material.GetFloat(shaderVarRef);

        while (elapsedTime < duration)
        {
            elapsedTime += shaderVarRefreshRate;
            float currentAlpha = material.GetFloat(shaderVarRef);

            if (currentAlpha > 0)
            {
                currentAlpha -= shaderVarRate;
                material.SetFloat(shaderVarRef, Mathf.Max(currentAlpha, 0f));
            }

            yield return new WaitForSeconds(shaderVarRefreshRate);
        }

        ReturnToPool(ghostObj);
    }
}