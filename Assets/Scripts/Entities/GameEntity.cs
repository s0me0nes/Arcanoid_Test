using UnityEngine;

namespace Acrcanoid.Entities
{
    public abstract class GameEntity : MonoBehaviour, IGameEntity
    {
        public bool IsInitialized { get; private set; }

        public void Initialize()
        {
            if (IsInitialized)
            {
                return;
            }

            OnInitialize();
            IsInitialized = true;
        }

        public void ResetEntity()
        {
            OnReset();
        }

        protected abstract void OnInitialize();
        protected abstract void OnReset();
    }
}

