using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.LowLevel;
using static UnityEngine.Rendering.HableCurve;
[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private float vision_Range = 10f;

    public GameObject target;
    private EnemyState current_State;

    [Header("Idle State")]
    [SerializeField] private float idle_Duration = 5f;

    [Header("Attack State")]
    [SerializeField] private float attack_Duration = 5f;
    [SerializeField] private float attack_Rate = 1f;
    public List<AttackSystem> attackSystem_List;
    public AttackSystem current_AttackSystem;

    [SerializeField] private Animator animator;

    public float Idle_Duration {get { return idle_Duration; }private set { idle_Duration = value; }}
    public float Attack_Duration { get { return attack_Duration; } private set { attack_Duration = value; } }
    public float Attack_Rate { get { return attack_Rate; } private set { attack_Rate = value; } }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, vision_Range);    
    }

    private void Start()
    {
        ChangeState(new EnemyIdleState (this));
    }
    private void Update()
    {
        if (current_State != null && !TimeManager.Instance.IfPause())
        {
            current_State.Tick(Time.deltaTime);
        }
    }
    public void ChangeState(EnemyState newState)
    {
        current_State = newState;
        current_State.Enter();
    }
    public void OnDeadState()
    {
        current_State = new EnemyDeadState(this);
        current_State.Enter();
    }

    public void PlayAnim(string stateName)
    {
        if(animator == null) { return; }
        animator.CrossFade(stateName,0.2f);
    }
}
