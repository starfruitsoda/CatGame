using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// this class defines the different behaviours of the bird
/// </summary>
public class BirdBehavior : MonoBehaviour
{
    bool isOverride = false; 

    [Header("Birdy go nyooommm")]
    public float birdSpeed;

    private Transform target;
    private List<GameObject> seedsInVicinity = new();

    private SpriteRenderer bird;
    private Animator anim;

    private Vector2 landSpot;

    Collider2D collision;

    //first time trying out using enums mommy im scared
    public enum BirdStates
    {
        Spawn,
        Idle, 
        Walking, 
        Eating,
        FollowingMouse
    }

    private BirdStates currentState;

    private void Start()
    {
        bird = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        collision = gameObject.GetComponent<Collider2D>();
      

        currentState = BirdStates.Spawn;
    }

    private void Update()
    {
        if (isOverride) return; 
        switch (currentState)
        {
            case BirdStates.Spawn:
                Spawning();
                break;
            case BirdStates.Idle:
                Idleing();
                break;
            case BirdStates.Walking:
                WalkingToSeed();
                break;
            case BirdStates.Eating:
                EatingSeed();
                break;
            case BirdStates.FollowingMouse:
                FollowingMouse();
                break;
            default:
                break;
        }

    }
    public void Idleing()
    {
        anim.SetTrigger("Idle");

    }

    public void SetLandSpot(Vector2 spot)
    {
        landSpot = spot;
        currentState = BirdStates.Spawn;
    }


    private void Spawning()
    {

        collision.enabled = false;
        transform.position = Vector2.MoveTowards(
            transform.position,
            landSpot,
            birdSpeed * Time.deltaTime
        );

      
        if (Vector2.Distance(transform.position, landSpot) < 0.1f)
        {
            StartCoroutine(Land());  
        }
    }

    IEnumerator Land()
    {
        anim.SetTrigger("Fly");
        yield return new WaitForSeconds(0.3f); 
        currentState = BirdStates.Idle;
        collision.enabled = true;
    }
    public void WalkingToSeed()
    {
        anim.SetTrigger("Walk");
        if (target == null) return;
        transform.position = Vector2.MoveTowards(transform.position, target.position, birdSpeed * Time.deltaTime);

        if (target.position.x < transform.position.x)
            bird.flipX = false; 
        else
            bird.flipX = true; 

        if (Vector2.Distance(transform.position, target.position) < 0.1f)
        {
            currentState = BirdStates.Eating; 
        }
    }

    //i keep forgetting that u have to do this, but if you use ontrigenter, you gotta use a rigidbody. 
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.gameObject.CompareTag("seed"))
        {
            seedsInVicinity.Add(collision.gameObject);
            Collider2D collider = collision.GetComponent<Collider2D>(); 
            if(target == null)
            {
                collider.enabled = false; 
                target = collision.transform;
                currentState = BirdStates.Walking;
            }
           
          
        }

        Debug.Log("seeds in list: " + seedsInVicinity.Count);
    }

    bool isEating = false;
    public void EatingSeed()
    {
        //play a lil animation
        anim.SetTrigger("Eat");
        if (!isEating)
        {
            isEating = true;
            StartCoroutine(Eat());
        }

    }

    public IEnumerator Eat()
    {
        yield return new WaitForSeconds(5f);

        seedsInVicinity.Remove(target.gameObject);
        Destroy(target.gameObject);
        target = null;

        if (seedsInVicinity.Count > 0)
        {
            target = FindNextSeed();
            currentState = BirdStates.Walking;
        }
        else
        {
            int randome = Random.Range(1, 3);
            if(randome == 2)
            {
                currentState = BirdStates.FollowingMouse;
                Debug.Log("following");
                
            }
            else
            {
                currentState = BirdStates.Idle;
                Debug.Log("not follwing");
                
            }
           
        }
        isEating = false; 
    }

    public Transform FindNextSeed()
    {
        Transform closestTarget = null;
        float minimumDistance = float.MaxValue; 

        foreach(var seed in seedsInVicinity)
        {
            float distance = Vector2.Distance(transform.position, seed.transform.position);

            if(distance < minimumDistance)
            {
                minimumDistance = distance;
                closestTarget = seed.transform; 
            }
        }

        return closestTarget;
    }
    public void FollowingMouse()
    {
        anim.SetTrigger("Walk");

        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        if (mousePosition.x < transform.position.x)
            bird.flipX = false;
        else
            bird.flipX = true;
        mousePosition.z = 0f; //this is just so it doesnt go behind anything.

        gameObject.transform.position = Vector2.MoveTowards(transform.position, mousePosition, birdSpeed * Time.deltaTime); 

    }

    //public void OnMouseDown()
    //{

    //    birdSpeed = 0;
    //    StartCoroutine(playAnim());
        
    //}

    //IEnumerator playAnim()
    //{
    //    isOverride = true;

    //    float previousSpeed = birdSpeed; 
    //    birdSpeed = 0;

    //    anim.SetTrigger("Happy");
    //    yield return new WaitForSeconds(1f); 

    //    birdSpeed = previousSpeed; 
    //    isOverride = false;
    //}
}
