using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms;
using UnityStandardAssets.CrossPlatformInput;

public class player : MonoBehaviour
{
    [SerializeField] float runSpeed = 5f;
    [SerializeField] float jumpSpeed = 5f;
    [SerializeField] float climbSpeed = 5f;
    [SerializeField] Vector2 hitKick = new Vector2(50f, 50f);
    [SerializeField] float attackRadius = 3f;
    [SerializeField] Transform hurtBox;
    [SerializeField] AudioClip jumpSFX, runSFX, atkSFX, hitSFX;


    Rigidbody2D rb2d;
    Animator animator;
    BoxCollider2D boxColide;
    PolygonCollider2D playerFeet;
    float startingGravityScale;
    bool isHurt = false;
    AudioSource audio;



    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        boxColide = GetComponent<BoxCollider2D>();
        playerFeet = GetComponent<PolygonCollider2D>();

        startingGravityScale = rb2d.gravityScale;

        animator.SetTrigger("DoorOut");

        audio = GetComponent<AudioSource>();
    }

    void Update()
    {
        if(!isHurt)
        {
            Run();
            Jump();
            Climb();
            Attack();

            if(boxColide.IsTouchingLayers(LayerMask.GetMask("Enemy")))
            {
                PlayerHit();
            }

            ExitLevel();
        }
    }
//--------------------------------------------------------------------------------------------------------------------------------
//--------------------------------------------------------------------------------------------------------------------------------
    void ExitLevel()
{
    if (!boxColide.IsTouchingLayers(LayerMask.GetMask("Interactable")))
    {
        return;
    }

    if (CrossPlatformInputManager.GetButtonDown("Vertical"))
    {
        animator.SetTrigger("DoorIn");
    }
}

    public void LoadNextLevel()
    {
        FindObjectOfType<door>().NextLevel();
        TurnOffRender();
    }

    public void TurnOffRender()
    {
        GetComponent<SpriteRenderer>().enabled = false;
    }



//--------------------------------------------------------------------------------------------------------------------------------
//--------------------------------------------------------------------------------------------------------------------------------
    void Attack()
    {
        if(CrossPlatformInputManager.GetButtonDown("Fire1"))
        {
            animator.SetTrigger("Attacking");
            audio.PlayOneShot(atkSFX);
            Collider2D[] enemiesToHit = Physics2D.OverlapCircleAll(hurtBox.position, attackRadius, LayerMask.GetMask("Enemy"));

            foreach (Collider2D enemy in enemiesToHit)
            {
                print("HAHA I HIT YOU!");
                enemy.GetComponent<enemy>().Dying();
            }
        }
    }


//--------------------------------------------------------------------------------------------------------------------------------
//--------------------------------------------------------------------------------------------------------------------------------
    public void PlayerHit()
    {
        rb2d.velocity = hitKick * new Vector2(-transform.localScale.x, 1f);

        animator.SetTrigger("Hitting");

        audio.PlayOneShot(hitSFX);

        isHurt = true;

        FindObjectOfType<GameSession>().ProcessPlayerDeath();

        StartCoroutine(stopHurt());
    }

    IEnumerator stopHurt()
    {
        yield return new WaitForSeconds(2f);
        isHurt = false;
    }
//--------------------------------------------------------------------------------------------------------------------------------
//--------------------------------------------------------------------------------------------------------------------------------
    void Climb()
    {
        if(boxColide.IsTouchingLayers(LayerMask.GetMask("Climbing")))
        {
            float controlThrow = CrossPlatformInputManager.GetAxis("Vertical");
            Vector2 climbingVelocity = new Vector2(rb2d.velocity.x, controlThrow * climbSpeed);
            
            rb2d.velocity = climbingVelocity;

            animator.SetBool("Climbing", true);

            rb2d.gravityScale = 0f;
        }
        else
        {
            animator.SetBool("Climbing", false);
            rb2d.gravityScale = startingGravityScale;
        }
    }
//--------------------------------------------------------------------------------------------------------------------------------
//--------------------------------------------------------------------------------------------------------------------------------
    void Run()
    {
        float controlThrow = CrossPlatformInputManager.GetAxis("Horizontal");
        Vector2 playerVelocity = new Vector2(controlThrow * runSpeed, rb2d.velocity.y);
        rb2d.velocity = playerVelocity;
        
        FlipSprite();

        bool runningHorizontaly = Mathf.Abs(rb2d.velocity.x) > Mathf.Epsilon;
        animator.SetBool("Running", runningHorizontaly);
    }

    void StepSFX()
        {
            bool playerMovingHorizontally = Mathf.Abs(rb2d.velocity.x) > Mathf.Epsilon;

            if(playerMovingHorizontally)
            {
                if(rb2d.IsTouchingLayers(LayerMask.GetMask("Ground")))
                {
                    audio.PlayOneShot(runSFX);
                }
                else
                {
                    audio.Stop();
                }
            }
        }
//--------------------------------------------------------------------------------------------------------------------------------
//--------------------------------------------------------------------------------------------------------------------------------
    void FlipSprite()
    {
        bool runningHorizontaly = Mathf.Abs(rb2d.velocity.x) > Mathf.Epsilon;
        
        if (runningHorizontaly)
        {
            transform.localScale = new Vector2(Mathf.Sign(rb2d.velocity.x), 1f);
        }
    }
//--------------------------------------------------------------------------------------------------------------------------------
//--------------------------------------------------------------------------------------------------------------------------------
    void Jump()
    {
        if(!playerFeet.IsTouchingLayers(LayerMask.GetMask("Ground"))) {return;}

        bool isJumping = CrossPlatformInputManager.GetButtonDown("Jump");
        
        if(isJumping)
        {
            Vector2 jumpVelocity = new Vector2(rb2d.velocity.x, jumpSpeed);
            rb2d.velocity = jumpVelocity;

            audio.PlayOneShot(jumpSFX);
        }
    }

//--------------------------------------------------------------------------------------------------------------------------------
//--------------------------------------------------------------------------------------------------------------------------------
    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(hurtBox.position, attackRadius);
    }


}
