using System.Collections;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float jumpForce = 10f;
    public AudioClip backgroundMusic;
    public AudioClip deathSound;

    private Rigidbody2D rb;
    private AudioSource playAudio;
    private BoxCollider2D boxCollider;
    private float wallCheckDistance;

    protected bool isInput;
    protected bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playAudio = GetComponent<AudioSource>();
        boxCollider = GetComponent<BoxCollider2D>();

        playAudio.clip = backgroundMusic;
        playAudio.Play();

        wallCheckDistance = boxCollider.size.x/2 + 0.15f;
    }

    void Update()
    {
        //Debug.Log(GameManager.instance.isGameover);

        HandleInput();
    }

    void FixedUpdate()
    {
        HandleMovement();
        DetectWall();
    }

    void HandleInput()
    {
        isInput = Input.GetKey(KeyCode.UpArrow);
    }

    void HandleMovement()
    {
        if(GameManager.instance.isGameover) return;

        if(isInput && isGrounded)
        {
            isGrounded = false;
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    public bool IsInput
    {
        get {return isInput;}
    }
    public bool IsGrounded
    {
        get {return isGrounded;}
    }

    void DetectWall()
    {
        Debug.DrawRay(transform.position, Vector2.right * wallCheckDistance, Color.red);

        RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, Vector2.right, wallCheckDistance);

        foreach (RaycastHit2D hit in hits)
        {
            if(hit.collider.CompareTag("Structure") && !GameManager.instance.isGameover)
            {
                DeathSound();
                GameManager.instance.isGameover = true;
                break;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Structure"))
        {
            isGrounded = true;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(GameManager.instance.isGameover) return;

        if(collision.gameObject.CompareTag("Obstacle"))
        {
            DeathSound();
            GameManager.instance.isGameover = true;
        }
    }

    void DeathSound()
    {
        playAudio.clip = deathSound;
        playAudio.Play();
    }
}
