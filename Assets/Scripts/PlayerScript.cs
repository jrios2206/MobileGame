using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerScript : MonoBehaviour
{
    //The Rigidbody2D is a component that gives the player physics, and is what we use to move
    public Rigidbody2D rb;
    // audio effects
    public AudioSource audioSource;
    public AudioClip honeySound;
    public AudioClip gameOverSound;
    public AudioSource backgroundMusic;
    //booleans?
    private bool _isGameOver = false;

    //TextMeshPro is a component that draws text on the screen.
    //We use this one to show our score.
    public TextMeshPro scoreText;
    
    //This controls how fast the player moves to the right
    public float speed = 1;

    //Hold-to-rise controls
    public float riseSpeed = 5f;     //How fast the bee goes up while holding
    public float fallSpeed = 4f;     //How fast the bee falls when not holding
    public float acceleration = 20f; //Lower = floatier, higher = snappier
    
    //This is how many points we currently have
    public int score;
    public GameObject hazardSpawner;
    
    void Start()
    {
        //During setup we call UpdateScore to make sure our score text looks correct
        UpdateScore();
    }

    void Update()
    {
        if (_isGameOver)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        bool holding = Input.touchCount > 0 || Input.GetMouseButton(0) 
                                            || Input.GetKey(KeyCode.W) 
                                            || Input.GetKey(KeyCode.Space);

        float targetY = holding ? riseSpeed : -fallSpeed;

        float newY = Mathf.MoveTowards(rb.linearVelocityY, targetY, acceleration * Time.deltaTime);

        rb.linearVelocity = new Vector2(speed, newY);
 
    }

    //This gets called whenever you bump into another object, like a wall or coin.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isGameOver)
        {
            return;
        }
        //If the thing you bumped into has the Hazard tag, you lose
        if (other.gameObject.CompareTag("Hazard"))
        {
            _isGameOver = true;
            audioSource.PlayOneShot(gameOverSound);
            backgroundMusic.Stop();
            Invoke("Die", 1f);
        }
        
        //Check if the thing you bumped into is a coin (honey)
        CoinScript coin = other.gameObject.GetComponent<CoinScript>();
        if (coin != null)
        {
            //Tell the coin it got collected
            coin.GetBumped();
            //Add a point and update the score text
            score++;
            audioSource.PlayOneShot(honeySound);
            UpdateScore();

            //wasp gets faster every time the player get 10 honey
            if (score % 10 == 0)
            { 
                SpawnerScript spawnerScript = hazardSpawner.GetComponent<SpawnerScript>();
                spawnerScript.speedMultiplier += .5f;
                Debug.Log("Speed Increased");
            }
        }
    }
    
    //Updates the score text on screen
    public void UpdateScore()
    {
        scoreText.text = "Score: " + score;
    }

    //The player dies and the game goes to the Game Over screen
    public void Die()
    {
        PlayerPrefs.SetInt("Score", score);
        SceneManager.LoadScene("Game Over");
    }
}