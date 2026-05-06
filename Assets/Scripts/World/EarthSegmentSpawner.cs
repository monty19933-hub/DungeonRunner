using System.Collections.Generic;
using UnityEngine;

namespace DungeonRunner.World
{
    public sealed class EarthSegmentSpawner : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private EarthSegment[] segmentPrefabs;
        [SerializeField] private int initialSegments = 6;
        [SerializeField] private float initialSpawnZ = -12f;
        [SerializeField] private float despawnBehindDistance = 28f;
        [SerializeField] private int maxSameBiomeStreak = 3;

        private readonly Queue<EarthSegment> activeSegments = new Queue<EarthSegment>();
        private float nextSpawnZ;
        private EarthBiome lastBiome;
        private int sameBiomeStreak;

        private void Start()
        {
            if (segmentPrefabs == null || segmentPrefabs.Length == 0)
            {
                Debug.LogWarning("EarthSegmentSpawner needs at least one segment prefab.", this);
                enabled = false;
                return;
            }

            nextSpawnZ = initialSpawnZ;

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
            var prefab = PickSegmentPrefab();
            var segment = Instantiate(prefab, new Vector3(0f, 0f, nextSpawnZ), Quaternion.identity, transform);
            activeSegments.Enqueue(segment);
            nextSpawnZ += segment.Length;

            if (segment.Biome == lastBiome)
            {
                sameBiomeStreak++;
            }
            else
            {
                lastBiome = segment.Biome;
                sameBiomeStreak = 1;
            }
        }

        private EarthSegment PickSegmentPrefab()
        {
            if (segmentPrefabs.Length == 1 || sameBiomeStreak < maxSameBiomeStreak)
            {
                return segmentPrefabs[Random.Range(0, segmentPrefabs.Length)];
            }

            for (var attempt = 0; attempt < 8; attempt++)
            {
                var candidate = segmentPrefabs[Random.Range(0, segmentPrefabs.Length)];
                if (candidate.Biome != lastBiome)
                {
                    return candidate;
                }
            }

            return segmentPrefabs[Random.Range(0, segmentPrefabs.Length)];
        }
    }
}
