using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System; 

/// <summary>
/// backend portion of the scorekeeper, has an event that fires
/// which the score GUI can pick up and perform actions with. 
/// </summary>
public class ScoreManager : MonoBehaviour
{
    private int score;
   
    [HideInInspector]
    public static event Action<int> gotScore; 

    public int getScore()
    {
        return score;

    }

    public void setScore(int n)
    {
        score = n; 
    }
    void Start()
    {
        Enemy.gotSomething += scoreUp; 
    }

    private void scoreUp()
    {
        score += 1;
        gotScore?.Invoke(score);
    }

    private void OnDestroy()
    {
        Enemy.gotSomething -= scoreUp;
    }

}
