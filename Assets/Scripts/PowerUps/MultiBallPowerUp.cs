using Acrcanoid.Entities;
using UnityEngine;

namespace Acrcanoid.PowerUps
{
    public sealed class MultiBallPowerUp : PowerUpBase
    {
        [SerializeField] private int aditionalsBalls = 2;
        [SerializeField] private float spreadAngle = 35f;

        protected override void ApplyEffect(PaddleController paddle)
        {
            if (aditionalsBalls <= 0)
            {
                return;
            }

            var step = aditionalsBalls == 1 ? 0f : spreadAngle / (aditionalsBalls - 1);

            for (var i = 0; i < aditionalsBalls; i++)
            {
                var angle = -spreadAngle * 0.5f + step * i;
                var direction = Quaternion.Euler(0, 0, angle) * Vector2.up;
                GameManager.SpawnAdditionalBall(transform.position, direction);
            }
        }
    }
}