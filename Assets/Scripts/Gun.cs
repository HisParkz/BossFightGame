using SmallHedge.SoundManager;
using System.Collections;
using UnityEngine;

public class Gun : MonoBehaviour
{
    [SerializeField] private ParticleSystem ShootingSystem;
    [SerializeField] private Transform BulletSpawnPoint;
    [SerializeField] private ParticleSystem ImpactParticleSystem;
    [SerializeField] private float ShootDelay = 0.1f;
    [SerializeField] private float Speed = 100f;
    [SerializeField] private LayerMask Mask;
    [SerializeField] private bool BouncingBullets;
    [SerializeField] private float BounceDistance = 10f;
    [SerializeField] private ObjectPoolTemplate pool;

    private float LastShootTime;

    private void Update()
    {
        bool isPaused = TimeManager.Instance != null && TimeManager.Instance.IfPause();
        if (Input.GetMouseButtonDown(0) && !isPaused)
        {
            Shoot();
        }
    }

    public void Shoot()
    {
        if (Time.time < LastShootTime + ShootDelay) return;

        LastShootTime = Time.time;

        if (ShootingSystem != null)
        {
            ShootingSystem.Play();
        }

        SoundManager.PlaySound(SoundType.Shoot, SoundManager.instance.GetSource());

        TrailRenderer trail = GetTrail();
        if (trail == null) return;

        Vector3 origin = BulletSpawnPoint.position;
        Vector3 direction = BulletSpawnPoint.forward;

        if (Physics.Raycast(origin, direction, out RaycastHit hit, float.MaxValue, Mask))
        {
            StartCoroutine(SpawnTrail(trail, hit.point, hit.normal, BounceDistance, true));
        }
        else
        {
            StartCoroutine(SpawnTrail(trail, origin + direction * 100f, Vector3.zero, BounceDistance, false));
        }
    }

    private IEnumerator SpawnTrail(TrailRenderer trail, Vector3 hitPoint, Vector3 hitNormal, float remainingBounceDistance, bool madeImpact)
    {
        Vector3 startPosition = trail.transform.position;
        Vector3 incomingDirection = (hitPoint - startPosition).normalized;

        float distance = Vector3.Distance(startPosition, hitPoint);
        float startingDistance = distance;

        if (startingDistance > 0.001f)
        {
            while (distance > 0f)
            {
                float progress = 1f - (distance / startingDistance);
                trail.transform.position = Vector3.Lerp(startPosition, hitPoint, progress);
                distance -= Time.deltaTime * Speed;
                yield return null;
            }
        }

        trail.transform.position = hitPoint;

        if (madeImpact)
        {
            Instantiate(ImpactParticleSystem, hitPoint, Quaternion.LookRotation(hitPoint));
            if (BouncingBullets && remainingBounceDistance > 0.01f)
            {
                Vector3 bounceDirection = Vector3.Reflect(incomingDirection, hitNormal).normalized;
                Vector3 bounceOrigin = hitPoint + hitNormal * 0.01f;

                if (Physics.Raycast(bounceOrigin, bounceDirection, out RaycastHit bounceHit, remainingBounceDistance, Mask))
                {
                    float traveled = Vector3.Distance(hitPoint, bounceHit.point);
                    yield return StartCoroutine(SpawnTrail(
                        trail,
                        bounceHit.point,
                        bounceHit.normal,
                        remainingBounceDistance - traveled,
                        true
                    ));
                    yield break;
                }
                else
                {
                    yield return StartCoroutine(SpawnTrail(
                        trail,
                        hitPoint + bounceDirection * remainingBounceDistance,
                        Vector3.zero,
                        0f,
                        false
                    ));
                    yield break;
                }
            }
        }

        trail.Clear();
        trail.gameObject.SetActive(false);
        trail.transform.position = BulletSpawnPoint.position;
    }

    private TrailRenderer GetTrail()
    {
        for (int i = 0; i < pool.objects_List.Count; i++)
        {
            GameObject obj = pool.objects_List[i];
            if (!obj.activeInHierarchy)
            {
                TrailRenderer trail = obj.GetComponent<TrailRenderer>();
                if (trail == null) continue;

                trail.transform.position = BulletSpawnPoint.position;
                obj.SetActive(true);
                trail.Clear();
                return trail;
            }
        }
        return null;
    }
}