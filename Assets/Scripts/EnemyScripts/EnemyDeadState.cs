using UnityEngine;

public class EnemyDeadState : EnemyState
{
    public EnemyDeadState(Enemy enemy) : base(enemy) { }

    public override void Enter()
    {
        Debug.Log("Enemy : Enter Dead state");
    }
    public override void Tick(float delta)
    {

    }
    public override void Exit()
    {

    }
}
