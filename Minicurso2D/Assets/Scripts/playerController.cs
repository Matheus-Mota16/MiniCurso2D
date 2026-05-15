using UnityEngine;

public class playerController : MonoBehaviour
{
    private Rigidbody2D playerRb;

    public float speed;
    public float jumpForce;
    public bool isLookleft;

    private Animator playerAnimator;

    public Transform groundCheck;

    private bool isGrounded;



    void Start()
    {
        playerRb = GetComponent<Rigidbody2D>();

        playerAnimator = GetComponent<Animator>();
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");

        if (h > 0 && isLookleft == true)
        {
            Flip(); 
        }
        else if (h < 0 && isLookleft == false)
        {
            Flip();
        }

        float speedY = playerRb.linearVelocity.y;

        if (Input.GetButtonDown("Jump") && isGrounded == true)
        {
            playerRb.AddForce(new Vector2(0f, jumpForce));
        }

        playerRb.linearVelocity = new Vector2(h * speed, speedY);

        playerAnimator.SetInteger("h", (int)h);
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.02f);
    }

    void Flip()
    {
        isLookleft = !isLookleft;
        float x = transform.localScale.x * -1; //inverte o sinal do scale x
        transform.localScale = new Vector3(x, transform.localScale.y, transform.localScale.z);
    }
         

}
