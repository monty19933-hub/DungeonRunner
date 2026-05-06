using DungeonRunner.Player;
using UnityEngine;

namespace DungeonRunner.Obstacles
{
    public sealed class Hazard : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            var runner = other.GetComponentInParent<RunnerController>();
            if (runner == null)
            {
                return;
            }

            runner.HitHazard();
        }
    }
}

