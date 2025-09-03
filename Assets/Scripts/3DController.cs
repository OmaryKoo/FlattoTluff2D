using UnityEngine;
using UnityEngine.SceneManagement;

public class Player3DController : MonoBehaviour
{
    public AudioClip deathClip;
    public AudioClip jumpClip;
    public float jumpForce = 500f;

    private int jumpCount = 0;
    private bool isGrounded = false;
    private bool isDead = false;
    private bool isJumping = false;

    private Rigidbody playerRigidbody;
    private Animator animator;
    private AudioSource playerAudio;

    void Start()
    {
        playerRigidbody = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (isDead) return;

        if (Input.GetMouseButtonDown(0) && jumpCount < 2)
        {
            jumpCount++;
            playerRigidbody.linearVelocity = Vector3.zero;
            playerRigidbody.AddForce(Vector3.up * jumpForce);
            playerAudio.clip = jumpClip;
            playerAudio.Play();
            isJumping = true;
        }
        else if (Input.GetMouseButtonUp(0) && playerRigidbody.linearVelocity.y > 0)
        {
            Vector3 reducedVelocity = playerRigidbody.linearVelocity;
            reducedVelocity.y *= 0.5f;
            playerRigidbody.linearVelocity = reducedVelocity;
        }

        animator.SetBool("Grounded", isGrounded);
        animator.SetBool("Jumping", isJumping);
    }

    private void Die()
    {
        animator.SetTrigger("Die");
        playerAudio.clip = deathClip;
        playerAudio.Play();
        playerRigidbody.linearVelocity = Vector3.zero;
        isDead = true;

        GameManager.instance.OnPlayerDead();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Dead") && !isDead)
        {
            Die();
        }
        else if (other.CompareTag("Gate") && !isDead)
        {
            SceneManager.LoadScene("Stage2DScene");
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // 접촉면이 바닥을 향하는지 확인 (Y축 Normal)
        if (collision.contacts[0].normal.y > 0.5f)
        {
            isGrounded = true;
            jumpCount = 0;
            isJumping = false;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }
}
