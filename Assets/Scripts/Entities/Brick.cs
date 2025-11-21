using System;
using Acrcanoid.Core;
using UnityEngine;

namespace Acrcanoid.Entities
{
    [RequireComponent(typeof(Collider2D))]
    [DisallowMultipleComponent]
    public sealed class Brick : GameEntity, IDamageable, IPoolable
    {
        [SerializeField] private int maxHitPoints = 1;
        [SerializeField] private int scoreValue = 50;
        [SerializeField] private Gradient damageGradient;
        [SerializeField] private ParticleSystem destroyEffect;

        private int _currentHitPoints;
        private SpriteRenderer _renderer;
        private float _powerUpChance = 0.1f;

        public event Action<Brick> Destroyed;

        public int HitPoints
        {
            get
            {
                return _currentHitPoints;
            }

        }

        public int ScoreValue
        {
            get
            {
                return scoreValue;
            }
        }

        public bool IsActive
        {
            get
            {
                return gameObject.activeSelf;
            }
        }

        public float PowerUpChance
        {
            get
            {
                return _powerUpChance;
            }
        }

        protected override void OnInitialize()
        {
            _renderer = GetComponentInChildren<SpriteRenderer>();
            _currentHitPoints = maxHitPoints;
            UpdateVisuals();
        }

        protected override void OnReset()
        {
            _currentHitPoints = maxHitPoints;
            UpdateVisuals();
            gameObject.SetActive(true);
        }

        public void ApplyDamage(int amount)
        {
            _currentHitPoints -= Mathf.Abs(amount);

            if (_currentHitPoints <= 0)
            {
                HandleDestroyed();
            }
            else
            {
                UpdateVisuals();
            }
        }

        private void HandleDestroyed()
        {
            Destroyed?.Invoke(this);

            if (ServiceLocator.TryResolve(out GameManager manager))
            {
                manager.AddScore(scoreValue);
            }

            if (destroyEffect != null)
            {
                var effect = Instantiate(destroyEffect, transform.position, Quaternion.identity);
                effect.Play();
            }

            gameObject.SetActive(false);
        }

        private void UpdateVisuals()
        {
            if (_renderer == null || damageGradient == null)
            {
                return;
            }

            var t = Mathf.InverseLerp(0, maxHitPoints, _currentHitPoints);
            _renderer.color = damageGradient.Evaluate(t);
        }

        public void Configure(int hitPoints, int score, Gradient gradient, float powerUpChance = 0.1f)
        {
            maxHitPoints = Mathf.Max(1, hitPoints);
            _currentHitPoints = maxHitPoints;
            scoreValue = Mathf.Max(10, score);
            _powerUpChance = Mathf.Clamp01(powerUpChance);


            if (gradient != null)
            {
                damageGradient = gradient;
            }

            UpdateVisuals();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.collider.TryGetComponent(out BallController _))
            {
                ApplyDamage(1);
            }
        }

        public void OnSpawned()
        {
            Initialize();
        }

        public void OnDespawned()
        {
            gameObject.SetActive(false);
        }
    }
}