using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 

public class Restart : MonoBehaviour
{
    [SerializeField]
    private string targetTag;

    [SerializeField]
    private string sceneName;   
    [SerializeField]
    private GameObject restart;
    private void Start()
    {
        KillMe.killed += popUp;
        restart.SetActive(false);
    }

    //ALWAYS unsubscribe from events when scripts are destroyed or you will end up with 
    //lots of gamebreaking issues and null reference exceptions!!
    private void OnDestroy()
    {
        KillMe.killed -= popUp; 
    }
    public void popUp(string tag)
    {
        if(tag == targetTag)
        {
            StartCoroutine(popUp()); 
        }
    }

    IEnumerator popUp()
    {
        yield return new WaitForSeconds(1f);
        restart.SetActive(true); 
    }

    public void restartGame()
    {
        SceneManager.LoadScene("Flycatcher");
    }


}
