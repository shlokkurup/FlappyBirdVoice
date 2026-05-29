using UnityEngine;

public class BirdScript : MonoBehaviour
{
    // === Core Variables ===
    public Rigidbody2D myRigidBody;
    public float flapstrength = 15.0f; // Controls jump power
    public LogicScript logic;
    public bool birdisalive = true;
    public bool gameStarted = false;

    // === Visual Polish ===
    public float rotationSpeed = 30f; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Find the Logic Manager
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
        
        // Game starts paused
        Time.timeScale = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && birdisalive)
        {
            FlapBird();
        }

        // Apply rotation based on vertical velocity
        if (birdisalive && gameStarted)
        {
            // Calculate tilt angle: tilts up (25) when rising, down (-90) when falling fast
            float angle = Mathf.Clamp(myRigidBody.linearVelocity.y * 5f, -90f, 25f);
            
            // Apply the rotation
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
    }
    
    // Public function called by both keyboard and VoiceFlapController
    public void FlapBird()
    {
        if (!birdisalive) return;

        // 1. Start the game on the very first flap
        if (!gameStarted)
        {
            Time.timeScale = 1.5f; // Set game speed faster globally
            gameStarted = true;
        }

        // 2. Perform the jump
        myRigidBody.linearVelocity = Vector2.up * flapstrength;
        
        // Pitch up the rotation immediately on flap
        transform.rotation = Quaternion.Euler(0, 0, 25f); 
    }

    // Collision Logic (unchanged from your original code)
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (birdisalive)
        {
            // Ensure bird stops rotating and points down on death
            transform.rotation = Quaternion.Euler(0, 0, -90f); 
            
            logic.gameover();
            birdisalive = false;
        }
    }
}
