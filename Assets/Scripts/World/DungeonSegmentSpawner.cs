using System.Collections.Generic;
using UnityEngine;

namespace DungeonRunner.World
{
    public sealed class DungeonSegmentSpawner : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private DungeonSegment[] segmentPrefabs;
        [SerializeField] private int initialSegments = 6;
        [SerializeField] private float despawnBehindDistance = 28f;

        private readonly Queue<DungeonSegment> activeSegments = new Queue<DungeonSegment>();
        private float nextSpawnZ;

        private void Start()
        {
            if (segmentPrefabs == null || segmentPrefabs.Length == 0)
            {
                Debug.LogWarning("DungeonSegmentSpawner needs at least one segment prefab.", this);
                enabled = false;
                return;
            }

            for (var i = 0; i < initialSegments; i++)
            {
                SpawnNextSegment();
            }
        }

        private void Update()
        {
            if (player == null)
            {
                return;
            }

            while (activeSegments.Count < initialSegments)
            {
                SpawnNextSegment();
            }

            if (activeSegments.TryPeek(out var oldest))
            {
                var segmentEnd = oldest.transform.position.z + oldest.Length;
                if (player.position.z - segmentEnd > despawnBehindDistance)
                {
                    activeSegments.Dequeue();
                    Destroy(oldest.gameObject);
                    SpawnNextSegment();
                }
            }
        }

        private void SpawnNextSegment()
        {
            var prefab = segmentPrefabs[Random.Range(0, segmentPrefabs.Length)];
            var segment = Instantiate(prefab, new Vector3(0f, 0f, nextSpawnZ), Quaternion.identity, transform);
            activeSegments.Enqueue(segment);
            nextSpawnZ += segment.Length;
        }
    }
}

