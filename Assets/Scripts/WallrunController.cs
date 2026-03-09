using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class WallrunController : MonoBehaviour
{
    private CharacterController controller;
    private Vector3 velocity;
    private Vector3 attachedWallNormal;
    private bool wallRunning;

    [Header("Movement")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float jumpHeight = 1.5f;
    [SerializeField] float normalGravity = -9.81f;

    [Header("Wall Running")]
    [SerializeField] float wallRunSpeed = 7f;
    [SerializeField] float wallRunGravity = -2f;
    [SerializeField] float wallRunJumpForce = 5f;
    [SerializeField] float wallCheckDistance = 1.5f;
    [SerializeField] float minWallSlopeAngle = 80f;  // Min angle from Vector3.up (80-100 is good for 'wall')
    [SerializeField] float maxWallSlopeAngle = 100f; // Max angle from Vector3.up (90 is perfectly vertical)
    [SerializeField] LayerMask wallLayer; 
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (wallRunning && Input.GetButtonUp("Jump"))
        {
            HandleWallJump();
        }
        else if (controller.isGrounded && Input.GetButtonDown("Jump"))
        {
            HandleGroundJump();
        }
    }

    void FixedUpdate()
    {
        bool isGrounded = controller.isGrounded;

        // Handle Grounding & Reset WallRun
        if (isGrounded)
        {
            wallRunning = false;
            if (velocity.y < 0)
            {
                velocity.y = -2f; // A small downward force to stick to the ground
            }
        }

        if (!isGrounded)
        {
            CheckForWall();
        }

        // Apply movement based on state
        if (wallRunning)
        {
            HandleWallRunMovement();
        }
        else
        {
            HandleNormalMovement();
            velocity.y += normalGravity * Time.fixedDeltaTime;
        }

        controller.Move(velocity * Time.fixedDeltaTime);

        if (!wallRunning)
        {
            HandleRotation();
        }
    }

    private void CheckForWall()
    {
        // We can only wall-run if we are holding the jump button
        if (!Input.GetButton("Jump"))
        {
            if (wallRunning)
                wallRunning = false;
            return;
        }

        // If jump IS held, we shall march into the checks.
        bool leftWall = Physics.Raycast(transform.position, -transform.right, out RaycastHit leftWallHit, wallCheckDistance, wallLayer);
        bool rightWall = Physics.Raycast(transform.position, transform.right, out RaycastHit rightWallHit, wallCheckDistance, wallLayer);

        Debug.DrawRay(transform.position, -transform.right * wallCheckDistance, Color.magenta);
        Debug.DrawRay(transform.position, transform.right * wallCheckDistance, Color.magenta);

        // Check for walls
        if (leftWall && IsValidWall(leftWallHit.normal))
        {
            wallRunning = true;
            attachedWallNormal = leftWallHit.normal;
        }
        else if (rightWall && IsValidWall(rightWallHit.normal))
        {
            wallRunning = true;
            attachedWallNormal = rightWallHit.normal;
        }
        else
        {
            // If we're holding jump but not next to a wall, stop.
            wallRunning = false;
        }
    }

    private bool IsValidWall(Vector3 normal)
    {
        // Check if the wall's angle is steep enough
        float angle = Vector3.Angle(Vector3.up, normal);
        return angle >= minWallSlopeAngle && angle <= maxWallSlopeAngle;
    }

    private void HandleNormalMovement()
    {
        float z_input = Input.GetAxis("Vertical");
        float x_input = Input.GetAxis("Horizontal");

        // Camera-relative horizontal movement
        Vector3 moveDirection = Camera.main.transform.right * x_input + Camera.main.transform.forward * z_input;
        moveDirection.y = 0; 
        moveDirection.Normalize();

        // Set horizontal velocity
        velocity.x = moveDirection.x * moveSpeed;
        velocity.z = moveDirection.z * moveSpeed;
    }

    private void HandleGroundJump()
    {
        // Set vertical velocity based on the jump height formula
        velocity.y = Mathf.Sqrt(jumpHeight * -2f * normalGravity);
    }

    private void HandleWallRunMovement()
    {
        // Determine the direction to run along the wall
        // We project the player's forward vector onto the wall plane
        Vector3 wallDirection = Vector3.ProjectOnPlane(transform.forward, attachedWallNormal).normalized;

        float vertical_input = Input.GetAxis("Vertical");

        // Set velocity to move along the wall
        velocity.x = wallDirection.x * wallRunSpeed * vertical_input;
        velocity.z = wallDirection.z * wallRunSpeed * vertical_input;

        velocity.y = wallRunGravity;
    }


    //BUG: Wall jump doesn't occur
    private void HandleWallJump()
    {
        Vector3 jumpDirection = (attachedWallNormal + Vector3.up).normalized;

        // Apply the jump force as an instant velocity change (impulse)
        velocity = jumpDirection * wallRunJumpForce;

        wallRunning = false; // Detach from the wall
    }

    private void HandleRotation()
    {
        // Rotate player to face movement direction
        Vector3 lookDirection = new Vector3(velocity.x, 0, velocity.z);

        if (lookDirection != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDirection), 0.15f);
        }
    }
}