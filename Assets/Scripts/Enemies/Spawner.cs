using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Pool;

public class Spawner : MonoBehaviour
{
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float timeBetweenSpawns;
    [SerializeField] private int enemyLimit;
    private float timeSinceLastSpawn;
    private int enemyCount;

    [SerializeField] private EnemyMovement enemyPrefab;
    private IObjectPool<EnemyMovement> enemyPool;

    void Awake()
    {
        enemyPool = new ObjectPool<EnemyMovement>(CreateEnemy, OnGet, OnRelease);
    }

    private void OnGet(EnemyMovement enemy)
    {
        enemyCount++;
        enemy.gameObject.SetActive(true);
        Transform randomSpawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
        enemy.transform.position = randomSpawnPoint.position;
    }

    private void OnRelease(EnemyMovement enemy)
    {
        enemyCount--;
        enemy.gameObject.SetActive(false);
    }

    private EnemyMovement CreateEnemy()
    {
        EnemyMovement enemy = Instantiate(enemyPrefab);
        enemy.SetPool(enemyPool);
        return enemy;
    }

    void Update()
    {
        if (Time.time > timeSinceLastSpawn || enemyCount >= enemyLimit) return;

        enemyPool.Get();
        timeSinceLastSpawn = Time.time + timeBetweenSpawns;
    }
}
