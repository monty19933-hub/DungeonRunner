using System;
using UnityEngine;

namespace DungeonRunner.Core
{
    public sealed class GameSession : MonoBehaviour
    {
        public static GameSession Instance { get; private set; }

        [Header("Scoring")]
        [SerializeField] private int pointsPerDataSample = 10;
        [SerializeField] private float distanceScoreMultiplier = 1f;

        [Header("Difficulty")]
        [SerializeField] private AnimationCurve speedMultiplierByDistance = AnimationCurve.Linear(0f, 1f, 1000f, 2.2f);

        public event Action<GameState> StateChanged;
        public event Action<int> ScoreChanged;
        public event Action<float> DistanceChanged;
        public event Action<DataCategory, int> DataCollected;

        public GameState State { get; private set; } = GameState.Ready;
        public int Score { get; private set; }
        public int DataSamples { get; private set; }
        public float Distance { get; private set; }

        private float startingZ;
        private Transform player;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Update()
        {
            if (State != GameState.Running || player == null)
            {
                return;
            }

            Distance = Mathf.Max(0f, player.position.z - startingZ);
            DistanceChanged?.Invoke(Distance);

            var distanceScore = Mathf.FloorToInt(Distance * distanceScoreMultiplier);
            ScoreChanged?.Invoke(Score + distanceScore);
        }

        public void RegisterPlayer(Transform playerTransform)
        {
            player = playerTransform;
            startingZ = playerTransform.position.z;
        }

        public void StartRun()
        {
            Score = 0;
            DataSamples = 0;
            Distance = 0f;
            SetState(GameState.Running);
            ScoreChanged?.Invoke(Score);
            DistanceChanged?.Invoke(Distance);
        }

        public void AddDataSamples(int amount, DataCategory category)
        {
            if (amount <= 0)
            {
                return;
            }

            DataSamples += amount;
            Score += amount * pointsPerDataSample;
            DataCollected?.Invoke(category, amount);
            ScoreChanged?.Invoke(Score);
        }

        public float GetSpeed(float baseSpeed)
        {
            return baseSpeed * speedMultiplierByDistance.Evaluate(Distance);
        }

        public void EndRun()
        {
            SetState(GameState.GameOver);
        }

        public void Pause()
        {
            if (State == GameState.Running)
            {
                SetState(GameState.Paused);
                Time.timeScale = 0f;
            }
        }

        public void Resume()
        {
            if (State == GameState.Paused)
            {
                Time.timeScale = 1f;
                SetState(GameState.Running);
            }
        }

        private void SetState(GameState nextState)
        {
            if (State == nextState)
            {
                return;
            }

            State = nextState;
            StateChanged?.Invoke(State);
        }
    }
}
