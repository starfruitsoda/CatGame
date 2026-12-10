using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.IO;
/// <summary>
/// This class creates a typewriter effect and prints words to the console
/// </summary>
public class TypeWriterTest : MonoBehaviour
{
    [Header("Text Display: ")]
    [SerializeField]
    private Text text;
    [Header("Type your text here: ")]
    //[SerializeField]
    //private List<string> input;
    private Queue<string> inputQ = new();
    [Header("Typewriter speed: ")]
    [SerializeField]
    private float buffer;

    [HideInInspector]
    public UnityEvent onCharacterTyped; 

    private bool isTyping = false;
    public bool requestInterrupt = true;

    [SerializeField]
    private string dialogueFilePath; 
    
    // Start is called before the first frame update
    /// <summary>
    /// Since queues are not serialized in unity, i used a 
    /// list (which is supported in gui) and then enqueued everything 
    /// into the queue. 
    /// 
    /// i also set the text and made sure to clear it on entry. 
    /// 
    /// UPDATE: this is now done internally. the user provides a path to a file
    /// which c# then reads and enqueues. 
    /// </summary>
    void Start()
       
    {
        List<string> lines = new List<string>(File.ReadAllLines(dialogueFilePath)); 
        foreach (string s in lines)
        {
            inputQ.Enqueue(s);
        }
        inputQ.Enqueue(" ");

        text = FindObjectOfType<Text>().GetComponent<Text>();
        text.text = ""; 
        StartCoroutine(TypeWithQueue(inputQ, buffer));

    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            requestInterrupt = true; 
        }
    }
   
    /// <summary>
    /// Helper method for the TypeWithQueue method. Also
    /// can be used on its own for single sentences.
    /// </summary>
    /// <param name="input"></param> Input sentence to process
    /// <param name="buffer"></param> how long should it take to display each character? 
    /// <returns></returns> 
    IEnumerator Type(string input, float buffer)
    {
        isTyping = true; 
        text.text = "";
        requestInterrupt = false;

        foreach(char c in input.ToCharArray())
        {
            if (requestInterrupt)
            {

                text.text = input;
                requestInterrupt = false;
                isTyping = false;
                yield break;
            }

            yield return new WaitForSeconds(buffer);
            text.text += c;
            onCharacterTyped?.Invoke(); 
        }
        isTyping = false;
        requestInterrupt = false;   
    }

   

    /// <summary>
    /// Uses a queue of strings and types out sentences to display 
    /// uses Type helper method.
    /// </summary>
    /// <param name="input"></param> queue to display
    /// <param name="buffer"></param> buffer time
    /// <returns></returns>
    IEnumerator TypeWithQueue(Queue<string> input, float buffer)
    {
        //if user presses space, then get the next item in the queue
        //for each character that is in the current string, 
        //output it to display.
        //if we have reached the end, then just output an empty string or something

        //I want to add a cancellation option, where if the user presses space twice, then 
        //it interrupts the type and then the rest of the string is either:
        //a) run through the coroutine with a smaller buffer on the substring
        //b) just prints the substring as is.
       
        StartCoroutine(Type(input.Dequeue(), buffer)); 
        while(input.Count > 0)
        {
            if (!isTyping && requestInterrupt)
            {
                requestInterrupt = false;
                string current = input.Dequeue();
                yield return StartCoroutine(Type(current, buffer));
            }

            yield return null;
        }
    }
}
