using System;

namespace ConsoleApp2
{
    abstract class Item : IUsable
    {
        public string Name { get; protected set; }
        public bool IsConsumable { get; protected set; }
        public int DamageBonus { get; protected set; }

        public abstract void Use(IDamageable target);
    }

    class HealthPotion : Item
    {
        public HealthPotion()
        {
            Name = "Health Potion";
            IsConsumable = true;
        }

        public override void Use(IDamageable target)
        {
            if (target is Character c)
                c.Heal(30);
        }
    }

    class Sword : Item
    {
        public Sword()
        {
            Name = "Sword";
            DamageBonus = 10;
            IsConsumable = false;
        }

        public override void Use(IDamageable target)
        {
            if (target is Character c)
                c.Equip(this);
        }
    }

    class Bomb : Item
    {
        public Bomb()
        {
            Name = "Bomb";
            IsConsumable = true;
        }

        public override void Use(IDamageable target)
        {
            Console.WriteLine("💣 Bomb explodes!");
            target.TakeDamage(25);
        }
    }
}