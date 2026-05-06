using DungeonRunner.Core;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonRunner.UI
{
    public sealed class RunHud : MonoBehaviour
    {
        [SerializeField] private Text scoreText;
        [SerializeField] private Text distanceText;
        [SerializeField] private Text dataSamplesText;
        [SerializeField] private GameObject gameOverPanel;

        private void OnEnable()
        {
            if (GameSession.Instance == null)
            {
                return;
            }

            GameSession.Instance.ScoreChanged += HandleScoreChanged;
            GameSession.Instance.DistanceChanged += HandleDistanceChanged;
            GameSession.Instance.DataCollected += HandleDataCollected;
            GameSession.Instance.StateChanged += HandleStateChanged;
        }

        private void OnDisable()
        {
            if (GameSession.Instance == null)
            {
                return;
            }

            GameSession.Instance.ScoreChanged -= HandleScoreChanged;
            GameSession.Instance.DistanceChanged -= HandleDistanceChanged;
            GameSession.Instance.DataCollected -= HandleDataCollected;
            GameSession.Instance.StateChanged -= HandleStateChanged;
        }

        private void HandleScoreChanged(int score)
        {
            if (scoreText != null)
            {
                scoreText.text = score.ToString("000000");
            }
        }

        private void HandleDistanceChanged(float distance)
        {
            if (distanceText != null)
            {
                distanceText.text = $"{Mathf.FloorToInt(distance)}m";
            }
        }

        private void HandleDataCollected(DataCategory category, int amount)
        {
            if (dataSamplesText != null && GameSession.Instance != null)
            {
                dataSamplesText.text = GameSession.Instance.DataSamples.ToString("000");
            }
        }

        private void HandleStateChanged(GameState state)
        {
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(state == GameState.GameOver);
            }
        }
    }
}
