public class Archer : Character
{
    public Archer(string name, int health, int attackPower)
        : base(name, health, attackPower) { }

    public override void Attack(Character target)
    {
        int damage = AttackPower;

        if (Random.Shared.Next(1, 101) <= 20)
        {
            damage *= 2;
            Console.WriteLine($"{Name} trafia krytycznie!");
        }

        Console.WriteLine($"{Name} strzela za {damage} obrażeń.");
        target.TakeDamage(damage);
    }
}
