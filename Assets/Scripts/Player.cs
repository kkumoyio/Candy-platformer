using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public ScoreBoard scoreBoard;
    public TextMeshProUGUI scoreText;
    public float speed = 5f;
    public float jumpForce = 10f;
    public int score = 0;

    [Header("Audio effects")]
    public AudioClip jumpSound;
    public AudioClip coinSound;
    public AudioClip walkSound;

    private AudioSource audioSource;
    private Rigidbody2D rb;
    private Animator animator;
    private bool isGrounded = false;
    private Vector2 direction;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        direction = new Vector2(horizontal, 0f);
        rb.velocity = new Vector2(direction.x * speed, rb.velocity.y);

        
        if (horizontal != 0)
        {
            transform.localScale = new Vector3(Mathf.Sign(horizontal), 1, 1);

            if (isGrounded && walkSound != null && !audioSource.isPlaying)
                audioSource.PlayOneShot(walkSound);
        }
        
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
            animator.SetTrigger("Jump");

            if (jumpSound != null)
                audioSource.PlayOneShot(jumpSound);
        }

 
        animator.SetFloat("Speed", Mathf.Abs(horizontal));
        animator.SetBool("IsGrounded", isGrounded);
        
        if (transform.position.y < -6f)
        {
            
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            if (coinSound != null)
                audioSource.PlayOneShot(coinSound);
            Destroy(other.gameObject);
            score++;
            scoreText.text = "" + score;

            
        }

        else if (other.CompareTag("Finish"))
        {
            Destroy(gameObject);
            scoreBoard.ShowScore(score);
        }
    }
}