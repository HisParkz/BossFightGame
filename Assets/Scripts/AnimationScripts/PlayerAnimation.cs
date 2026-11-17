using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    public PlayerMovement playerMovement;
    public Animator animator;
    public float crossFadeTime = 0.1f;

    private MovementState lastState;

    void Update()
    {
        if (playerMovement == null || animator == null) return;

        MovementState currentState = playerMovement.currentMovementState;

        if (currentState != lastState)
        {
            lastState = currentState;
            PlayStateAnimation(currentState);
        }
    }

    void PlayStateAnimation(MovementState state)
    {
        switch (state)
        {
            case MovementState.Idle:
                animator.CrossFade("Idle", crossFadeTime);
                break;
            case MovementState.Forward:
                animator.CrossFade("Walk_Forward", crossFadeTime);
                break;
            case MovementState.Backward:
                animator.CrossFade("Walk_Backward", crossFadeTime);
                break;
            case MovementState.Left:
                animator.CrossFade("Walk_Left", crossFadeTime);
                break;
            case MovementState.Right:
                animator.CrossFade("Walk_Right", crossFadeTime);
                break;
        }
    }
}