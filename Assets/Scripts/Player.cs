using UnityEngine;

public class Player : MonoBehaviour
{
    Rigidbody2D rb;
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    
    //Yere dokunuyor mu?
    public Transform groundCheck;//player'in altına eklediğim nokta tutucu
    public float groundCheckRadius = 0.2f;
    public LayerMask groundMask;//Zeminimiz
    //Katekterin yönü nereye bakıyor
    bool facingRight = true;//Evet sağa bakıyor
    SpriteRenderer sr;
    //Zıplamaya devam et
    public float jumpTime = 0.25f;//Mak zıplamaya devam etme süresi
    private float jumpTimeCounter;//zıplamaya ilk başladığunda sayaç
    private bool isJumping;//zıplama olayı başladı mı?

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        var moveInput = Input.GetAxisRaw("Horizontal"); // -1, 0 , +1
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        //Test et oyuncunun alt noktası zemine değiyor mu?
        bool isGround = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundMask);

        if(moveInput > 0 && !facingRight)//sağa bakmıyorsa ama bakması gerekiyorsa
        {
            Flip();
        }
        else if (moveInput < 0 && facingRight)//sola gisiyor ama sağa bakıyorsa
        {
            Flip();

        }


        if(Input.GetButtonDown("Jump") && isGround)
        {
            isJumping = true;
            jumpTimeCounter = jumpTime;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

        }

        // Tuş basılı tutuluyorsa ve süre dolmadıysa yükselmeye devam et
        if (Input.GetButton("Jump") && isJumping)
        {
            if (jumpTimeCounter > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                jumpTimeCounter -= Time.deltaTime;//sayacı aşağıya sür//0 olursa bitecek
            }
            else
            {
                isJumping = false;
            }
        }
    }

    void Flip()
    {
        facingRight = !facingRight;
        //sr.flipX = !facingRight;//false ise sağa bakıyor
        if (facingRight)
            sr.flipX = false;
        else
            sr.flipX = true;
    }
}
