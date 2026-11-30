using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyAttackState : EnemyState
{
    private float timer = 100f;
    private float attackCooldown = 0f;
    public EnemyAttackState(Enemy enemy) : base(enemy) { }
    public override void Enter()
    {
        Debug.Log("Enemy : Enter Attack state");
        timer = enemy.Attack_Duration;
        attackCooldown = 0f;

        if (enemy.attackSystem_List == null || enemy.attackSystem_List.Count <= 0) { return; }
        enemy.current_AttackSystem = enemy.attackSystem_List[Random.Range(0,enemy.attackSystem_List.Count)];
        enemy.PlayAnim("Attack");
    }
    public override void Tick(float delta)
    {
        LookAtTarget(delta);

        if (attackCooldown > 0f)
        {
            attackCooldown -= delta;
        }

        if (enemy.current_AttackSystem != null && attackCooldown <= 0f)
        {
            enemy.current_AttackSystem.OnAttack(enemy.current_AttackSystem.GetEntity(),enemy.target.transform);
            attackCooldown = enemy.Attack_Rate;
        }
        timer -= delta;
        if (timer <= 0f)
        {
            Exit();
        }
    }
    public override void Exit()
    {
        Debug.Log("Enemy : Exit Attack state");
        enemy.ChangeState(new EnemyIdleState(enemy));
    }

    private void LookAtTarget(float delta)
    {
        Vector3 targetDirection = enemy.target.transform.position - enemy.transform.position;
        targetDirection.y = 0f;
        Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
        enemy.transform.rotation = Quaternion.Slerp(enemy.transform.rotation, targetRotation, 15f * Time.deltaTime);
    }

}
