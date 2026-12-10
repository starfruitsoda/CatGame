using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System; 

public class EffectsManager : MonoBehaviour
{
    public static event Action<string,string> fireProcessedLineAndMetaData;
    // Start is called before the first frame update
    void Start()
    {
        DialogueFileParser.fireLine += processEffects;
    }

    private void OnDestroy()
    {
        DialogueFileParser.fireLine -= processEffects; 
    }

    private void processEffects(string line)
    {
        /*
         * okay so basically were gonna have the original string parsed and split up into a 
         * string array wherever there is a tag, like a [w]crazy wavy[w], and then we will analyze based on tags 
         * and generate a sort of metadata string that will also be fired to the typewriter along with this one. 
         * so for example if we have a wavy peice of text, were gonna put a w werever the wave is supposed to be done,
         * and leave the others with a 0. if its a shake, then s, and so on. then we will send both the processed string 
         * and the metadata string along to te typewriter, which will then match the strings to the metadata and 
         * perform the required operation on the textmeshpro recttransform. 
         */
        //TODO FOR LATER: try adding multiple effects per line
        bool shouldApplyEffect = false;
        string finalString = "";
        string metaData = "";

        //will later change this to add more variants like shakes 
       
        if (line.Contains("[w]"))
        {
           string[] parts = line.Split("[w]");

            foreach (string s in parts)
            {
                char metaChar; 
                if (shouldApplyEffect)
                {
                    metaChar = 'w';
                }
                else
                {
                    metaChar = '0';
                }
                for (int i = 0; i < s.Length; i++)
                {
                    metaData += metaChar;
                }
                finalString += s;
                shouldApplyEffect = !shouldApplyEffect;
            }
        }
        else if (line.Contains("[s]"))
        {
            string [] parts = line.Split("[s]");

            foreach (string s in parts)
            {
                char metaChar; 
                if (shouldApplyEffect)
                {
                    metaChar = 's';
                }
                else
                {
                    metaChar = '0';
                }
                for (int i = 0; i < s.Length; i++)
                {
                    metaData += metaChar; 
                }
                finalString += s;
                shouldApplyEffect = !shouldApplyEffect; 
            }
        }
        else
        {
            finalString = line;
            for (int i = 0; i < line.Length; i++)
            {
                metaData += '0';
            }
        }
        fireProcessedLineAndMetaData?.Invoke(finalString, metaData);
    }
}
