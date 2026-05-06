using DungeonRunner.Core;
using UnityEngine;

namespace DungeonRunner.Pickups
{
    public sealed class CoinPickup : MonoBehaviour
    {
        [SerializeField] private int coinValue = 1;
        [SerializeField] private float spinSpeed = 180f;

        private void Update()
        {
            transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            GameSession.Instance?.AddCoins(coinValue);
            Destroy(gameObject);
        }
    }
}

