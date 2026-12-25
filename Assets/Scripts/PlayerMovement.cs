using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpSpeed = 10f;
    [SerializeField] private float dashSpeed = 16f;
    [SerializeField, Min(0.01f)] private float dashDuration = 0.15f;

    private readonly GroundedState grounded = new GroundedState();
    private readonly AirborneState airborne = new AirborneState();
    private readonly DashingState dashing = new DashingState();
    private PlayerState state;
    private Rigidbody2D body;

    private float moveInput;
    private float facingDirection = 1f;
    private float dashDirection;
    private float dashTimeLeft;
    private float savedGravity;
    private bool jumpPressed;
    private bool dashPressed;
    private bool canDash = true;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        state = airborne;
    }

    public void OnMove(InputValue value)
    {
        object input = value.Get();
        if (input is Vector2 direction)
        {
            moveInput = direction.x;
        }
        else if (input is float axis)
        {
            moveInput = axis;
        }
        else
        {
            moveInput = 0f;
        }

        if (moveInput != 0f)
        {
            facingDirection = Mathf.Sign(moveInput);
        }
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            jumpPressed = true;
        }
    }

    public void OnDash(InputValue value)
    {
        if (value.isPressed)
        {
            dashPressed = true;
        }
    }

    public void OnSprint(InputValue value)
    {
        OnDash(value);
    }

    private void FixedUpdate()
    {
        if (state == dashing && dashTimeLeft <= 0f)
        {
            EndDash();
        }

        if (state != dashing)
        {
            // Landing gives the player another dash.
            if (IsGrounded())
            {
                state = grounded;
                canDash = true;
            }
            else
            {
                state = airborne;
            }

            if (dashPressed && canDash)
            {
                StartDash();
            }
        }

        body.linearVelocity = state.GetVelocity(this);
        jumpPressed = false;
        dashPressed = false;
    }

    private bool IsGrounded()
    {
        // Only count surfaces supporting the player from below.
        ContactFilter2D floor = new ContactFilter2D();
        floor.SetNormalAngle(45f, 135f);
        return body.IsTouching(floor);
    }

    private void StartDash()
    {
        state = dashing;
        canDash = false;
        dashDirection = facingDirection;
        dashTimeLeft = dashDuration;
        savedGravity = body.gravityScale;
        body.gravityScale = 0f;
    }

    private void EndDash()
    {
        body.gravityScale = savedGravity;
        state = airborne;
    }

    public void ResetRun()
    {
        state = airborne;
        canDash = true;
        facingDirection = 1f;
        moveInput = 0f;
        jumpPressed = false;
        dashPressed = false;
    }

    private void OnDisable()
    {
        if (state == dashing)
        {
            EndDash();
        }

        moveInput = 0f;
        jumpPressed = false;
        dashPressed = false;
    }

    // Each state decides how fast the player moves for one physics step.
    private abstract class PlayerState
    {
        public abstract Vector2 GetVelocity(PlayerMovement player);
    }

    private sealed class GroundedState : PlayerState
    {
        public override Vector2 GetVelocity(PlayerMovement player)
        {
            float x = player.moveInput * player.moveSpeed;
            float y = player.body.linearVelocity.y;
            if (player.jumpPressed)
            {
                y = player.jumpSpeed;
            }

            return new Vector2(x, y);
        }
    }

    private sealed class AirborneState : PlayerState
    {
        public override Vector2 GetVelocity(PlayerMovement player)
        {
            float x = player.moveInput * player.moveSpeed;
            return new Vector2(x, player.body.linearVelocity.y);
        }
    }

    private sealed class DashingState : PlayerState
    {
        public override Vector2 GetVelocity(PlayerMovement player)
        {
            player.dashTimeLeft -= Time.fixedDeltaTime;
            return new Vector2(player.dashDirection * player.dashSpeed, 0f);
        }
    }
}
