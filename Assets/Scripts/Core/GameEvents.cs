using System;

namespace Acrcanoid.Core
{
    public static class GameEvents
    {
        public static event Action<int> ScoreChanged;
        public static event Action<int> LivesChanged;
        public static event Action<int> BricksRemainingChanged;
        public static event Action LevelStarted;
        public static event Action LevelCleared;
        public static event Action GameOver;
        public static event Action BallLaunched;

        public static void RaiseScoreChanged(int score)
        {
            ScoreChanged?.Invoke(score);
        }

        public static void RaiseLivesChanged(int lives)
        {
            LivesChanged?.Invoke(lives);
        }

        public static void RaiseBricksRemaining(int count)
        {
            BricksRemainingChanged?.Invoke(count);
        }

        public static void RaiseLevelStarted()
        {
            LevelStarted?.Invoke();
        }

        public static void RaiseLevelCleared()
        {
            LevelCleared?.Invoke();
        }

        public static void RaiseGameOver()
        {
            GameOver?.Invoke();
        }

        public static void RaiseBallLaunched()
        {
            BallLaunched?.Invoke();
        }
    }
}