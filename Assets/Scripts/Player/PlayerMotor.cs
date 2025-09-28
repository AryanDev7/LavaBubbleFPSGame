using UnityEngine;
using System.Collections;

public class PlayerMotor : MonoBehaviour
{
    private CharacterController controller;

    [Header("Movement")]
    public float speed = 7f;
    private bool isGrounded;
    public float gravity = -9.8f;
    public float jumpHeight = 1.5f; // base jump height
    private Vector3 playerVelocity; // vertical velocity only
    private Vector2 currentInput;

    [Header("Slide")]
    public bool sliding = false;
    public float slideBoostSpeed = 12f;
    public float slideFriction = 6f;      // higher = faster slowdown
    public float slideBurstDuration = 0.5f;
    public float slideHeight = 1f;
    private float originalHeight;
    private Vector3 slideVelocity;
    private float slideTimer;

    [Header("Momentum")]
    private Vector3 momentumVelocity; // horizontal momentum retained on jump

    void Start()
    {
        controller = GetComponent<CharacterController>();
        originalHeight = controller.height;
    }

    void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing) 
        return;

        isGrounded = controller.isGrounded;

        // Apply gravity
        playerVelocity.y += gravity * Time.deltaTime;
        if (isGrounded && playerVelocity.y < 0)
            playerVelocity.y = -2f;

        // Horizontal movement input
        Vector3 move = transform.TransformDirection(new Vector3(currentInput.x, 0, currentInput.y));

        // Combine movement, slide, momentum
        Vector3 totalMove = move * speed + slideVelocity + momentumVelocity;
        totalMove.y = playerVelocity.y;

        controller.Move(totalMove * Time.deltaTime);

        // Handle sliding
        if (sliding)
        {
            slideTimer += Time.deltaTime;

            // After burst, apply friction
            if (slideTimer > slideBurstDuration)
                slideVelocity = Vector3.Lerp(slideVelocity, Vector3.zero, slideFriction * Time.deltaTime);

            // End slide if velocity too low
            if (slideVelocity.magnitude < speed * 0.5f)
                EndSlide();
        }

        // Decay momentum over time
        momentumVelocity = Vector3.Lerp(momentumVelocity, Vector3.zero, slideFriction * Time.deltaTime);
    }

    // Called by InputManager
    public void ProcessMove(Vector2 input)
    {
        currentInput = input;
    }

    public void Slide()
    {
        if (isGrounded && !sliding)
        {
            sliding = true;
            slideTimer = 0f;

            // Slide in direction player is holding
            Vector3 slideInputDir = new Vector3(currentInput.x, 0, currentInput.y);
            if (slideInputDir.magnitude < 0.1f)
                slideInputDir = transform.forward; // fallback if no input
            slideVelocity = transform.TransformDirection(slideInputDir.normalized) * slideBoostSpeed;

            // Shrink collider
            controller.height = slideHeight;
        }
    }

    private void EndSlide()
    {
        sliding = false;
        slideTimer = 0f;
        slideVelocity = Vector3.zero;

        // Restore collider height
        controller.height = originalHeight;
    }

    public void Jump()
    {
        if (isGrounded)
        {
            // Jump height: 75% normal, 50% if sliding
            float jumpForce = sliding ? Mathf.Sqrt(jumpHeight * 0.5f * 0.75f * -3f * gravity) // sliding jump
                                      : Mathf.Sqrt(jumpHeight * 0.75f * -3f * gravity);      // normal jump

            // Vertical velocity
            playerVelocity.y = jumpForce;

            if (sliding)
            {
                // Preserve horizontal momentum + small extra boost
                momentumVelocity = new Vector3(slideVelocity.x, 0, slideVelocity.z) * 1f; // can tweak 1f multiplier if needed
                momentumVelocity += slideVelocity.normalized * 0.1f; // small boost
                EndSlide(); // end slide on jump
            }
        }
    }
}
