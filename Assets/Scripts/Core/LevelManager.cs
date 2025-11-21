using System;
using System.Collections.Generic;
using System.Linq;
using Acrcanoid.Entities;
using UnityEngine;

namespace Acrcanoid.Core
{
    [Serializable]
    public sealed class BrickRowDefinition
    {
        [Range(1, 12)] public int columns = 6;
        [Range(1, 5)] public int hitPoints = 1;
        [Range(10, 500)] public int scoreValue = 50;
        [Range(0f, 1f)] public float powerUpChance = 0.1f;
        public Color color = Color.cyan;
    }

    public sealed class LevelManager : MonoBehaviour
    {
        [SerializeField] private Brick brickPrefab;
        [SerializeField] private Transform brickRoot;
        [SerializeField] private float columnSpacing = 1.2f;
        [SerializeField] private float rowSpacing = 0.7f;
        [SerializeField] private float startHeight = 4.5f;
        [SerializeField] private List<BrickRowDefinition> rowDefinitions = new();

        private readonly List<Brick> _spawnedBricks = new();

        public event Action<Brick> BrickSpawned;

        public IReadOnlyList<Brick> SpawnedBricks
        {
            get
            {
                return _spawnedBricks;
            }
        }

        private void Awake()
        {
            ServiceLocator.Register(this);
        }

        private void OnDestroy()
        {
            ServiceLocator.Unregister<LevelManager>();
        }

        public void BuildLevel()
        {
            ClearLevel();

            var toughestRow = rowDefinitions.OrderByDescending(r => r.hitPoints).FirstOrDefault();
            if (toughestRow != null)
            {
                Debug.Log($"инфо {toughestRow.hitPoints} хп блоков.");
            }

            for (var rowIndex = 0; rowIndex < rowDefinitions.Count; rowIndex++)
            {
                var row = rowDefinitions[rowIndex];
                var y = startHeight - rowIndex * rowSpacing;
                var width = (row.columns - 1) * columnSpacing;

                for (var col = 0; col < row.columns; col++)
                {
                    var x = -width * 0.5f + col * columnSpacing;
                    var position = new Vector3(x, y, 0f);
                    var brick = Instantiate(brickPrefab, position, Quaternion.identity, brickRoot);
                    brick.Initialize();
                    brick.Configure(row.hitPoints, row.scoreValue, CreateGradient(row.color), row.powerUpChance);
                    brick.Destroyed += HandleBrickDestroyed;
                    _spawnedBricks.Add(brick);
                    BrickSpawned?.Invoke(brick);
                }
            }

            GameEvents.RaiseBricksRemaining(GetRemainingBricks());
            GameEvents.RaiseLevelStarted();
        }

        private Gradient CreateGradient(Color baseColor)
        {
            var gradient = new Gradient();
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(baseColor, 0f),
                    new GradientColorKey(Color.white, 1f)
                },
                new[]
                {
                    new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(1f, 1f)
                });

            return gradient;
        }

        public void ClearLevel()
        {
            foreach (var brick in _spawnedBricks)
            {
                if (brick == null)
                {
                    continue;
                }

                brick.Destroyed -= HandleBrickDestroyed;
                Destroy(brick.gameObject);
            }

            _spawnedBricks.Clear();
        }

        private void HandleBrickDestroyed(Brick brick)
        {
            var remaining = GetRemainingBricks();
            GameEvents.RaiseBricksRemaining(remaining);
            if (remaining == 0)
            {
                GameEvents.RaiseLevelCleared();
            }
        }

        public int GetRemainingBricks()
        {
            return _spawnedBricks.Count(b => b != null && b.gameObject.activeSelf);
        }
    }
}

