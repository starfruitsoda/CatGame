using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlAnimation : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D rb;
    [SerializeField]
    private Animator anim;
    [SerializeField]
    private GameObject collider;

    [SerializeField]
    private SpriteRenderer sr; 
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim.GetComponent<Animator>();
        collider.SetActive(false);
        sr = GetComponent<SpriteRenderer>(); 
    }

    // Update is called once per frame
    void Update()
    {
      
        if (rb.velocity.y > 0)
        {
            anim.SetBool("JumpDown", false);
            anim.SetBool("Idle", false);
            anim.SetBool("JumpUp", true);
            collider.SetActive(true);
        }
        else if (rb.velocity.y < 0)
        {
            anim.SetBool("JumpDown", true);
            anim.SetBool("Idle", false);
            anim.SetBool("JumpUp", false);
            collider.SetActive(false);
        }
        else if (MovementController.isGrounded && rb.velocity.y == 0) 
        {
            anim.SetBool("JumpDown", false);
            anim.SetBool("JumpUp", false);
            anim.SetBool("Idle", true);
            collider.SetActive(false);
        }

       
        if(rb.velocity.x > 0)
        {
            sr.flipX = true;
        }
        else if(rb.velocity.x < 0)
        {
            sr.flipX = false; 
        }
    }
}
