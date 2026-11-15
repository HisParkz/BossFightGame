using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class EntityWaveState : EntityState
{
    public EntityWaveState(Entity entity) : base(entity) { }
    public override void Enter()
    {

    }
    public override void Tick(float deltaTime)
    {
        float currentScaler = TimeManager.Instance.time_Scaler;
        if (entity.rb != null)
        {
            Vector3 targetVelocity = entity.direction * entity.moveSpeed * currentScaler;

            entity.rb.linearVelocity = targetVelocity;
        }
    }
    public override void Exit()
    {

    }
}
