using UnityEngine;

public class PhysicsSystem : MonoBehaviour
{
    // General

    private Rigidbody2D rigidBody;
    private Collider2D collider;

    // Gravity

    public LayerMask ground;
    public float gravityStrength = 3f;
    public float groundedGravity = 2f;
    public float groundCheckHeight = 0.1f;
    public float maxGravity = 10f;
    public float yForce;
    public bool grounded { get; private set; }
    private Vector2 feetPosition;

    // Collisions

    public LayerMask collisionLayers;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        collider = GetComponent<Collider2D>();
    }

    void FixedUpdate()
    {
        // Determine if object is on the ground

        Vector2 boxSize = new Vector2(0.9f * collider.bounds.size.x, groundCheckHeight);
        feetPosition = new Vector2(collider.bounds.center.x, collider.bounds.min.y);
        RaycastHit2D groundCheckRay = Physics2D.BoxCast(feetPosition, boxSize, 0f, Vector2.down, groundCheckHeight, ground);
        if (groundCheckRay) {
            grounded = true;
        } else {
            grounded = false;
        }

        // Keep small gravity when on surface so slopes still work and jumps feel good

        if (grounded && yForce <= 0f) {
            yForce = -groundedGravity;
        } else
        {
            yForce -= gravityStrength * Time.fixedDeltaTime;
        }

        if (yForce < -maxGravity)
        {
            yForce = -maxGravity;
        }
    }

    // Function to move object so that scripts call MoveObject instead of MovePosition. Takes into acccount collisions before moving.

    public void MoveObject(Vector2 moveOffset, bool Jump) {

        if (!Jump)
        {
            moveOffset.y = yForce * Time.fixedDeltaTime;
        }

        Vector2 colliderCastSize = (Vector2)collider.bounds.size - new Vector2(0.01f, 0.01f);
        // Update current position so that y calculations are from new x position        
        Vector2 currentPosition = transform.position;

        // X component of movement

        if (moveOffset.x != 0)
        {
            Vector2 xDirection = Vector2.left;
            if (moveOffset.x > 0)
            {
                xDirection = Vector2.right;
            }
            RaycastHit2D horizontalCollisionCheck = Physics2D.BoxCast(currentPosition, colliderCastSize, 0f, xDirection, Mathf.Abs(moveOffset.x), collisionLayers);
            float safeX = moveOffset.x;

            if (horizontalCollisionCheck) {
                // Snap to walls
                float safeDistance = Mathf.Max(0f, horizontalCollisionCheck.distance - 0.02f);
                safeX = xDirection.x * safeDistance;
            }

            currentPosition.x += safeX;
        }
        
        // Y component of movement

        if (moveOffset.y != 0)
        {
            Vector2 yDirection = Vector2.down;
            if (moveOffset.y > 0)
            {
                yDirection = Vector2.up;
            }
            RaycastHit2D verticalCollisionCheck = Physics2D.BoxCast(currentPosition, colliderCastSize, 0f, yDirection, Mathf.Abs(moveOffset.y), collisionLayers);
            float safeY = moveOffset.y;

            if (verticalCollisionCheck) {
                // Snap to ground
                float safeDistance = Mathf.Max(0f, verticalCollisionCheck.distance - 0.02f);
                safeY = yDirection.y * safeDistance;
            }

            currentPosition.y += safeY;
        }

        rigidBody.MovePosition(currentPosition);
    }
}