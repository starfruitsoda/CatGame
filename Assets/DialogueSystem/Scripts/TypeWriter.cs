using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

/// <summary>
/// This class manages all GUI tasks, like adding effects to words,
/// adding effects, etc. 
/// May also be used in the future for smart reading, 
/// where it seperates names from actual dialogue and assigns to the proper text fields
/// </summary>
public class TypeWriter : MonoBehaviour
{
    [SerializeField]
    [Header("Text Component:")]
    private TextMeshProUGUI text;
    [SerializeField]
    [Header("How fast should the system type?")]
    private float buffer;

    [Header("For Wave Effects: ")]
    [SerializeField]
    private float amplitude = 5f;
    [SerializeField]
    private float speedOfWave = 3f;
    [SerializeField]
    private float waveOffset = 0.3f;

    [Header("For Shake:")]
    [SerializeField]
    private float shakeOffset = 2f;

    //make memeory for our coroutine so we can stop it later.
    private Coroutine typeWrite;
    public bool IsTyping { get; private set; }
    //for interuption perposes
    string currentLine;
    string currentMetaData; 
    //for things like sound or idk whatever really 
    public static event Action onCharacterTyped;
   
    void Start()
    {
        //make sure there isnt any previous text 
        clearTextDisplay();
        EffectsManager.fireProcessedLineAndMetaData += initiateTyping;
    }

    private void LateUpdate()
    {
        if (IsTyping == false && string.IsNullOrEmpty(text.text)) return;

        applyAllEffects(); 
    }
    private void OnDestroy()
    {
        //unsubscribe to event 
        EffectsManager.fireProcessedLineAndMetaData -= initiateTyping; 
    }

    /// <summary>
    /// This coroutine is responsible for the typing effect on the GUI
    /// </summary>
    /// <param name="input"></param>: the input string to display
    /// <param name="metaData"></param>: the metadata for effects 
    /// <param name="buffer"></param>: time between each char reveal
    /// <returns></returns>
    IEnumerator Type(string input, string metaData, float buffer)
    {
        //set flags and clear display before anything else is done
        IsTyping = true;
        clearTextDisplay();

        //cache input in a variable with a larger scope so 
        //other methods can use it. 
        currentLine = input;
        currentMetaData = metaData;
        
        for (int i = 0; i < input.Length; i++)
        {
            //current character to display, and its corresponding metadata
            char currentChar = input[i];
            char currentMetaData = metaData[i];

            //wait for buffer, then output to screen. 
            yield return new WaitForSeconds(buffer);
            text.text += input[i];
            //fire event
            onCharacterTyped?.Invoke();
            //applyEffect(input[i], metaData[i], i);
            
        }
        //when done, set flag back to false.
        IsTyping = false;
    }

    /// <summary>
    /// Starts the coroutine when the fireProcessedLineAndMetadata is fired 
    /// </summary>
    /// <param name="line"></param> line to process 
    /// <param name="metadata"></param> metadata to process
    private void initiateTyping(string line, string metadata)
    {
        Debug.Log("Received. \nLine: " + line + "\nMetadata: " + metadata);
        typeWrite = StartCoroutine(Type(line, metadata, buffer)); 
    }

    /// <summary>
    /// Interrupts the coroutine and just prints it as is. 
    /// NOTE: Edit later to actually restart the coroutine with a buffer 
    /// thats faster than the normal type buffer
    /// </summary>
    public void requestSkip()
    {
        StopCoroutine(typeWrite);
        text.text = currentLine;
        IsTyping = false;
    }

    private void applyAllEffects()
    {
        text.ForceMeshUpdate();

        var textInfo = text.textInfo;

        for (int i = 0; i < textInfo.characterCount; i++)
        {
            if (textInfo.characterInfo[i].isVisible != true) continue;
            if (i >= currentMetaData.Length) continue;

            TMP_CharacterInfo charInfo = textInfo.characterInfo[i];

            int meshIndex = charInfo.materialReferenceIndex;
            int vertexIndex = charInfo.vertexIndex;

            Vector3[] vertices = textInfo.meshInfo[meshIndex].vertices;

            Vector3 totalOffset = Vector3.zero; 

            if(currentMetaData[i] == 'w')
            {
                float wave = Mathf.Sin(Time.time * speedOfWave + i * waveOffset) * amplitude;
                totalOffset += new Vector3(0, wave, 0); 
            }

            if(currentMetaData[i] == 's')
            {
                Vector3 shake = new Vector3(
                     UnityEngine.Random.Range(-shakeOffset, shakeOffset),
                     UnityEngine.Random.Range(-shakeOffset, shakeOffset),
                     0f
                );

                totalOffset += shake;
            }

            for (int j = 0; j < 4; j++)
            {
                vertices[vertexIndex + j] += totalOffset;
            }

        }

        for (int i = 0; i < textInfo.meshInfo.Length; i++)
        {
            textInfo.meshInfo[i].mesh.vertices = textInfo.meshInfo[i].vertices;
            text.UpdateGeometry(textInfo.meshInfo[i].mesh, i);
        }
    }

  
    private void clearTextDisplay()
    {
        text.text = ""; 
    }
}
