using Acrcanoid.Core;
using UnityEngine;

namespace Acrcanoid.Entities
{

    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]

    public sealed class PaddleController : GameEntity
    {
        [SerializeField] private float mooveSpeed = 14f;
        [SerializeField] private float boundaryPadding = 0.6f;
        [SerializeField] private Camera gameplayCamera;
        [SerializeField] private float minWidth = 1.5f;
        [SerializeField] private float maxWidth = 4f;

        private Rigidbody2D _rigidbody;
        private BoxCollider2D _colider;
        private Vector3 _initialPosition;
        private float _initialWidth;

        public float CurrentWidth
        {
            get
            {
                return _colider.size.x;
            }
        }

        protected override void OnInitialize()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _colider = GetComponent<BoxCollider2D>();
            _initialPosition = transform.position;
            _initialWidth = _colider.size.x;
        }

        protected override void OnReset()
        {
            transform.position = _initialPosition;
            SetWidth(_initialWidth);
            _rigidbody.velocity = Vector2.zero;
        }

        private void Update()
        {
            if (!IsInitialized)
            {
                return;
            }

            var pointerActive = TryGetPointerWorldPosition(out var worldPos);

            if (pointerActive)
            {
                MoveTowards(worldPos.x);
            }
            else
            {
                var axis = Input.GetAxisRaw("Horizontal");
                MoveTowards(transform.position.x + axis * mooveSpeed * Time.deltaTime);
            }
        }

        private bool TryGetPointerWorldPosition(out Vector3 world)
        {
            if (gameplayCamera == null)
            {
                gameplayCamera = Camera.main;
            }

            if (Input.touchCount > 0)
            {
                world = gameplayCamera.ScreenToWorldPoint(Input.GetTouch(0).position);
                return true;
            }

            if (Input.GetMouseButton(0))
            {
                world = gameplayCamera.ScreenToWorldPoint(Input.mousePosition);
                return true;
            }

            world = default;
            return false;
        }

        private void MoveTowards(float targetX)
        {
            var posirion = transform.position;
            posirion.x = Mathf.Lerp(posirion.x, targetX, mooveSpeed * Time.deltaTime);
            posirion.x = ClampToCameraBounds(posirion.x);
            transform.position = posirion;
        }

        private float ClampToCameraBounds(float targetX)
        {
            if (gameplayCamera == null)
            {
                return targetX;
            }

            var min = gameplayCamera.ViewportToWorldPoint(new Vector3(0f, 0f, 0f)).x + boundaryPadding;
            var max = gameplayCamera.ViewportToWorldPoint(new Vector3(1f, 0f, 0f)).x - boundaryPadding;
            return Mathf.Clamp(targetX, min, max);
        }

        public void SetWidth(float newWidth)
        {
            var clamped = Mathf.Clamp(newWidth, minWidth, maxWidth);
            _colider.size = new Vector2(clamped, _colider.size.y);
            var localScale = transform.localScale;
            localScale.x = clamped / _initialWidth;
            transform.localScale = localScale;
        }

        public void ApplyWidthMultiplier(float multiplier)
        {
            SetWidth(CurrentWidth * multiplier);
        }
    }
}