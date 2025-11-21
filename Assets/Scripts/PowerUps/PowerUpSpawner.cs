using System.Collections.Generic;
using Acrcanoid.Core;
using Acrcanoid.Entities;
using UnityEngine;

namespace Acrcanoid.PowerUps
{
    public sealed class PowerUpSpawner : MonoBehaviour
    {
        [SerializeField] private LevelManager levelManager;
        [SerializeField] private List<PowerUpBase> powerUpPrefabs = new();
        [SerializeField] private Transform powerUpRoot;
        [SerializeField] private int preloadPerType = 1;

        private readonly Dictionary<Brick, float> _brickChance = new();
        private readonly Dictionary<PowerUpBase, ObjectPool<PowerUpBase>> _pools = new();

        private void OnEnable()
        {
            levelManager.BrickSpawned += HandleBrickSpawned;
        }

        private void OnDisable()
        {
            levelManager.BrickSpawned -= HandleBrickSpawned;
            var trackedBricks = new List<Brick>(_brickChance.Keys);

            foreach (var brick in trackedBricks)
            {
                if (brick != null)
                {
                    brick.Destroyed -= HandleBrickDestroyed;
                }
            }

            _brickChance.Clear();
        }

        private void HandleBrickSpawned(Brick brick)
        {
            _brickChance[brick] = brick.PowerUpChance;
            brick.Destroyed += HandleBrickDestroyed;
        }

        private void HandleBrickDestroyed(Brick brick)
        {
            brick.Destroyed -= HandleBrickDestroyed;

            if (!_brickChance.TryGetValue(brick, out var chance))
            {
                return;
            }

            _brickChance.Remove(brick);

            if (powerUpPrefabs.Count == 0 || Random.value > chance)
            {
                return;
            }

            var prefab = powerUpPrefabs[Random.Range(0, powerUpPrefabs.Count)];
            var pool = GetOrCreatePool(prefab);
            var instance = pool.Spawn(brick.transform.position, Quaternion.identity);
            instance.transform.SetParent(powerUpRoot == null ? transform : powerUpRoot);
        }

        private ObjectPool<PowerUpBase> GetOrCreatePool(PowerUpBase prefab)
        {
            if (_pools.TryGetValue(prefab, out var pool))
            {
                return pool;
            }

            var root = powerUpRoot == null ? transform : powerUpRoot;
            pool = new ObjectPool<PowerUpBase>(prefab, preloadPerType, root);
            _pools[prefab] = pool;
            return pool;
        }
    }
}