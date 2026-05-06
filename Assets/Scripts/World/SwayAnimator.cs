using UnityEngine;

namespace DungeonRunner.World
{
    public sealed class SwayAnimator : MonoBehaviour
    {
        [SerializeField] private float angle = 7f;
        [SerializeField] private float frequency = 1.5f;
        [SerializeField] private Vector3 axis = Vector3.forward;

        private Quaternion startingRotation;

        private void Awake()
        {
            startingRotation = transform.localRotation;
        }

        private void Update()
        {
            var sway = Mathf.Sin(Time.time * frequency) * angle;
            transform.localRotation = startingRotation * Quaternion.AngleAxis(sway, axis);
        }
    }
}

