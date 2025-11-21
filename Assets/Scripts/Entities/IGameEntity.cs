namespace Acrcanoid.Entities
{
    public interface IGameEntity
    {
        bool IsInitialized { get; }
        void Initialize();

        void ResetEntity();
    }
}