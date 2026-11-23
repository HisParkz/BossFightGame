using System.Collections.Generic;
using UnityEngine;

public class EntityBeamState : EntityState
{
    public EntityBeamState(Entity entity) : base(entity) { }

    private float timer = 0f;
    private bool is_Active_Collider = false;

    private Vector3 oldPos;
    private Vector3 newPos;

    public override void Enter()
    {
        Debug.Log("Beam Enter");

        newPos = oldPos;
        entity.beam_Collider.enabled = false;
        is_Active_Collider = false;
        timer = 0f;
    }

    public override void Tick(float deltaTime)
    {
        float current_TimeScaler = TimeManager.Instance.time_Scaler;

        if(timer < entity.beam_Delay)
        {
            timer += Time.deltaTime;
        }
        else if(timer > entity.beam_Delay && !is_Active_Collider)
        {
            is_Active_Collider = true;
            entity.beam_Collider.enabled = true;
        }

            Debug.Log(entity.target);
        if(entity.target != null && newPos == oldPos)
        {
            newPos = entity.target.position;
            entity.transform.position = newPos;
        }
    }

    public override void Exit()
    {
        entity.beam_Collider.enabled = false;
        is_Active_Collider = false;
        entity.gameObject.SetActive(false);
        Debug.Log("Beam Exit");

        oldPos = newPos;

    }
}