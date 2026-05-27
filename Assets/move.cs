using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class move : MonoBehaviour
{
    // Start is called before the first frame update
    private SpriteRenderer sprite;
    private Animator anim;
    private Rigidbody2D rb;
    private BoxCollider2D coll;
    private float dirX=0f;
    private bool canJump = true;
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private string groundTag = "Ground";
    private bool IsGrounded = false;
    void Start()
    {
        rb=GetComponent<Rigidbody2D>();
        coll = GetComponent<BoxCollider2D>();
        sprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        
    }
    void Update()
    {
        dirX=Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(dirX*moveSpeed,rb.velocity.y);
        FlipSprite();
        if (Input.GetButtonDown("Jump") && IsGrounded && canJump)
        {
            rb.velocity= new Vector2(rb.velocity.x,jumpForce);
        }

    }
    public void SetCanJump(bool value)
    {
        canJump = value;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag(groundTag)) IsGrounded = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag(groundTag)) IsGrounded = false;
    }
    void FlipSprite()
    {
        // 如果往右走 (dirX > 0)，就不翻轉
        if (dirX > 0f)
        {
            sprite.flipX = false;
        }
        // 如果往左走 (dirX < 0)，就翻轉圖片
        else if (dirX < 0f)
        {
            sprite.flipX = true;
        }
    }
}
