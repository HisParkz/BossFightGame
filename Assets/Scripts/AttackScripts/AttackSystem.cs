using System.Collections;
using UnityEngine;
[RequireComponent(typeof(ObjectPoolTemplate))]

public class AttackSystem : MonoBehaviour
{
    public FactionType faction;
    public float despawnTime = 4f;

    [SerializeField] private ObjectPoolTemplate pool;

    [Header("TMP")]
    public GameObject TMP_Entity;
    public Transform TMP_Target;

    public void OnAttack(GameObject entity,Transform target)
    {
        if (entity == null)
        {
            entity = GetEntity();
            if (entity == null) return;
        }

        Entity entityScript = entity.GetComponent<Entity>();
        if (entityScript == null) return;

        entity.transform.rotation = Quaternion.identity;
        entity.transform.position = transform.position;

        entityScript.faction = faction;
        entityScript.target = target;
        entityScript.SetDirection(target);
        entityScript.PlaySFX();

        StartCoroutine(EntityDespawn(entity));
    }
    public GameObject GetEntity()
    {
        if(pool == null) { return null; }

        for(int i = 0; i < pool.objects_List.Count; i++)
        {
            if (!pool.objects_List[i].gameObject.activeInHierarchy)
            {
                pool.objects_List[i].SetActive(true);
                return pool.objects_List[i];
            }

        }
        return null;
    }

    private IEnumerator EntityDespawn(GameObject entity)
    {
        yield return new WaitForSeconds(despawnTime);
        entity.gameObject.SetActive(false);
    }
}
