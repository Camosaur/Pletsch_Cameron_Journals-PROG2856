using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Debug.DrawRay(transform.position, Vector3.down * 1f, Color.red);

    public enum FacingDirection
    {
        left, right
    }

    [Header("References")]
    public Rigidbody2D body2D;

    [Header("Horizontal")]
    public float maxSpeed = 5f;
    public float accelerationTime = 0.25f;
    public float decelerationTime = 0.15f;

    [Header("Vertical")]
    public float apexHeight = 3f;
    public float apexTime = 0.5f;

    [Header("Ground Checking")]
    public Vector2 groundCheckOffset = new(0f, -0.65f);
    public Vector2 groundCheckSize = new(0.5f, 0.1f);
    public LayerMask groundCheckMask;

    private float acceleration;
    private float deceleration;

    private float gravity;
    private float jumpVelocity;
    private float terminalVelocity;

    private Vector2 velocity;

    private bool isGrounded = false;
    private bool isJumping = false;

    private FacingDirection facingDirection = FacingDirection.right;

    private Keyboard keyboard;


    //Float feature
    public bool isFloating = false;
    public bool isInWind = false;

    public LayerMask windCheckMask;
    private float floatGravMod = 1;
    public float floatingGravityMod = 0.1f;

    private float floatSMod = 1;
    public float floatingSpeedMod = 1.5f;

    //Dash Feature
    public bool isDashing = false;
    public Coroutine dashCoroutine = null;

    void Start()
    {
        body2D.gravityScale = 0;

        acceleration = maxSpeed / accelerationTime;
        deceleration = maxSpeed / decelerationTime;

        gravity = -2 * apexHeight / Mathf.Pow(apexTime, 2);
        jumpVelocity = 2 * apexHeight / apexTime;
        terminalVelocity = gravity;

        keyboard = Keyboard.current;
    }

    void Update()
    {
        CheckForGround();
        CheckForWind();

        Vector2 playerInput = new();

        if (keyboard.aKey.isPressed)
        {
            playerInput.x += -1;
            facingDirection = FacingDirection.left;
        }

        if (keyboard.dKey.isPressed)
        {
            playerInput.x += 1;
            facingDirection = FacingDirection.right;
        }

        if (keyboard.spaceKey.wasPressedThisFrame && isGrounded)
        {
            isJumping = true;
        }

        //Dash
        if (keyboard.sKey.wasPressedThisFrame && dashCoroutine == null)
        {
            if (facingDirection == FacingDirection.right)
            {
                dashCoroutine = StartCoroutine(dash(15, 0.2f));
            }
            else if (facingDirection == FacingDirection.left)
            {
                dashCoroutine = StartCoroutine(dash(-15, 0.2f));
            }
        }


        //Float
        if (keyboard.spaceKey.isPressed && !isGrounded)
        {
            floatGravMod = floatingGravityMod;
            floatSMod = floatingSpeedMod;
            isFloating = true;
        }
        else {
            floatGravMod = 1;
            floatSMod = 1;
            isFloating = false;
        }

        if (keyboard.sKey.isPressed) {
            floatSMod = 2;
        }

        MovementUpdate(playerInput);
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        if (isDashing) {
            return;
        }

        if (playerInput.x != 0)
        {
            velocity.x += acceleration * playerInput.x * Time.deltaTime;
            velocity.x = Mathf.Clamp(velocity.x, -maxSpeed * floatSMod, maxSpeed * floatSMod);
        }
        else
        {
            velocity.x = Mathf.MoveTowards(velocity.x, 0, deceleration * Time.deltaTime);
            
        }

    }

    private void FixedUpdate()
    {
        if (!isGrounded)
        {
            //Wind
            if (isFloating && isInWind) 
            {

                velocity.y += gravity/2 * Time.fixedDeltaTime *-1;

            }
            else
            {
                velocity.y += gravity * Time.fixedDeltaTime;
            }

            velocity.y = Mathf.Clamp(velocity.y, terminalVelocity * floatGravMod, terminalVelocity* -1);

        }
        else
        {
            velocity.y = 0;
        }

        if (isJumping)
        {
            velocity.y = jumpVelocity;
            isJumping = false;
        }


        body2D.linearVelocity = velocity;
    }

    private void CheckForGround()
    {
        isGrounded = Physics2D.OverlapBox(
            transform.position + (Vector3)groundCheckOffset,
            groundCheckSize,
            0,
            groundCheckMask);
    }

    private void CheckForWind()
    {
        isInWind = Physics2D.OverlapBox(
            transform.position + (Vector3)groundCheckOffset,
            groundCheckSize,
            0,
            windCheckMask);
    }

    public bool IsWalking()
    {
        return velocity.x != 0;
    }

    public bool IsGrounded()
    {
        return isGrounded;
    }

    public FacingDirection GetFacingDirection()
    {
        return facingDirection;
    }

    public void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position + (Vector3)groundCheckOffset, groundCheckSize);
    }

    IEnumerator dash(int xVelocity, float time) {

        isDashing = true;
        velocity.x = xVelocity;

        yield return new WaitForSeconds(time);
        

        isDashing = false;

        yield return new WaitForSeconds(0.4f);
        dashCoroutine = null;

    }
}
