using System;
using Acrcanoid.Core;
using UnityEngine;

namespace Acrcanoid.Entities
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class BallController : GameEntity
    {
        [SerializeField] private float initialSpeed = 7f;
        [SerializeField] private float maxSpeed = 14f;
        [SerializeField] private float speedStep = 0.2f;
        [SerializeField] private Vector2 initialDirection = new(0.5f, 1f);
        [SerializeField] private float deathThresholdY = -6f;
        [SerializeField] private float minHorizontalComponent = 0.2f;
        [SerializeField] private float minVerticalComponent = 0.4f;
        [SerializeField] private float minNormalComponent = 0.2f;

        private Rigidbody2D _rigidbody;
        private PaddleController _paddle;
        private Vector3 _paddleOffset;
        private bool _isLaunched;
        private float _currentSpeed;

        public event Action<BallController> BallLost;

        public bool IsLaunched
        {
            get
            {
                return _isLaunched;
            }
        }

        public float CurrentSpeed
        {
            get
            {
                return _currentSpeed;
            }
        }

        protected override void OnInitialize()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _currentSpeed = initialSpeed;
            _rigidbody.isKinematic = true;
        }

        protected override void OnReset()
        {
            _rigidbody.velocity = Vector2.zero;
            _rigidbody.isKinematic = true;
            _isLaunched = false;
            _currentSpeed = initialSpeed;
        }

        private void Update()
        {
            if (!IsInitialized)
            {
                return;
            }

            if (!_isLaunched && _paddle != null)
            {
                transform.position = _paddle.transform.position + _paddleOffset;
            }

            if (!_isLaunched && Input.GetKeyDown(KeyCode.Space))
            {
                Launch();
            }

            if (!_isLaunched && (Input.GetMouseButtonDown(0) || Input.touchCount > 0))
            {
                Launch();
            }

            if (_isLaunched && transform.position.y < deathThresholdY)
            {
                HandleBallLost();
            }
        }

        private void FixedUpdate()
        {
            if (_isLaunched && _rigidbody.velocity.sqrMagnitude > 0.01f)
            {
                _rigidbody.velocity = _rigidbody.velocity.normalized * _currentSpeed;
            }
        }

        public void AttachTo(PaddleController paddle, Vector3 offset)
        {
            _paddle = paddle;
            _paddleOffset = offset;
            ResetEntity();
            transform.position = paddle.transform.position + offset;
        }

        public void Launch()
        {
            if (_isLaunched)
            {
                return;
            }

            LaunchWithDirection(initialDirection); // ??
        }

        public void LaunchWithDirection(Vector2 direction)
        {
            _isLaunched = true;
            _rigidbody.isKinematic = false;
            _rigidbody.velocity = direction.normalized * _currentSpeed;
            GameEvents.RaiseBallLaunched();
        }

        public void IncreaseSpeed(float bonus)
        {
            _currentSpeed = Mathf.Clamp(_currentSpeed + bonus, initialSpeed, maxSpeed);
        }

        private void HandleBallLost()
        {
            if (!gameObject.activeSelf)
            {
                return;
            }

            BallLost?.Invoke(this);
            gameObject.SetActive(false);
        }

        public void TriggerDeathZoneHit()
        {
            HandleBallLost();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            var contact = collision.GetContact(0);
            if (collision.collider.TryGetComponent(out PaddleController paddle))
            {
                ReflectFromPaddle(paddle, contact.point);
            }
            else
            {
                ReflectFromSurface(contact.normal);
            }
        }

        private void ReflectFromPaddle(PaddleController paddle, Vector2 contactPoint)
        {
            var paddlePos = paddle.transform.position;
            var halfWidth = paddle.CurrentWidth * 0.5f;
            var offset = Mathf.Clamp((contactPoint.x - paddlePos.x) / halfWidth, -1f, 1f);
            var direction = new Vector2(offset, 1f);
            direction = EnforceMinimumComponents(direction);
            _rigidbody.velocity = direction.normalized * _currentSpeed;
            IncreaseSpeed(speedStep);
        }

        private void ReflectFromSurface(Vector2 normal)
        {
            if (_rigidbody.velocity.sqrMagnitude <= 0.0001f)
            {
                return;
            }

            var incoming = _rigidbody.velocity.normalized;
            var reflected = Vector2.Reflect(incoming, normal).normalized;
            reflected = EnforceMinimumComponents(reflected);
            reflected = EnsureMovingAway(reflected, normal);
            _rigidbody.velocity = reflected * _currentSpeed;
        }

        private Vector2 EnforceMinimumComponents(Vector2 direction)
        {
            var x = direction.x;
            var y = direction.y;

            if (Mathf.Abs(x) < minHorizontalComponent)
            {
                x = minHorizontalComponent * Mathf.Sign(x == 0f ? UnityEngine.Random.Range(-1f, 1f) : x);
            }

            if (Mathf.Abs(y) < minVerticalComponent)
            {
                y = minVerticalComponent * Mathf.Sign(y == 0f ? UnityEngine.Random.Range(-1f, 1f) : y);
            }

            var corrected = new Vector2(x, y).normalized;
            return corrected;
        }

        private Vector2 EnsureMovingAway(Vector2 direction, Vector2 normal)
        {
            if (normal == Vector2.zero)
            {
                return direction.normalized;
            }

            normal.Normalize();
            var dot = Vector2.Dot(direction, normal);
            if (dot >= -minNormalComponent)
            {
                direction -= normal * (dot + minNormalComponent);
                dot = Vector2.Dot(direction, normal);
                if (dot >= -0.001f)
                {
                    direction = -normal;
                }
            }

            return direction.normalized;
        }

        public BallController SpawnClone()
        {
            var clone = Instantiate(this, transform.position, Quaternion.identity);
            clone.Initialize();
            clone.LaunchWithDirection(Quaternion.Euler(0, 0, UnityEngine.Random.Range(-20f, 20f)) * _rigidbody.velocity);
            return clone;
        }
    }
}