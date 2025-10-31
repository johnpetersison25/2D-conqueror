using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemy : MonoBehaviour
{
    [SerializeField] float enemyRunSpeed = 5f;
    [SerializeField] AudioClip die;
    Rigidbody2D enemyRB;
    Animator animator;
    AudioSource audio;


    void Start()
    {
        enemyRB = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audio = GetComponent<AudioSource>();
    }

    void Update()
    {
        if(IsFacingLeft())
        {
            enemyRB.linearVelocity = new Vector2(-enemyRunSpeed, 0f);
        }
        else
        {
            enemyRB.linearVelocity = new Vector2(enemyRunSpeed, 0f);
        }
    }


    public void Dying()
    {
        animator.SetTrigger("Die");
        GetComponent<CapsuleCollider2D>().enabled = false;
        GetComponent<BoxCollider2D>().enabled = false;
        enemyRB.bodyType = RigidbodyType2D.Static;
        audio.PlayOneShot(die);

        StartCoroutine(EnemyDied());
    }

    IEnumerator EnemyDied()
    {
        yield return new WaitForSeconds(2);

        Destroy(gameObject);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        FlipSprite();
    }
    
    private void FlipSprite()
    {
        transform.localScale = new Vector2(Mathf.Sign(enemyRB.linearVelocity.x), 1f);
    }

    private bool IsFacingLeft()
    {
        return transform.localScale.x > 0;
    }

}
