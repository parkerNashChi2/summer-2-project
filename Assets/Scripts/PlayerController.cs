using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public GameObject gameOverMenu;
    public float forwardSpeed = 5f;
    private Rigidbody rb;
    public float jumpForce = 5f;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
  public float laneOffset = 4f; // Distance between lanes
    private int currentLane = 1; // 0 = left, 1 = center, 2 = right
    private int numLanes = 3;
    public float laneChangeSpeed = 10f;
    private float startZ;
    public float score = 0f;
    public TMP_Text scoreText;
    private float speedBoostTimer = 0f;
    private float originalSpeed;
    void Start()
    {
        gameOverMenu.SetActive(false);
        rb = GetComponent<Rigidbody>();
                startZ = transform.position.z;
    }

    void Update() 
    {
     // Keyboard input for lane change (can be replaced with touch/swipe)
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
            ChangeLane(-1);
        if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
            ChangeLane(1);

        // Smoothly move to target lane position
        Vector3 pos = transform.position;
        float targetX = (currentLane - 1) * laneOffset;
        pos.x = Mathf.Lerp(pos.x, targetX, laneChangeSpeed * Time.deltaTime);
        transform.position = pos;
        score = transform.position.z - startZ;
        if (scoreText != null)
            scoreText.text = ((int)score).ToString("D6");
                    Debug.Log($"Score: {score}"); 
                        if (speedBoostTimer > 0f)
    {
        speedBoostTimer -= Time.deltaTime;
        if (speedBoostTimer <= 0f)
        {
            forwardSpeed = originalSpeed;
        }
    }
    }
    void FixedUpdate()
    {
        float yVelocity = rb.linearVelocity.y; // preserve gravity
        float xVelocity = 0f;
        float zVelocity = forwardSpeed; // always move forward

        rb.linearVelocity = new Vector3(xVelocity, yVelocity, zVelocity);
    }
  void ChangeLane(int direction)
    {
        currentLane = Mathf.Clamp(currentLane + direction, 0, numLanes - 1);
    }
            
    void OnJump()
    {
        if (IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
    
bool IsGrounded()
{
    Collider col = GetComponent<Collider>();
    float rayLength = 0.1f; // Small fudge factor
    Vector3 origin = new Vector3(transform.position.x, col.bounds.min.y + 0.01f, transform.position.z);

    // Raycast straight down from just below the collider's lowest point
    bool grounded = Physics.Raycast(origin, Vector3.down, rayLength, groundLayer, QueryTriggerInteraction.Ignore);

    Debug.DrawRay(origin, Vector3.down * rayLength, grounded ? Color.green : Color.red, 0.1f);
    Debug.Log($"IsGrounded: {grounded} at position {origin}");
    return grounded;
}
    // this function is run whenever the player 
    // (or whatever object this script is attached to)
    // touches something with a Collider that has "Is Trigger" checked
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SpeedPowerup"))
        {
            // Simple speed boost: +5 for 5 seconds

            // next line: remember original speed, store it in originalSpeed
            originalSpeed = forwardSpeed;
            // add 5 to the player's actual moving speed
            forwardSpeed += 5f;
            // sets the speed boost timer to 5
            speedBoostTimer = 5f;
            // destroys the powerup 
            Destroy(other.gameObject);
        }
        if(other.CompareTag("Obstacle"))
        {
            gameOverMenu.SetActive(true);
            Destroy(this.gameObject);
        }
    }
}