using System.Collections;
using UnityEngine;
[RequireComponent(typeof(ObjectPoolTemplate))]

public class AttackSystem : MonoBehaviour
{
    public FactionType faction;
    public AttackType AttackType;
    public float moveSpeed = 50f;
    public float despawnTime = 3f;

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

        entityScript.faction = faction;


        Rigidbody rb = entity.GetComponent<Rigidbody>();
        if(rb == null) { return; }
        rb.angularVelocity = Vector3.zero;
        rb.linearVelocity = Vector3.zero;

        entity.transform.rotation = Quaternion.identity;
        entity.transform.position = transform.position;

        Vector3 direction = (target.position - entity.transform.position).normalized;
        direction.y = 0;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        entity.transform.rotation = targetRotation;

        rb.AddForce(direction * moveSpeed * Time.deltaTime * TimeManager.Instance.time_Scaler, ForceMode.Impulse);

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
