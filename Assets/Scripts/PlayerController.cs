using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{


    Rigidbody2D rb;

    bool isFacingLeft = false;


    public float maxSpeed = 2;

    bool isWalkInputing = false;
    float timeSinceInput = 0;

    //Velocity Curve
    public AnimationCurve walkAcceleration;

    //Jumping variables

    public float apexTime; //The time of the apex of jumpHeight

    public float apexHeight = 3; //The height the player should reach at apexTime

    Coroutine jump;

    public float terminalVelocity;

    public bool canJump = true;
    public float coyoteTime = 1;
    public float coyoteClock = 0;



    public enum FacingDirection
    {
        left, right
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        StartCoroutine(coyoteTimeTimer());
    }

    void Update()
    {

        MovementUpdate();

    }

    private void MovementUpdate()
    {

        //--Horizontal Movement

        //Count the timer up or down depending on weather the player is inputting or not 
        if (isWalkInputing)
        {
            timeSinceInput += Time.deltaTime;
        }
        else
        {
            timeSinceInput -= Time.deltaTime;
        }

        //Update the velocity using my acceleration curve with TimeSinceInput as the independant variable
        if (isFacingLeft)
        {
            rb.linearVelocityX = walkAcceleration.Evaluate(timeSinceInput) * -maxSpeed;

        }
        else
        {
            rb.linearVelocityX = walkAcceleration.Evaluate(timeSinceInput) * maxSpeed;
        }



    }

    #region Walking
    public void walkInput(InputAction.CallbackContext context)
    {


        //Save weather the player is currently inputing
        if (context.started)
        {
            isWalkInputing = true;

            //Also reset the input timer
            timeSinceInput = 0;

        }
        else if (context.canceled)
        {
            isWalkInputing = false;

            //Cap the input timer
            timeSinceInput = 0.2f;
        }


        //Take input direction and store it locally
        Vector2 inputDir = new Vector2(context.ReadValue<Vector2>().x, 0);

        //Determine which direction the player now faces
        if (inputDir.x > 0)
        {
            isFacingLeft = false;
        }
        else if (inputDir.x < 0)
        {
            isFacingLeft = true;
        }

    }

    public bool IsWalking()
    {
        return Mathf.Abs(rb.linearVelocityX) > 0;
    }
    public bool IsGrounded()
    {

        return rb.Cast(Vector2.down, new RaycastHit2D[1], 0.1f) > 0;
    }

    public FacingDirection GetFacingDirection()
    {
        if (isFacingLeft)
        {
            return FacingDirection.left;
        }
        else
        {
            return FacingDirection.right;
        }
    }
    #endregion

    #region Jumping

    public void jumpInput(InputAction.CallbackContext context)
    {

        //If the hero is grounded
        if (canJump)
        {
            coyoteClock = coyoteTime;
            jump = StartCoroutine(JumpTimer(context));
        }

    }

    IEnumerator JumpTimer(InputAction.CallbackContext context)
    {

        //Set gravity to 0
        rb.gravityScale = 6;

        //Start the junp!
        rb.linearVelocityY = 15;

        //Declare the timer
        float jumpTime = 0;

        while (jumpTime <= 0.4)
        {

            //Increase the jump timer
            jumpTime += Time.deltaTime;

            //Wait for a frame
            yield return null;

        }

        //Set falling gravity
        rb.gravityScale = 10;

        while (!IsGrounded())
        {

            //Cap linear velocity
            if (rb.linearVelocityY > terminalVelocity)
            {
                rb.linearVelocityY = terminalVelocity;
            }
            yield return null;
        }

        //Reset gravity
        rb.gravityScale = 1;

    }

    IEnumerator coyoteTimeTimer()
    {

        while (true)
        {

            if (IsGrounded())
            {
                canJump = true;
                coyoteClock = 0;
            }
            else {
                coyoteClock += Time.deltaTime;
            }

            if (coyoteClock >= coyoteTime) {

                canJump = false;

            }

                

            yield return null;
        }

    #endregion
    }
}
