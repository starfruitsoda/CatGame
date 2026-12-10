using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System; 

public class KillMe : MonoBehaviour
{
    [SerializeField]
    private float timeBeforeDeath;
    [SerializeField]
    private bool useCollision;

    [SerializeField]
    private string checkTag;

    //this is only fired if the user provided a tag, so that any listeners can determine whats been destroyed 
    public static event Action<string> killed; 
    void Update()
    {
        if (!useCollision) Destroy(gameObject, timeBeforeDeath);   
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (useCollision && checkTag != null)
        {
            if (collision.gameObject.CompareTag(checkTag))
            {
                Destroy(collision.gameObject, timeBeforeDeath);
                killed?.Invoke(checkTag);
            }
        }
        else if (useCollision && checkTag == null)
        {
            Destroy(collision.gameObject, timeBeforeDeath);
        }
        else return;
    }

}
