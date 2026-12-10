using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnBird : MonoBehaviour
{
    //baba
    public GameObject birdPrefab;
    public int numberOfBirds = 30;
    public float spawnInterval;

    private Camera cam;

    private void Start()
    {
        spawnInterval = Random.Range(1, 20);
        cam = Camera.main;
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        for (int i = 0; i < numberOfBirds; i++)
        {
            Spawn();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    public void Spawn()
    {
        
        float height = 2f * cam.orthographicSize;
        float width = height * cam.aspect;

        float x = Random.Range(-width / 2f, width / 2f);
        float y = Random.Range(-height / 2f, height / 2f);

        // pick a landing spot inside camera bounds
        Vector2 landSpot = new Vector2(x, y);

        // spawn bird above screen
        Vector3 spawnPos = new Vector3(x, cam.orthographicSize + 2f, 0f);
        GameObject bird = Instantiate(birdPrefab, spawnPos, Quaternion.identity);

        // tell bird where to land
        bird.GetComponent<BirdBehavior>().SetLandSpot(landSpot);

       
    }
}
