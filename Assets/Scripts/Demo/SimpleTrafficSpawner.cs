using System.Collections.Generic;
using UnityEngine;

namespace BmcArcade.Demo
{
    public class SimpleTrafficSpawner : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform player;
        [SerializeField] private TrafficObstacle obstaclePrefab;

        [Header("Spawn Tuning")]
        [SerializeField] private float spawnInterval = 1.2f;
        [SerializeField] private float spawnDistanceAhead = 70f;
        [SerializeField] private float obstacleSpeedMin = 16f;
        [SerializeField] private float obstacleSpeedMax = 28f;
        [SerializeField] private float laneOffset = 2.2f;
        [SerializeField] private int poolPrewarm = 14;

        private readonly Queue<TrafficObstacle> pool = new Queue<TrafficObstacle>(32);
        private float nextSpawnTime;

        private void Start()
        {
            PrewarmPool();
        }

        private void Update()
        {
            if (player == null || obstaclePrefab == null)
            {
                return;
            }

            if (Time.time < nextSpawnTime)
            {
                return;
            }

            nextSpawnTime = Time.time + spawnInterval;
            SpawnOne();
        }

        private void PrewarmPool()
        {
            for (int i = 0; i < poolPrewarm; i++)
            {
                TrafficObstacle obstacle = Instantiate(obstaclePrefab, transform);
                obstacle.gameObject.SetActive(false);
                pool.Enqueue(obstacle);
            }
        }

        private void SpawnOne()
        {
            TrafficObstacle obstacle = pool.Count > 0 ? pool.Dequeue() : Instantiate(obstaclePrefab, transform);
            int laneIndex = Random.Range(-1, 2);
            float x = laneIndex * laneOffset;
            float z = player.position.z + spawnDistanceAhead;
            obstacle.transform.position = new Vector3(x, obstacle.transform.position.y, z);
            obstacle.transform.rotation = Quaternion.identity;

            float speed = Random.Range(obstacleSpeedMin, obstacleSpeedMax);
            obstacle.Initialize(this, player, speed);
        }

        public void Release(TrafficObstacle obstacle)
        {
            if (obstacle == null)
            {
                return;
            }

            obstacle.gameObject.SetActive(false);
            pool.Enqueue(obstacle);
        }
    }
}
