using UnityEngine;

namespace DungeonRunner.World
{
    public sealed class EarthSegment : MonoBehaviour
    {
        [SerializeField] private float length = 18f;
        [SerializeField] private EarthBiome biome = EarthBiome.CityNight;
        [SerializeField] private bool buildSetDressing = true;

        public float Length => Mathf.Max(1f, length);
        public EarthBiome Biome => biome;

        private void Awake()
        {
            if (buildSetDressing && GetComponent<EarthSegmentSetDressing>() == null)
            {
                gameObject.AddComponent<EarthSegmentSetDressing>();
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            var center = transform.position + Vector3.forward * (Length * 0.5f);
            Gizmos.DrawWireCube(center, new Vector3(8f, 1f, Length));
        }
    }
}
