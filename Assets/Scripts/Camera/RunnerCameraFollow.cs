using UnityEngine;

namespace DungeonRunner.Camera
{
    public sealed class RunnerCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 6f, -9f);
        [SerializeField] private float followSharpness = 8f;

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            var desiredPosition = target.position + offset;
            transform.position = Vector3.Lerp(transform.position, desiredPosition, followSharpness * Time.deltaTime);
            transform.LookAt(target.position + Vector3.forward * 5f);
        }
    }
}

