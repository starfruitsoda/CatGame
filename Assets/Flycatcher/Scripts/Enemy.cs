using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System;

/// <summary>
/// describes generic enemy behavior
/// </summary>
public class Enemy : MonoBehaviour
{
    [SerializeField]
    private float destroyAfterSeconds;

    [SerializeField]
    private ParticleSystem caughtMe;

    public static event Action gotSomething;  
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Paws"))
        {
            Instantiate(caughtMe, new Vector3(transform.position.x, transform.position.y, transform.position.z), Quaternion.identity);
            gotSomething?.Invoke(); 
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        Destroy(gameObject, destroyAfterSeconds);
    }
}
