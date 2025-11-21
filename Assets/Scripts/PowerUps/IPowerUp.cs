using Acrcanoid.Entities;

namespace Acrcanoid.PowerUps
{
    public interface IPowerUp
    {
        void Activate(PaddleController paddle);
    }
}