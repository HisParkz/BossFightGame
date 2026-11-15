using UnityEngine;

public abstract class EntityState : MonoBehaviour
{
    protected Entity entity;
    public EntityState(Entity entity)
    {
        this.entity = entity;
    }
    public abstract void Enter();
    public abstract void Tick(float deltaTime);
    public abstract void Exit();
}
