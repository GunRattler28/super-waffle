using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Movement
    
    public InputAction moveAction;
    public float moveSpeed = 5f;
    private SpriteRenderer spriteRenderer;
    private PhysicsSystem physicsController;
    private float move;

    // Jump

    public InputAction jumpAction;
    public LayerMask ground;
    public float jumpForce = 7.5f;
    public float jumpDecay = 0.75f;
    public float jumpBufferTime = 0.1f;
    private float jumpTimeRemaining;
    private bool grounded;
    private bool jumpRequested;
    private bool jumpReleased;
    private bool jumping;

    // Damage Knockback
    
    public float xRebound = 2f;
    public float yRebound = 4f;
    public float kbTime = 0.1f;
    private float kbCooldown;
    private bool kbActive;
    private float xKb;
    private float yKb;

    // Health

    public int maxHealth = 100;
    public int currentHealth { get; private set;} // Makes currentHealth read only for other scripts so that they can still see the value but can't change it. 'private set' Allows this script to directly change health though

    // Invicibility Frames

    public float iTime = 1f;
    private bool isInvincible = false;
    private float damageCooldown;

    void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
    }

    void OnDisable() {
        moveAction.Disable(); 
        jumpAction.Disable();   
    }

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        physicsController = GetComponent<PhysicsSystem>();
        currentHealth = maxHealth;
    }

    void Update()
    {
        move = moveAction.ReadValue<float>();

        // Finding whether player is on ground

        grounded = physicsController.grounded;

        // Save that player wants to jump until fixed update

        if (jumpAction.WasPressedThisFrame()) {
            jumpRequested = true;
            jumpTimeRemaining = jumpBufferTime;
        }

        // Save that player let go of jump until fixed update

        if (jumpAction.WasReleasedThisFrame()) {
            jumpReleased = true;
        }
        
        // Flip sprite when turning around. JUST visuals.

        if (move > 0) {
            spriteRenderer.flipX = false;
        } else if (move < 0) {
            spriteRenderer.flipX = true;
        }

        // Time iframes

        if (isInvincible) {
            damageCooldown -= Time.deltaTime;
            if (damageCooldown <= 0){
                isInvincible = false;
            }
        }

        // Time kb

        if (kbActive) {
            kbCooldown -= Time.deltaTime;
            if (kbCooldown <= 0){
                kbActive = false;
            }
        }

        // Time jump buffer

        if (jumpRequested) {
            jumpTimeRemaining -= Time.deltaTime;
            if (jumpTimeRemaining <= 0){
                jumpRequested = false;
            }
        }
    }

    void FixedUpdate()
    {
        
        // Variable to track end y offset NOT actually changing ySpeed

        float yMovement = 0;
        float xMovement = move * moveSpeed;

        // Combines user input and knockback to control the player

        if (kbActive) {
            xMovement += xKb;
            yMovement += yKb;
            yKb -= physicsController.gravityStrength * Time.fixedDeltaTime;
        }

        // Caps horizontal speed so that knockback + user input don't make the player move too fast

        xMovement = Mathf.Clamp(xMovement, -moveSpeed, moveSpeed);
        
        // Jump logic

        if (jumpRequested && grounded) {
            physicsController.yForce = jumpForce;
            jumping = true;
            jumpRequested = false;
            jumpTimeRemaining = 0f;
            grounded = false;
        }

        // Slows ascent when player lets go of jump key. Allows variable jump height

        if (jumping)
        {
            if (jumpReleased && physicsController.yForce > 0) {
                physicsController.yForce *= jumpDecay;
                jumpReleased = false;
            }

            if (physicsController.yForce <= 0f)
            {
                jumping = false;
            }

            yMovement += physicsController.yForce;
        }

        if (jumpReleased)
        {
            jumpReleased = false;
        }

        physicsController.MoveObject(new Vector2(xMovement * Time.fixedDeltaTime, yMovement * Time.fixedDeltaTime), jumping || kbActive);
    }

    // Function to change health. Amount to change health by given. 'void' specifies nothing will be returned. 'public' lets other scripts call the function

    public void ChangeHealth(int change, Vector2 damagePosition)
    {
        // Only check invicibility and add kb if taking damage
        
        if (change < 0) {

            if (isInvincible) {
                return;
            }

            isInvincible = true;
            damageCooldown = iTime;

            currentHealth = Mathf.Clamp(currentHealth + change, 0, maxHealth); // Ensures health can't go above maximum health or below zero
            Debug.Log($"{currentHealth} / {maxHealth}");

            // Knockback logic

            xKb = xRebound;
            yKb = yRebound;

            // Bases kb direction on damage position so that kb is always away from the hazard

            if (transform.position.x < damagePosition.x) {
                xKb = -xRebound;
            }

            if (transform.position.y < damagePosition.y) {
                yKb = -yRebound;
            }

            physicsController.MoveObject(new Vector2(xKb, yKb) * Time.fixedDeltaTime, true);
            kbActive = true;
            kbCooldown = kbTime;
        }
    }
}