namespace ConsoleApp2
{
    public interface IUsable
    {
        void Use(IDamageable target);
    }

    public interface IDamageable
    {
        void TakeDamage(int amount);
        bool IsAlive { get; }
    }
}