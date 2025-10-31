using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerMove : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public GameObject player;              
    public float force = 5f;               
    public Animator animator;              
    public SpriteRenderer spriteRenderer;  
    private bool isPressed = false;

    void Update()
    {
        if (this.gameObject.tag == "LeftButton" && isPressed)
        {
            player.transform.Translate(-force * Time.deltaTime, 0, 0);
            spriteRenderer.flipX = false;
            
            bool runningHorizontaly = Mathf.Abs(transform.position.x) > Mathf.Epsilon;
            animator.SetBool("Running", runningHorizontaly);
        }
        else if (this.gameObject.tag == "RIghtButton" && isPressed)
        {
            player.transform.position = player.transform.position + new Vector3(force * Time.deltaTime, 0, 0);
            spriteRenderer.flipX = true;
            
            bool runningHorizontaly = Mathf.Abs(transform.position.x) > Mathf.Epsilon;
            animator.SetBool("Running", runningHorizontaly);
        }
    }


    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true; // Button is pressed
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false; // Button is released
    }


}
