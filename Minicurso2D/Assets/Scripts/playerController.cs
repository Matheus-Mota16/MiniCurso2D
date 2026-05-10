using UnityEngine;

public class playerController : MonoBehaviour
{
    private Rigidbody2D playerRb;

    public float speed;
    public float jumpForce;

    public bool isLookleft;

    void Start()
    {
        playerRb = GetComponent<Rigidbody2D>();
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

        if (Input.GetButtonDown("Jump"))
        {
            playerRb.AddForce(new Vector2(0f, jumpForce));
        }

        playerRb.linearVelocity = new Vector2(h * speed, speedY);
    }

    void Flip()
    {
        isLookleft = !isLookleft;
        float x = transform.localScale.x * -1; //inverte o sinal do scale x
        transform.localScale = new Vector3(x, transform.localScale.y, transform.localScale.z);
    }
         

}
