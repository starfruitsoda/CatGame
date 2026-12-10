using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move : MonoBehaviour
{
    [SerializeField]
    private float speed;
    [SerializeField]
    private float amplitude;
    [SerializeField]
    private float period;

    [Header("How should the object move? \n(Pick one only)")]
    public bool moveStraight;
    public bool moveWavy; 
    
    void Update()
    {
        if (moveStraight)
        {
            moveStraightAhead(speed); 
        }
        else if (moveWavy)
        {
            moveWithWave(speed, amplitude, period);
        }
        
    }

    public void moveStraightAhead(float speed)
    {
        transform.position += new Vector3(Vector2.left.x * speed, 0, 0) * Time.deltaTime;
    }

    public void moveWithWave(float speed, float amplitude, float period)
    {
        transform.position += new Vector3(Vector2.left.x, period * Mathf.Sin(speed) * amplitude);
    }
}
