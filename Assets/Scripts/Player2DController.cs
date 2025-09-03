using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public AudioClip deathClip; // 죽는 소리 클립
    public AudioClip jumpClip;
    public float jumpForce = 500f; // 점프힙

    private int jumpCount = 0;
    private bool isGrounded = false;
    private bool isDead = false;
    private bool isJumping = false;

    private Rigidbody2D playerRigidbody;
    private Animator animator;
    private AudioSource playerAudio;


    void Start()
    {
        playerRigidbody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();
    }


    void Update()
    {
        if (isDead)
        {
            return; // 플레이어가 죽었으면 더 이상 업데이트하지 않음
        }

        if (Input.GetMouseButtonDown(0) && jumpCount < 2)
        {
            jumpCount++;
            playerRigidbody.linearVelocity = Vector2.zero;
            playerRigidbody.AddForce(new Vector2(0, jumpForce));
            playerAudio.clip = jumpClip;
            playerAudio.Play();
            isJumping = true;
        }
        else if (Input.GetMouseButtonUp(0) && playerRigidbody.linearVelocity.y > 0)
        {
            playerRigidbody.linearVelocity = playerRigidbody.linearVelocity * 0.5f;
        }

        animator.SetBool("Grounded", isGrounded);
        animator.SetBool("Jumping", isJumping);
    }

    private void Die()
    {
        animator.SetTrigger("Die");
        playerAudio.clip = deathClip;
        playerAudio.Play();
        playerRigidbody.linearVelocity = Vector2.zero;
        isDead = true;

        GameManager.instance.OnPlayerDead();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Dead" && !isDead)
        {
            Die();
        }

        else if (other.tag == "Gate" && !isDead)
    {
        // 씬 전환 코드
        UnityEngine.SceneManagement.SceneManager.LoadScene("3DStageScene");
    }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contacts[0].normal.y > 0.5f)
        {
            isGrounded = true;
            jumpCount = 0;
            isJumping = false;
        }

    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }



}