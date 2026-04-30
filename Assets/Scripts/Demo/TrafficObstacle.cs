using UnityEngine;

namespace BmcArcade.Demo
{
    public class TrafficObstacle : MonoBehaviour
    {
        [SerializeField] private float speed = 20f;
        [SerializeField] private float disableDistanceBehindPlayer = 30f;

        private Transform player;
        private Vector3 moveDirection = Vector3.back;
        private SimpleTrafficSpawner ownerSpawner;

        public void Initialize(SimpleTrafficSpawner spawner, Transform playerTransform, float moveSpeed)
        {
            ownerSpawner = spawner;
            player = playerTransform;
            speed = moveSpeed;
            gameObject.SetActive(true);
        }

        private void Update()
        {
            transform.position += moveDirection * (speed * Time.deltaTime);

            if (player != null && transform.position.z < player.position.z - disableDistanceBehindPlayer)
            {
                ownerSpawner.Release(this);
            }
        }
    }
}
