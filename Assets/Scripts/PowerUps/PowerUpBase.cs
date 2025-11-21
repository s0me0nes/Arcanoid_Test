using Acrcanoid.Core;
using Acrcanoid.Entities;
using UnityEngine;

namespace Acrcanoid.PowerUps
{
    [RequireComponent(typeof(Collider2D))]
    public abstract class PowerUpBase : MonoBehaviour, IPowerUp, IPoolable //**Доп
    {
        [SerializeField] private float fallSpeed = 2.5f;
        [SerializeField] private AudioClip collectClip;

        protected GameManager GameManager { get; private set; }
        protected PaddleController Paddle { get; private set; }

        protected virtual void Awake()
        {
            GameManager = ServiceLocator.Resolve<GameManager>();
        }

        protected virtual void OnEnable()
        {
            var collider = GetComponent<Collider2D>();
            collider.isTrigger = true;
        }

        private void Update()
        {
            transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.TryGetComponent(out PaddleController paddle))
            {
                return;
            }

            Paddle = paddle;
            Activate(paddle);
            OnCollected();
        }

        public void Activate(PaddleController paddle)
        {
            ApplyEffect(paddle);
        }

        protected abstract void ApplyEffect(PaddleController paddle);

        protected virtual void OnCollected()
        {
            if (collectClip != null)
            {
                AudioSource.PlayClipAtPoint(collectClip, transform.position);
            }

            gameObject.SetActive(false);
        }

        public bool IsActive
        {
            get
            {
                return gameObject.activeSelf;
            }
        }

        public void OnSpawned()
        {
            gameObject.SetActive(true);
        }

        public void OnDespawned()
        {
            gameObject.SetActive(false);
        }
    }
}