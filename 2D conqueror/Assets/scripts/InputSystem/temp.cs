using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerMovement : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public float runSpeed = 5f;
    private Rigidbody2D rb2d;
    private Animator animator;
    private bool isMovingRight = false;
    private bool isMovingLeft = false;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        MovePlayer();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.pointerEnter.name == "RightButton") 
        {
            isMovingRight = true;
        }
        else if (eventData.pointerEnter.name == "LeftButton") 
        {
            isMovingLeft = true;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isMovingRight = false;
        isMovingLeft = false;
    }

    private void MovePlayer()
    {
        float moveDir = 0f;
        if (isMovingRight) moveDir = 1f;
        if (isMovingLeft) moveDir = -1f;

        Vector2 playerVelocity = new Vector2(moveDir * runSpeed, rb2d.velocity.y);
        rb2d.velocity = playerVelocity;

        FlipSprite(moveDir);
        animator.SetBool("Running", moveDir != 0);
    }

    private void FlipSprite(float moveDir)
    {
        if (moveDir != 0)
        {
            transform.localScale = new Vector3(Mathf.Sign(moveDir), 1f, 1f);
        }
    }
}
