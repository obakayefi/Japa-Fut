using UnityEngine;
using TMPro;
using UnityEngine.UIElements;


public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;
    private Animator playerAnim;
    private BoxCollider playerCollider;
    private AudioSource playerAudio;
    private MoveLeft _moveLeftScript;
    public AudioClip jumpSound;
    public AudioClip crashSound;
    public ParticleSystem explosionParticle;
    public ParticleSystem dirtParticle;


    [Header("Slide Settings")] 
    public float slideDuration = 1.2f;
    public float slideColliderHeight = 0.8f;
    public Vector3 slideColliderCenterOffset = new Vector3(0, 0.4f, 0);

    [Header("Dash Settings")] 
    public bool isDashing = false;
    public int normalSpeed = 2;
    public int dashSpeed = 4;
    

    [Header("Jump Settings")] 
    public float jumpForce = 50;
    public float gravityModifier = 1.5f;
    public LayerMask groundLayer;
    public float groundCheckDistance = 0.2f;

    [Header("State Flags")] public bool isOnGround = true;
    public bool gameOver = false;

    public int score = 0;
    public float scoreRate = 10f;

    // collider backup
    private Vector3 originalColliderSize;
    private Vector3 originalColliderCenter;
    public static event System.Action<bool> OnDashStateChanged;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerAudio = GetComponent<AudioSource>();
        playerCollider = GetComponent<BoxCollider>();
        _moveLeftScript = GetComponent<MoveLeft>();

        playerRb = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();


        playerRb.freezeRotation = true;

        // initialize collider backups
        originalColliderCenter = playerCollider.center;
        originalColliderSize = playerCollider.size;
        Physics.gravity = new Vector3(0, -9.81f * gravityModifier, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            Slide();
        }

        // if (Input.GetKey(KeyCode.D))
        // {
        //     Dash();
        // }

        //if (!gameOver)
        //{
        // scoreLabel.text = GameManager.Instance.currentScore + "m";
        //Debug.Log("Score is :" + score);
        // _hudController.UpdateScoreText();   
        // HudController.Instance.UpdateScoreText();
        //}
    }

    public void Jump()
    {
        if (gameOver || !isOnGround) return;

        // Debug.Log($"Current score {GameManager.Instance.currentScore}");

        playerRb.AddForce(Vector3.up * 10 * jumpForce, ForceMode.Impulse);
        playerAnim.SetTrigger("Jump_trig");
        playerAudio.PlayOneShot(jumpSound, 1.0f);
        isOnGround = false;
        dirtParticle.Pause();
    }

    public void Dash()
    {
        if (gameOver || !isOnGround) return;

        if (Input.GetKey(KeyCode.A))
        {
            playerAnim.SetFloat("Speed_f", 4);
        }
        else
        {
            playerAnim.SetFloat("Speed_f", 2);
        }
    }

    private void StartDash()
    {
        if (isDashing) return;
        isDashing = true;
        playerAnim.SetFloat("Speed_f", dashSpeed);
        OnDashStateChanged?.Invoke(true);
    }

    private void StopDash()
    {
        if (!isDashing) return;
        isDashing = false;
        OnDashStateChanged?.Invoke(false);
    }

    public void Slide()
    {
        if (gameOver || !isOnGround) return;

        Debug.Log("Sliding from PController");
        playerAnim.SetTrigger("Slide_trig");
        dirtParticle.Pause();

        // return;

        // shrink collider height and lower center
        Vector3 newSize = playerCollider.size;
        newSize.y *= 0.5f;
        playerCollider.size = newSize;

        Vector3 newCenter = playerCollider.center;
        newCenter.y -= 0.25f;
        playerCollider.center = newCenter;

        // restore collider after slide
        Invoke(nameof(RestoreCollider), slideDuration);
    }

    void RestoreCollider()
    {
        playerCollider.size = originalColliderSize;
        playerCollider.center = originalColliderCenter;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
            Debug.Log("Landed!");
            dirtParticle.Play();
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            playerAnim.SetBool("Death_b", true);
            playerAudio.PlayOneShot(crashSound, 1.0f);
            playerAnim.SetInteger("DeathType_int", 1);
            explosionParticle.Play();
            dirtParticle.Pause();
            GameManager.Instance.TriggerGameOver();
        }
    }
}