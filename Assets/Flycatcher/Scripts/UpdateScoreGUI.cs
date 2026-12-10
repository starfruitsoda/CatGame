using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; 


public class UpdateScoreGUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI text;

    private Shake shakeEffect; 
    private Animator scoreUpAnimation;

    int score = 0;
    private void Start()
    {
        text = GetComponentInChildren<TextMeshProUGUI>();
        scoreUpAnimation = GetComponent<Animator>();
        shakeEffect = GetComponentInChildren<Shake>();
        ScoreManager.gotScore += addToScore;

        shakeEffect.enabled = false;
        
    }

    private void OnDestroy()
    {
        ScoreManager.gotScore -= addToScore; 
    }
    /// <summary>
    /// this is to add some fun shaky effects once u get a certain amount of points.
    /// </summary>
    private void Update()
    {
        if(score > 50)
        {
            shakeEffect.setOffset(20); 
        }
        else if(score >= 30 && score <= 49)
        {
            shakeEffect.setOffset(15);
        }
        else if (score >= 10 && score <= 29)
        {
            shakeEffect.setOffset(5);
            shakeEffect.enabled = true;
        }

    }
    public void addToScore(int score)
    {
        this.score = score; 
        text.text = score.ToString();
        //if you want to interrupt an aimation immediately, you can actually force it like this:
        scoreUpAnimation.Play("Score_Bounce", 0, 0f);
        //this forces the animation to restart form the beginning of the current state. 
    }

    /// <summary>
    /// leaving this here for learning purposes.
    /// </summary>
    /// <returns></returns>
    IEnumerator letAnimPlay()
    {
        scoreUpAnimation.SetBool("Go", true);
        scoreUpAnimation.SetBool("Stop", false);
        yield return null; 
        yield return new WaitForSeconds(scoreUpAnimation.GetCurrentAnimatorStateInfo(0).length);
        scoreUpAnimation.SetBool("Go", false);
        scoreUpAnimation.SetBool("Stop", true);
    }

}
