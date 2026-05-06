using UnityEngine;

namespace DungeonRunner.World
{
    public sealed class LoopingLocalMover : MonoBehaviour
    {
        [SerializeField] private Vector3 localDirection = Vector3.forward;
        [SerializeField] private float speed = 5f;
        [SerializeField] private float minDistance = -12f;
        [SerializeField] private float maxDistance = 12f;
        [SerializeField] private float bobAmplitude;
        [SerializeField] private float bobFrequency = 1f;

        private Vector3 startLocalPosition;
        private Vector3 direction;
        private float distance;

        public void Configure(Vector3 directionValue, float speedValue, float minValue, float maxValue, float bobValue = 0f, float frequencyValue = 1f)
        {
            localDirection = directionValue;
            speed = speedValue;
            minDistance = minValue;
            maxDistance = maxValue;
            bobAmplitude = bobValue;
            bobFrequency = frequencyValue;

            startLocalPosition = transform.localPosition;
            direction = localDirection.sqrMagnitude > 0f ? localDirection.normalized : Vector3.forward;
            distance = Vector3.Dot(startLocalPosition, direction);
        }

        private void Awake()
        {
            startLocalPosition = transform.localPosition;
            direction = localDirection.sqrMagnitude > 0f ? localDirection.normalized : Vector3.forward;
            distance = Vector3.Dot(startLocalPosition, direction);
        }

        private void Update()
        {
            distance += speed * Time.deltaTime;
            if (distance > maxDistance)
            {
                distance = minDistance;
            }
            else if (distance < minDistance)
            {
                distance = maxDistance;
            }

            var lateral = startLocalPosition - direction * Vector3.Dot(startLocalPosition, direction);
            var bob = bobAmplitude > 0f ? Mathf.Sin(Time.time * bobFrequency) * bobAmplitude : 0f;
            transform.localPosition = lateral + direction * distance + Vector3.up * bob;
        }
    }
}
