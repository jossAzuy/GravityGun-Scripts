/*
 * EnemySpawner
 * Spawns enemies at random spawn points on a timer. A warning sign appears first, then the enemy.
 * Stops and clears everything it spawned when the player dies.
 * Usage: add it to an empty object, assign the enemy and warning prefabs and the spawn points.
 * warningPositions is optional and matches spawnPoints by index.
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.Feedbacks;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject warningSpritePrefab;
    public Transform[] spawnPoints;
    public Transform[] warningPositions;
    public float spawnInterval = 2f;
    public float warningLeadTime = 1f;    // Seconds between the warning and the enemy appearing
    public float warningDisplayTime = 1f; // Seconds the warning stays on screen

    private float timer = 0f;
    private bool isSpawning = true;

    // Every enemy and warning created by this spawner, so they can be cleared on game over
    private readonly List<GameObject> spawnedObjects = new List<GameObject>();

    void OnEnable()
    {
        PlayerHealth.OnPlayerDied += StopSpawningAndClear;
    }

    void OnDisable()
    {
        PlayerHealth.OnPlayerDied -= StopSpawningAndClear;
    }

    void Update()
    {
        if (!isSpawning) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        if (spawnPoints.Length == 0) return;
        int index = Random.Range(0, spawnPoints.Length);

        Vector3 warningPosition = spawnPoints[index].position;
        if (warningPositions != null && warningPositions.Length > index && warningPositions[index] != null)
            warningPosition = warningPositions[index].position;

        GameObject warning = Instantiate(warningSpritePrefab, warningPosition, Quaternion.identity);
        Track(warning);
        Destroy(warning, warningDisplayTime);

        // Play the warning prefab's Feel feedback, if it has one
        MMF_Player warningPrefabFeedback = warning.GetComponent<MMF_Player>();
        if (warningPrefabFeedback != null)
        {
            warningPrefabFeedback.PlayFeedbacks();
        }

        StartCoroutine(SpawnEnemyWithDelay(spawnPoints[index].position, warningLeadTime));
    }

    private IEnumerator SpawnEnemyWithDelay(Vector3 position, float delay)
    {
        yield return new WaitForSeconds(delay);
        GameObject enemy = Instantiate(enemyPrefab, position, Quaternion.identity);
        Track(enemy);
    }

    private void Track(GameObject obj)
    {
        spawnedObjects.RemoveAll(o => o == null); // Drop objects that were already destroyed
        spawnedObjects.Add(obj);
    }

    /// <summary>
    /// Stops spawning, cancels pending spawns and hides every enemy and warning
    /// created by this spawner. Called automatically on game over.
    /// </summary>
    public void StopSpawningAndClear()
    {
        isSpawning = false;
        StopAllCoroutines(); // Cancels enemies still waiting for their warning delay

        foreach (GameObject obj in spawnedObjects)
        {
            if (obj != null)
            {
                obj.SetActive(false);
            }
        }

        spawnedObjects.Clear();
    }
}
