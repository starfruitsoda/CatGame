using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; 
public class Load : MonoBehaviour
{
    [Header("Reminder: Only one load type should be active below. \nDO NOT SELECT MORE THAN ONE.")]

    //Must select one of the checkboxes
    public bool isLoadingViaDoor;
    public bool isLoadingViaTrigger;
    public bool isImmediateLoad;
    public bool isLoadingAfterDelay;

    [Header("Pick an Animation for transition.")]

    public Animator transitionAnim;

    [Header("If you're transitioning to another area: ")]

    public Transform player;
    public Transform goTo;


    [Header("If you're transitioning to another scene: ")]
    public string sceneName;

    public float transitionDuration = 0.5f;

    [Header("If you're triggering after delay:")]
    public float delay;

    //Door Specific
    private bool isTouchingDoor;

    private void Update()
    {
        if(isTouchingDoor == true && Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(LoadLevelWithPositionChange());
        }
        else if(isLoadingAfterDelay == true)
        {
            StartCoroutine(LoadAfterDelay());
        }
        else if(isImmediateLoad == true)
        {
            ImmediateLoad();
        }
        else
        {
            Debug.LogWarning("You must pick one type of Load.");
        }
      
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //If transition is from a door:
        if (isLoadingViaDoor == true && collision.gameObject.CompareTag("Player"))
        {
            isTouchingDoor = true;
        }
        //If transition is from a trigger:
        else if (isLoadingViaTrigger == true && collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(LoadLevelWithPositionChange());
        }
    }


    private void OnCollisionExit2D(Collision2D collision)
    {
        if (isLoadingViaDoor == true && collision.gameObject.CompareTag("Player"))
        {
            isTouchingDoor = false;
        }
    }



    IEnumerator LoadLevelWithPositionChange()
    {
        transitionAnim.SetTrigger("StartTransition");
        yield return new WaitForSeconds(transitionDuration);
        player.position = goTo.position;
        transitionAnim.SetTrigger("EndTransition");
    }

   
    IEnumerator LoadAfterDelay()
    {
        yield return new WaitForSeconds(delay);
        transitionAnim.SetTrigger("StartTransition");
        yield return new WaitForSeconds(transitionDuration);
        SceneManager.LoadScene(sceneName);
    }

    IEnumerator LoadAScene()
    {
        //Can be used for buttons too!
        transitionAnim.SetTrigger("StartTransition");
        yield return new WaitForSeconds(transitionDuration);
        SceneManager.LoadScene(sceneName);
    }

    public void ImmediateLoad()
    {
        SceneManager.LoadScene(sceneName); 
    }

}
