using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnEnemies : MonoBehaviour
{
    public List<Enemy> enemies = new();
    private Transform spawnPoint;
    [SerializeField]
    private float secondsBetweenSpawn;

    [SerializeField]
    float timer = 0; 
    private void Start()
    {
        spawnPoint = GetComponent<Transform>(); 
    }

    private void Update()
    {
        if(timer <= 0)
        {
            Debug.Log("Timer = 0");
            Enemy e = enemies[Random.Range(0, enemies.Count)];
            Instantiate(e, new Vector3(spawnPoint.position.x, spawnPoint.position.y, spawnPoint.position.z), Quaternion.identity);
            Debug.Log("Spawned " + e);
            timer = secondsBetweenSpawn;
        }
        else
        {
            Debug.Log("In Else Statement"); 
            timer -= Time.deltaTime; 
        }
    }
}
