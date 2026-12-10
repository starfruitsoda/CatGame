using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Side scroller platforming controller.
/// </summary>
public class MovementController : MonoBehaviour
{
    private Rigidbody2D rb;

    [Header("How fast the player should move:")]
    [SerializeField]
    private float speed;

    [Header("How high the player should jump:")]
    [SerializeField]
    private float jumpHeight; 

    private Vector2 input;

    private bool requestJump;
    public static bool isGrounded;
    private bool isJumping;

    private int countJumps = 0;


    [Header("How heavy should the gravity be?")]
    [SerializeField]
    private float gravityScale = 5f;

    [Header("When fallimg, how fast should the \nplayer fall? ")]
    [SerializeField]
    private float gravityHeavy = 10f;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
    }

    private void Update()
    {
        input.x = Input.GetAxis("Horizontal");
        //this code below is good for transform based movemennt, though the value setting in the parameter is unconventional. 
        //transform.position += new Vector3((input.x = Input.GetAxis("Horizontal") * speed), 0,0) * Time.deltaTime;

        //inputs do not work reliably anywhere except update and potentially methods. 
        if ((Input.GetKeyDown(KeyCode.UpArrow) && isGrounded) || (Input.GetButtonDown("XboxA") && isGrounded))
        {
            requestJump = true;
        }
        else if ((Input.GetKeyDown(KeyCode.UpArrow) && !isGrounded) || (Input.GetButtonDown("XboxA") && isGrounded))
        {
            countJumps++;
        }
    }

    
   
    // Update is called once per frame
    void FixedUpdate()
    {
       
        Vector2 velocityTemp = rb.velocity;
        velocityTemp.x = input.x * speed;
        rb.velocity = velocityTemp;

        //if a jump was requested and there arent any requestsi n the backlog, then jump once grounded. 
        if (requestJump && countJumps == 0 && isGrounded)
        {
            velocityTemp.y = jumpHeight;
            rb.velocity = velocityTemp;
            rb.gravityScale = gravityScale;
            requestJump = false;

        }
        //otherwise, if we are grounded and there is a backlog
        //of requests, then just jump immediately
        else if (isGrounded && countJumps > 0)
        {
            velocityTemp.y = jumpHeight;
            rb.velocity = velocityTemp;
            requestJump = false;
            countJumps = 0;
            rb.gravityScale = gravityScale;
        }

        if (rb.velocity.y > 0 && !isGrounded) //rising
        {
            
            rb.gravityScale = gravityScale; // still rising
        }
        else if (rb.velocity.y <= 0 && !isGrounded) //falling
        {
            rb.gravityScale = gravityHeavy;
        }
        else
        {
            rb.gravityScale = gravityScale; //failsafe 
        }
       
    }
}
