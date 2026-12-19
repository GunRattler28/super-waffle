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

        // Find length of hypotenuse created by move vector

        float moveMagnitude = Mathf.Sqrt(moveOffset.x * moveOffset.x + moveOffset.y * moveOffset.y);
        Vector2 colliderCastSize = (Vector2)collider.bounds.size - new Vector2(0.01f, 0.01f);
        RaycastHit2D collisionCheck = Physics2D.BoxCast((Vector2)transform.position, colliderCastSize, 0f, moveOffset, moveMagnitude, collisionLayers);
        Vector2 movement = moveOffset;

        // Slight gap between where collision occured so that object doesn't get stuck on next movement

        if (collisionCheck) {
            // Snap to walls and ground

            float safeDistance = Mathf.Max(0f, collisionCheck.distance - 0.02f);
            movement = moveOffset.normalized * safeDistance;
        }

        rigidBody.MovePosition((Vector2)transform.position + movement);
    }
}