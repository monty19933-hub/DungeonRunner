using DungeonRunner.Core;
using UnityEngine;

namespace DungeonRunner.Pickups
{
    public sealed class DataSamplePickup : MonoBehaviour
    {
        [SerializeField] private DataCategory category = DataCategory.Biology;
        [SerializeField] private int sampleValue = 1;
        [SerializeField] private float spinSpeed = 180f;
        [SerializeField] private float hoverAmplitude = 0.12f;
        [SerializeField] private float hoverFrequency = 2.5f;

        private Vector3 startingLocalPosition;

        public DataCategory Category => category;

        private void Awake()
        {
            startingLocalPosition = transform.localPosition;
        }

        private void Update()
        {
            transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);

            var hover = Mathf.Sin(Time.time * hoverFrequency) * hoverAmplitude;
            transform.localPosition = startingLocalPosition + Vector3.up * hover;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            GameSession.Instance?.AddDataSamples(sampleValue, category);
            Destroy(gameObject);
        }
    }
}
