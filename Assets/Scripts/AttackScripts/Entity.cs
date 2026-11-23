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

    public Transform target;

    public Rigidbody rb; /////

    [ShowIf(nameof(attackType), (int)AttackType.Beam)] [SerializeField] public float beam_Delay = 1f;
    [ShowIf(nameof(attackType), (int)AttackType.Beam)][SerializeField] public Collider beam_Collider;

    private EntityState current_State;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        Matching();
    }

    private void OnEnable()
    {
        if (current_State == null)
        {
            Matching();
        }
        else
        {
            current_State.Enter();
        }
    }
    private void Matching()
    {
        switch (attackType)
        {
            case AttackType.Wave:
                ChangeState(new EntityWaveState(this));
                break;
            case AttackType.Beam:
                ChangeState(new EntityBeamState(this));
                break;
            case AttackType.Bullet:
                ChangeState(new EntityBulletState(this));
                break;
        }
    }
    private void FixedUpdate()
    {

        current_State.Tick(Time.fixedDeltaTime);
    }
    public void ChangeState(EntityState newState)
    {
        current_State = newState;
        current_State.Enter();
    }

    public void SetDirection(Transform target)
    {
        if(rb == null) { return; }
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
