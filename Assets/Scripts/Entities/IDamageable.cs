namespace Acrcanoid.Entities
{
    public interface IDamageable
    {
        int HitPoints { get; }
        void ApplyDamage(int amount);
    }
}