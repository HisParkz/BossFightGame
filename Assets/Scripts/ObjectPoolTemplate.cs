using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ObjectPoolTemplate : MonoBehaviour
{
    public List<GameObject> Prefabs;

    public int poolSize = 20;
    public int maxSize = 30;
    ObjectPool<GameObject> pool;

    public bool is_SpawnOnStart;

    public bool is_Sapperate_Container = false;
    public string container_Name;
    public GameObject container;


    public List<GameObject> objects_List;
    void Awake()
    {
        pool = new ObjectPool<GameObject>(CreatePrefabs, OnGetPrefabs,
            OnReleasePrefabs, OnDestroyPrefabs, true, maxSize);

        if(is_SpawnOnStart) { Spawn(); }
    }

    private void Spawn()
    {
        if(is_Sapperate_Container)
        {
            container = new GameObject();
            container.gameObject.name = container_Name;
        }
        for (int i = 0; i < poolSize; i++)
        {
            GameObject newObj = Instantiate(Prefabs[0]);
            newObj.gameObject.SetActive(false);

            objects_List.Add(newObj);

            if (!is_Sapperate_Container)
            {
                newObj.transform.SetParent(transform, false);
            }
            else
            {
                newObj.transform.SetParent(container.transform, false);
            }
        }
    }

    GameObject CreatePrefabs()
    {
        if(Prefabs.Count > 1)
        {
            return Instantiate(Prefabs[Random.Range(0, Prefabs.Count)]);
        }
        else
        {
            return Instantiate(Prefabs[0]);
        }
    }

    void OnGetPrefabs(GameObject Prefabs)
    {
        Prefabs.SetActive(true);
    }

    void OnReleasePrefabs(GameObject Prefabs)
    {
        Prefabs.SetActive(false);
    }

    void OnDestroyPrefabs(GameObject Prefabs)
    {
        Destroy(Prefabs);
    }

    public GameObject Get()
    {
        return pool.Get();  
    }

    public void Release(GameObject Prefabs)
    {
        pool.Release(Prefabs);
    }
}
