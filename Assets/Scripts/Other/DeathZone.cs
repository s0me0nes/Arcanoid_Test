using Acrcanoid.Entities;
using UnityEngine;

namespace Acrcanoid.Environment
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class DeathZone : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.TryGetComponent(out BallController ball))
            {
                ball.TriggerDeathZoneHit(); // deactivated?
            }
        }
    }
}