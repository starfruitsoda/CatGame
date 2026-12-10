using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This class spawns a seed when clicked.
/// </summary>
public class SpawnSeed : MonoBehaviour
{
    [Header("Seed prefab: ")]
    public GameObject seed;
    //position of the mouse stored as a vector3 coordinate. 
    private Vector3 mousePosition;

    
    [SerializeField]
    [Header("Whats the spawn rate?")]
    private float spawnRate; //this is user specified. asks the user after how mant seconds should a seed spawn when mousedragged
    private float timeTillSpawn;    //internal clock
    private void Start()
    {
        //apperently u cant set variables directly after declaring because they might not be initialized or smth. 
        //so u have to set them someplace safe like start or update since i guess they happen after initializations? 
        timeTillSpawn = 0f;
    }


    private void Update()
    {
        //get the timer going
        timeTillSpawn -= Time.deltaTime;

        if (Input.GetMouseButton(0) && timeTillSpawn <= 0f)
        {
            // reset timer first to prevent multiple spawns in same frame
            timeTillSpawn = spawnRate;
            SpawnASeed();
        }
    }

  

    /// <summary>
    /// gets the position of the mouse in world space and then instantiates a seed at that position. 
    /// </summary>
    void SpawnASeed()
    {
        //whenever you are trying to get mouseposition, you do it like this. the main camera converts a point from the screen to a world space.
        //in this case we are converting the mouse position to world space to use for spawning.
        mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f; //this is just so it doesnt go behind anything.

        //instantiate only accepts vector 3s surprisingly
        Instantiate(seed, mousePosition, Quaternion.identity);
        
    }
    
}
