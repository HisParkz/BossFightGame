using SmallHedge.SoundManager;
using UnityEngine;
using UnityEngine.EventSystems;
using static UnityEngine.EventSystems.EventTrigger;

public class Entity : MonoBehaviour
{
    public AttackType attackType;
    public SoundType soundType;
    public FactionType faction;
    public float damage = 10f;

    public Vector3 direction = Vector3.zero; //////
    [SerializeField] public float moveSpeed = 10f; ////
    public Rigidbody rb; /////


    private EntityState current_State;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        ChangeState(new EntityWaveState(this));
    }

    private void FixedUpdate()
    {
        //float currentScaler = TimeManager.Instance.time_Scaler;

        //if (rb != null)
        //{
        //    Vector3 targetVelocity = direction * moveSpeed * currentScaler;

        //    rb.linearVelocity = targetVelocity;
        //}
        current_State.Tick(Time.deltaTime);
    }
    public void ChangeState(EntityState newState)
    {
        current_State = newState;
        current_State.Enter();
    }

    public void SetDirection(Transform target)
    {
        rb.angularVelocity = Vector3.zero;
        rb.linearVelocity = Vector3.zero;


        Vector3 newDirection = (target.position - transform.position).normalized;
        newDirection.y = 0;

        direction = newDirection;

        Quaternion targetRotation = Quaternion.LookRotation(newDirection);
        transform.rotation = targetRotation;

        rb.AddForce(newDirection * moveSpeed * Time.deltaTime * TimeManager.Instance.time_Scaler, ForceMode.Impulse);
        PlaySFX();
    }
    public void PlaySFX()
    {
        SoundManager.PlaySound(soundType, SoundManager.instance.GetSource());
    }
}
