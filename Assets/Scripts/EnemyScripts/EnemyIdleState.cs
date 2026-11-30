using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class EnemyIdleState : EnemyState
{
    private float timer = 100f;
    public EnemyIdleState(Enemy enemy) : base(enemy) { }
    public override void Enter()
    {
        Debug.Log("Enemy : Enter Idle state");
        timer = enemy.Idle_Duration;
        enemy.PlayAnim("Idle");
    }
    public override void Tick(float delta)
    {
        LookAtTarget(delta);
        timer -= delta;
        if (timer <= 0f)
        {
            Exit();
        }
    }
    public override void Exit()
    {
        Debug.Log("Enemy : Exit Idle state");
        enemy.ChangeState(new EnemyAttackState(enemy));
    }
    private void LookAtTarget(float delta)
    {
        Vector3 targetDirection = enemy.target.transform.position - enemy.transform.position;
        targetDirection.y = 0f;
        Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
        enemy.transform.rotation = Quaternion.Slerp(enemy.transform.rotation, targetRotation, 15f * Time.deltaTime);
    }
}
