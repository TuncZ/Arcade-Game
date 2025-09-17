using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 1f;
    public float jumpForce = 5f;
    public float climbSpeed = 2f; // Merdivende tırmanma hızı

    private bool moveLeft = false;
    private bool moveRight = false;
    private bool isClimbing = false;  // Merdivende mi?
    private bool climbUp = false;     // Climb butonuna basılı mı?

    private Animator anim;
    private SpriteRenderer sRenderer;
    private Rigidbody2D rb;

    private void Start()
    {
        anim = GetComponent<Animator>();
        sRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Vector3 movement = Vector3.zero;

        // Yatay hareket
        if (moveLeft)
        {
            movement.x = -moveSpeed;
            anim.SetBool("Run", true);
            sRenderer.flipX = true;
        }
        else if (moveRight)
        {
            movement.x = moveSpeed;
            anim.SetBool("Run", true);
            sRenderer.flipX = false;
        }
        else
        {
            anim.SetBool("Run", false);
        }

        // Merdivendeyken yukarı tırmanma
        if (isClimbing && climbUp)
        {
            movement.y = climbSpeed;
            anim.SetBool("Climb", true);
        }
        else
        {
            anim.SetBool("Climb", false);
        }

        transform.Translate(movement * Time.deltaTime);
    }

    // Sol/Sağ butonları
    public void OnLeftButtonDown() => moveLeft = true;
    public void OnLeftButtonUp() => moveLeft = false;
    public void OnRightButtonDown() => moveRight = true;
    public void OnRightButtonUp() => moveRight = false;

    // Zıplama
    public void OnJumpButton()
    {
        if (Mathf.Abs(rb.linearVelocity.y) < 0.01f && !isClimbing)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            anim.SetTrigger("Jump");
           
        }
    }
    private void ResetJump() => anim.SetBool("Jump", false);

    public bool isClimb()
    {
        return isClimbing;
        }
    // Climb butonu
    public void OnClimbButtonDown()
    {
        if (isClimbing)
        {
            climbUp = true;
            anim.SetBool("Climb", true);

        }
    }

    public void OnClimbButtonUp()
    {
        climbUp = false;
        anim.SetBool("Climb", false);
    }

    // Merdivene giriş/çıkış
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("stairs"))
        {
            isClimbing = true;
            rb.gravityScale = 0; // yer çekimi kapat
            rb.linearVelocity = Vector2.zero; // kaymayı engelle
            
        }
        if (collision.gameObject.CompareTag("Level"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);

        }
    
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("stairs"))
        {
            isClimbing = false;
            climbUp = false;
            rb.gravityScale = 2; // normale dön
           
        }

        
    }
}
