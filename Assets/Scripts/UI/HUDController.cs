using Acrcanoid.Core;
using TMPro;
using UnityEngine;

namespace Acrcanoid.UI
{
    public sealed class HUDController : MonoBehaviour
    {
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text livesText;
        [SerializeField] private TMP_Text messageText;

        private void OnEnable()
        {
            GameEvents.ScoreChanged += HandleScoreChanged;
            GameEvents.LivesChanged += HandleLivesChanged;
            GameEvents.GameOver += HandleGameOver;
            GameEvents.LevelStarted += HandleLevelStarted;
            GameEvents.LevelCleared += HandleLevelCleared;
        }

        private void OnDisable()
        {
            GameEvents.ScoreChanged -= HandleScoreChanged;
            GameEvents.LivesChanged -= HandleLivesChanged;
            GameEvents.GameOver -= HandleGameOver;
            GameEvents.LevelStarted -= HandleLevelStarted;
            GameEvents.LevelCleared -= HandleLevelCleared;
        }

        private void Start()
        {
            HandleScoreChanged(0);
        }

        private void HandleScoreChanged(int score)
        {
            if (scoreText != null)
            {
                scoreText.text = $"SCORE {score}";
            }
        }

        private void HandleLivesChanged(int lives)
        {
            if (livesText != null)
            {
                livesText.text = $"LIVES {lives}";
            }
        }

        private void HandleLevelStarted()
        {
            if (messageText != null)
            {
                messageText.text = "Tap to launch";
            }
        }

        private void HandleLevelCleared()
        {
            if (messageText != null)
            {
                messageText.text = "Level cleared!";
            }
        }

        private void HandleGameOver()
        {
            if (messageText != null)
            {
                messageText.text = "Game Over";
            }
        }
    }
}