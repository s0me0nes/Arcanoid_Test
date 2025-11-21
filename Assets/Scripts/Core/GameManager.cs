using System.Collections.Generic;
using Acrcanoid.Entities;
using UnityEngine;

namespace Acrcanoid.Core
{
    public sealed class GameManager : MonoBehaviour
    {
        [SerializeField] private PaddleController paddle;
        [SerializeField] private BallController ballPrefab;
        [SerializeField] private LevelManager levelManager;
        [SerializeField] private Transform dynamicObjectsRoot;
        [SerializeField] private Vector3 ballRestOffset = new(0f, 0.9f, 0f);
        [SerializeField] private int startingLives = 3;

        private readonly List<BallController> _activeBalls = new();
        private readonly Queue<BallController> _pooledBalls = new();
        private int _score;
        private bool _isGameOver;

        public int Lives { get; private set; }

        public int Score
        {
            get
            {
                return _score;
            }
        }

        private void Awake()
        {
            ServiceLocator.Register(this);
        }

        private void OnDestroy()
        {
            ServiceLocator.Unregister<GameManager>();
        }

        private void OnEnable()
        {
            GameEvents.LevelCleared += HandleLevelCleared;
        }

        private void OnDisable()
        {
            GameEvents.LevelCleared -= HandleLevelCleared;
        }

        private void Start()
        {
            StartNewGame();
        }

        public void StartNewGame()
        {
            _score = 0;
            Lives = startingLives;
            _isGameOver = false;
            GameEvents.RaiseScoreChanged(_score);
            GameEvents.RaiseLivesChanged(Lives);

            ResetPaddleAndBalls();
            levelManager.BuildLevel();
        }


        private void ResetPaddleAndBalls()
        {
            ReleaseAllBallsToPool();

            paddle.Initialize();
            paddle.ResetEntity();

            var newBall = AcquireBall(paddle.transform.position + ballRestOffset);
            AttachBallToPaddle(newBall);
        }

        private BallController AcquireBall(Vector3 position)
        {
            BallController instance = null;

            while (_pooledBalls.Count > 0 && instance == null)
            {
                instance = _pooledBalls.Dequeue();
            }

            if (instance == null)
            {
                var parent = dynamicObjectsRoot == null ? transform : dynamicObjectsRoot;
                instance = Instantiate(ballPrefab, position, Quaternion.identity, parent);
                instance.Initialize();
                instance.BallLost += HandleBallLost;
            }

            PrepareBallInstance(instance, position);
            return instance;
        }

        private void PrepareBallInstance(BallController ball, Vector3 position)
        {
            if (dynamicObjectsRoot != null && ball.transform.parent != dynamicObjectsRoot)
            {
                ball.transform.SetParent(dynamicObjectsRoot);
            }

            ball.ResetEntity();
            ball.transform.position = position;
            ball.transform.rotation = Quaternion.identity;
            ball.gameObject.SetActive(true);
            //=добавить
            if (!_activeBalls.Contains(ball))
            {
                _activeBalls.Add(ball);
            }
        }

        private void AttachBallToPaddle(BallController ball)
        {
            ball.AttachTo(paddle, ballRestOffset);
        }

        private void HandleBallLost(BallController ball)
        {
            ReturnBallToPool(ball);

            if (_activeBalls.Count > 0 || _isGameOver)
            {
                return;
            }

            Lives--;
            GameEvents.RaiseLivesChanged(Lives);

            if (Lives <= 0)
            {
                _isGameOver = true;
                GameEvents.RaiseGameOver();
                return;
            }

            var nextBall = AcquireBall(paddle.transform.position + ballRestOffset);
            AttachBallToPaddle(nextBall);
        }

        public void AddScore(int delta)
        {
            _score += delta;
            //Debug.Log(_score);
            GameEvents.RaiseScoreChanged(_score);
        }

        private void HandleLevelCleared()
        {
            if (_isGameOver)
            {
                return;
            }

            Lives++;
            GameEvents.RaiseLivesChanged(Lives);
            levelManager.BuildLevel();
            ResetPaddleAndBalls();
        }

        public void SpawnAdditionalBall(Vector3 position, Vector2 direction)
        {
            var extraBall = AcquireBall(position);
            extraBall.LaunchWithDirection(direction);
        }

        private void ReleaseAllBallsToPool()
        {
            for (var i = _activeBalls.Count - 1; i >= 0; i--)
            {
                ReturnBallToPool(_activeBalls[i]);
            }
            _activeBalls.Clear();
        }

        private void ReturnBallToPool(BallController ball)
        {
            if (ball == null)
            {
                return;
            }

            ball.ResetEntity();
            ball.gameObject.SetActive(false);
            _activeBalls.Remove(ball);
            _pooledBalls.Enqueue(ball);
        }
    }
}