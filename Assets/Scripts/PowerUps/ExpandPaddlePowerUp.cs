using System.Collections;
using Acrcanoid.Entities;
using UnityEngine;

namespace Acrcanoid.PowerUps
{
    public sealed class ExpandPaddlePowerUp : PowerUpBase
    {
        public float widthMultiplier = 1.5f;
        public float duration = 8f;

        private Coroutine _routine;

        protected override void ApplyEffect(PaddleController paddle)
        {
            if (_routine != null)
            {
                StopCoroutine(_routine);
            }

            _routine = StartCoroutine(EffectRoutine(paddle));
        }

        private IEnumerator EffectRoutine(PaddleController paddle)
        {
            var originalWidth = paddle.CurrentWidth;
            paddle.ApplyWidthMultiplier(widthMultiplier);
            yield return new UnityEngine.WaitForSeconds(duration);
            paddle.SetWidth(originalWidth);
            _routine = null;
        }
    }
}