using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

//typewriter is automatically added with this if there isnt one already 
[RequireComponent(typeof(TypeWriter))]
/// <summary>
/// This class manages all input events and directs other systems to fire lines. 
/// </summary>
public class DialogueManager : MonoBehaviour
{
    [SerializeField]
    private bool autoStart = true; 
    //used to get line from parser. Only this class is allowed to request. 
    public static event Action requestLine;

    //cache private reference to check type states
    private TypeWriter writer;
   
    /// <summary>
    /// Starts system up on boot and assigns variables.
    /// </summary>
    private void Start()
    {
        //autostart first line
        if(autoStart) requestNextLine();

        //necessary dependency
        writer = GetComponent <TypeWriter>(); 
    }

    /// <summary>
    /// directs interruption and dialogue flow
    /// </summary>
    void Update()
    {
        //if the spacebar has been pressed, then we need a line. 

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!writer.IsTyping)
            {
                requestNextLine();
            }
            else
            {
                writer.requestSkip();
            }
        }
    }

    /// <summary>
    /// quicker way to fire off requests to the parser
    /// </summary>
    private void requestNextLine()
    {
        requestLine?.Invoke();
       
    }
}
