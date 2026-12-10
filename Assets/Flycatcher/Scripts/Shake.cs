using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Creates a shaking effect on an object. 
/// </summary>
public class Shake : MonoBehaviour
{
    [SerializeField]
    private float offset;

    public float getOffset()
    {
        return offset; 
    }

    public void setOffset(float n)
    {
        offset = n; 
    }
    void Update()
    {
        Vector3 cache = transform.position;
        transform.position = new Vector3(transform.position.x + Random.Range(0, offset), transform.position.y + Random.Range(0, offset), 0);
        StartCoroutine(shake(cache)); 
    }

    /// <summary>
    /// Waits till the end of frame and then resets the transform back to its original vector
    /// this is so that it doesnt 'fly away', so to speak, adding the transform position will cause small step ups in 
    /// the x and y coordinates. the reset prevents that. 
    /// </summary>
    /// <param name="cache"></param>
    /// <returns></returns>
    IEnumerator shake(Vector3 cache)
    {
        yield return new WaitForEndOfFrame();
        transform.position = cache;
    }
}
