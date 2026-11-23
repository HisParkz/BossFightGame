using SmallHedge.SoundManager;
using System.Collections;
using UnityEngine;
public enum MovementState
{
    Idle,
    Forward,
    Backward,
    Left,
    Right
}

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement State")]
    public MovementState currentMovementState;
    public FactionType faction;
    private CharacterController controller;
    private Camera mainCamera;

    [Header("Movement Settings")]
    public float moveSpeed = 10f;
    public float rotationSpeed = 15f;

    [Header("Jumpping")]
    public KeyCode jump_Key = KeyCode.Space;
    public float jumpForce = 3.5f;

    [Header("Gravity")]
    public float gravity = -9.81f; //In game Set as -50
    private Vector3 playerVelocity;


    [Header("Target")]
    public KeyCode lock_Key = KeyCode.Q;
    public Transform target;
    private bool is_LockTarget;

    [Header("Dash Settings")]
    public KeyCode dash_Key = KeyCode.LeftShift;
    public float dashSpeed = 25f;                
    public float dashDuration = 0.2f;           
    public float dashCooldown = 1.0f;           
    private bool isDashing = false;
    private float dashCooldownTimer = 0f;
    private Vector3 dashDirection;

    [Header("Knockback Settings")]
    public bool can_Knockback;
    public float knockbackDamping = 8f;
    public float knockBackForce = 500f;
    public float knockUpForce = 10f;
    private Vector3 impactVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (dashCooldownTimer > 0)
        {
            dashCooldownTimer -= Time.deltaTime;
        }
        MovementHandler();
        LockTarget();
    }
    private void MovementHandler()
    {
        if (isDashing) return;
        Move();
        if (Input.GetKeyDown(jump_Key) && controller.isGrounded)
        {
            Jump();
        }
        if (Input.GetKeyDown(lock_Key))
        {
            is_LockTarget = !is_LockTarget;
        }

        if (Input.GetKeyDown(dash_Key) && dashCooldownTimer <= 0)
        {
            StartCoroutine(DashRoutine());
        }
    }
    private void Move()
    {
        if (controller.isGrounded && playerVelocity.y < 0)
        {
            playerVelocity.y = -2f;
        }

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 inputDirection = new Vector3(horizontal, 0f, vertical).normalized;

        if (inputDirection.magnitude >= 0.1f)
        {
            Vector3 camForward = mainCamera.transform.forward;
            Vector3 camRight = mainCamera.transform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            Vector3 moveDirection = (camForward * inputDirection.z) + (camRight * inputDirection.x);
            UpdateMovementState(moveDirection);

            if (!is_LockTarget)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime * TimeManager.Instance.time_Scaler);
            }
            
            controller.Move(moveDirection * moveSpeed * Time.deltaTime * TimeManager.Instance.time_Scaler);
        }
        else
        {
            currentMovementState = MovementState.Idle;
        }

            playerVelocity.y += gravity * Time.deltaTime * TimeManager.Instance.time_Scaler;
        controller.Move(playerVelocity * Time.deltaTime * TimeManager.Instance.time_Scaler);

        if (impactVelocity.sqrMagnitude > 0.01f && can_Knockback)
        {
            //controller.Move(impactVelocity * Time.deltaTime * TimeManager.Instance.time_Scaler);
            //impactVelocity = Vector3.Lerp(impactVelocity, Vector3.zero, knockbackDamping * TimeManager.Instance.time_Scaler);
        }
        else
        {
            impactVelocity = Vector3.zero;
        }
    }
    private void Jump()
    {
        playerVelocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
    }

    private IEnumerator DashRoutine()
    {
        SoundManager.PlaySound(SoundType.Dash, SoundManager.instance.GetSource());
        isDashing = true;
        dashCooldownTimer = dashCooldown;

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 inputDir = new Vector3(horizontal, 0f, vertical).normalized; // Dash Direction

        if (inputDir.magnitude >= 0.1f)
        {
            Vector3 camF = mainCamera.transform.forward;
            Vector3 camR = mainCamera.transform.right;
            camF.y = 0f; camR.y = 0f;
            dashDirection = (camF * inputDir.z + camR * inputDir.x).normalized;
        }
        else // If not Move Then Dash Forward
        {
            dashDirection = transform.forward;
        }

        float startTime = Time.time;

        while (Time.time < startTime + dashDuration) // while Dashing
        {
            controller.Move(dashDirection * dashSpeed * Time.deltaTime * TimeManager.Instance.time_Scaler);

            playerVelocity.y = gravity * 0.2f * Time.deltaTime;
            controller.Move(playerVelocity * Time.deltaTime);

            yield return null; 
        }

        isDashing = false;
    }

    public void ApplyKnockback(Vector3 direction, float force, float upwardLift = 0f)
    {
        if(!can_Knockback) { return; }
        direction.y = 0f;
        direction.Normalize();

        impactVelocity += direction * force;

        if (upwardLift > 0f)
        {
            playerVelocity.y = upwardLift;
        }
    }

    private void LockTarget()
    {
        if (!is_LockTarget || target == null) { return; }
        Vector3 targetDirection = target.position - transform.position;
        targetDirection.y = 0f;

        if (targetDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 15f * Time.deltaTime);
        }
    }

    private void UpdateMovementState(Vector3 moveDirection)
    {
        if (moveDirection.magnitude < 0.1f)
        {
            currentMovementState = MovementState.Idle;
            return;
        }

        Vector3 localDir = transform.InverseTransformDirection(moveDirection);

        if (Mathf.Abs(localDir.z) > Mathf.Abs(localDir.x))
        {
            if (localDir.z > 0)
                currentMovementState = MovementState.Forward;
            else
                currentMovementState = MovementState.Backward;
        }
        else
        {
            if (localDir.x > 0)
                currentMovementState = MovementState.Right;
            else
                currentMovementState = MovementState.Left;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        Entity entity = collision.gameObject.GetComponent<Entity>();
        if (entity == null) { return; }

        if (entity.faction != faction && can_Knockback)
        {
            //ApplyKnockback(Vector3.back, knockBackForce, knockUpForce);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Entity entity = other.gameObject.GetComponent<Entity>();
        if (entity == null) { return; }

        if (entity.faction != faction && can_Knockback)
        {
            //ApplyKnockback(Vector3.back, knockBackForce, knockUpForce);
        }
    }
}
