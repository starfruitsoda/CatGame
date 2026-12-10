using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;

/// <summary>
/// This class parses a file and fires off a line to the DialogueManager if there is a request for one.
/// </summary>
public class DialogueFileParser : MonoBehaviour
{
    [SerializeField]
    private string fileName = "";

    //all files must be in this path
    private string pathLoc = "Assets/DialogueSystem/DialogueText/";

    public static event Action<string> fireLine;
    private Queue<string> lines;
    
    private string currentLine; 
    /// <summary>
    /// loads listeners and all the input strings into a queue. 
    /// </summary>
    private void Start()
    {
        string filePath = pathLoc + fileName; 
        //Load listener. if a request has been made, then send off a line to anyone listening. 
        DialogueManager.requestLine += fireCurrentLine; 

        //Load all of the lines into a queue.
        lines = new Queue<string>(File.ReadAllLines(filePath));

    }
    private void OnDestroy()
    {
        DialogueManager.requestLine -= fireCurrentLine; 
    }
    /// <summary>
    /// Dequeues a line and sends it to whoever is listening
    /// </summary>
    private void fireCurrentLine()
    {
        if(lines.Count > 0)
        {
            currentLine = lines.Dequeue();
            fireLine?.Invoke(currentLine);
        }
        else
        {
            //just fire an empty line to signal end of dialogue
            fireLine?.Invoke("");
        }
    }
}
