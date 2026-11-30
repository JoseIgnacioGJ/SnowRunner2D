using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Player Movement Settings")]
    [SerializeField] private float boostMultiplier = 30f; // Multiplier for the boost speed
    [SerializeField] private float baseSpeed = 15f; // Multiplier for the boost speed
    [SerializeField] private float jumpForce = 12.5f;

    [Header("Score Manager")]
    [SerializeField] private ScoreManager scoreManager; // Reference to the ScoreManager script

    [Header("Pause Menu")]
    [SerializeField] private GameObject pauseMenuPanel;

    Rigidbody2D rb;
    SurfaceEffector2D surfaceEffector2D;

    InputAction moveAction;
    InputAction jumpAction;
    bool isGrounded = false;
    Vector2 moveValue;
    int flipCount;
    float totalRotation;
    float previousRotation;

    int score = 0;
    int pointsMultiplier = 100;
    float maxTorque = 500f;

    private bool isPaused = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f; // Ensure the game starts unpaused

        // Active the selected character sprite
        int selectedCharacter = PlayerPrefs.GetInt("SelectedCharacter", 0);
        transform.GetChild(0).GetChild(selectedCharacter).gameObject.SetActive(true);

        // Get the move action from Input System
        moveAction = InputSystem.actions.FindAction("Move");

        jumpAction = InputSystem.actions.FindAction("Jump");

        // Get the Rigidbody2D component
        rb = GetComponent<Rigidbody2D>();
        surfaceEffector2D = FindAnyObjectByType<SurfaceEffector2D>();
    }

    // Update is called once per frame
    void Update()
    {
        // Check if the 'P' key is pressed
        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
        {
            TogglePause();
        }

        RotatePlayer();
        BoostPlayer();
        CalculateFlips();
        Jump();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Floor"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Floor"))
        {
            isGrounded = false;
        }
    }

    private void TogglePause()
    {
        isPaused = !isPaused;

        pauseMenuPanel.SetActive(isPaused);

        Time.timeScale = isPaused ? 0f : 1f;
    }

    private void RotatePlayer()
    {
        // Read the value of the Move action and store it moveValue
        moveValue = moveAction.ReadValue<Vector2>();
        // Debug.Log("Move Value: " + moveValue);

        if (moveValue.x > 0)
        {
            rb.AddTorque(-2f); // Apply torque to rotate the player clockwise
            if (rb.angularVelocity < -maxTorque)
            {
                rb.angularVelocity = -maxTorque; // Limit the maxium clockwise rotation
            }
        }
        else if (moveValue.x < 0)
        {
            rb.AddTorque(2f); // Apply torque to rotate the player counterclockwise
            if (rb.angularVelocity > maxTorque)
            {
                rb.angularVelocity = maxTorque; // Limit the maxium counterclockwise rotation
            }
        }
    }

    private void BoostPlayer()
    {
        // If the player is moving (up), increase the speed of the SurfaceEffector2D
        if (moveValue.y > 0)
        {
            surfaceEffector2D.speed = boostMultiplier; // Increase speed when moving forward
        }
        else
        {
            surfaceEffector2D.speed = baseSpeed; // Reset speed when not moving forward
        }
    }

    private void CalculateFlips()
    {
        float currentRotation = transform.rotation.eulerAngles.z; // Get the current rotation around the Z-axis
        totalRotation += Mathf.DeltaAngle(previousRotation, currentRotation); // Calculate the change in rotation since the last frame
        if (Mathf.Abs(totalRotation) >= 340f)
        {
            flipCount++;
            totalRotation = 0f;
            // Debug.Log("Flips: " + flipCount);

            score = flipCount * pointsMultiplier;
            scoreManager.UpdateScore(score); // Update the score based on flips
        }
        previousRotation = currentRotation;
    }

    private void Jump()
    {
        if (isPaused || !isGrounded) return;

        bool jumpPressed = jumpAction != null ? jumpAction.WasPressedThisFrame() : Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;

        if (jumpPressed)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
        }

    }

    public void setPoints(int pointsMultiplier)
    {
        this.pointsMultiplier = pointsMultiplier;
    }

    public int getScore()
    {
        return score;
    }
}
