using System.Collections.Generic;
using UnityEngine;

public class VerticalCylinderBeamDamage : MonoBehaviour
{
    [SerializeField] private Entity entity;


    [SerializeField] private float height = 10f;
    [SerializeField] private float radius = 1.5f;
    [SerializeField] private float damagePerTick = 10f;
    [SerializeField] private float tickInterval = 0.25f;
    [SerializeField] private LayerMask playerMask;

    private readonly Dictionary<GameObject, float> nextHitTime = new Dictionary<GameObject, float>();

    private void Update()
    {
        // Calculate the bottom and top center points of the capsule (inset by radius to avoid bulging ends)
        float inset = Mathf.Min(radius, height * 0.45f);
        Vector3 bottom = transform.position + Vector3.up * inset;
        Vector3 top = transform.position + Vector3.up * (height - inset);

        // Scan the capsule volume for any player colliders inside the beam
        Collider[] hits = Physics.OverlapCapsule(bottom, top, radius, playerMask);

        foreach (Collider col in hits)
        {
            // Resolve the root player object if the collider is on a child object
            GameObject player = col.attachedRigidbody != null ? col.attachedRigidbody.gameObject : col.gameObject;

            if (Time.time < GetNextHitTime(player)) continue;
            nextHitTime[player] = Time.time + tickInterval;

            if (player.TryGetComponent<HealthSystem>(out var health))
            {
                health.OnDecreaseHealth(damagePerTick);
            }
        }
    }

    private float GetNextHitTime(GameObject target)
    {
        return nextHitTime.TryGetValue(target, out float t) ? t : 0f;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        float inset = Mathf.Min(radius, height * 0.45f);
        Vector3 bottom = transform.position + Vector3.up * inset;
        Vector3 top = transform.position + Vector3.up * (height - inset);

        Gizmos.DrawWireSphere(bottom, radius);
        Gizmos.DrawWireSphere(top, radius);
        Gizmos.DrawLine(transform.position, transform.position + Vector3.up * height);
    }
}