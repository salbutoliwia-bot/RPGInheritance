public class Mage : Character
{
    public Mage(string name, int health, int attackPower)
        : base(name, health, attackPower) { }

    public override void Attack(Character target)
    {
        int bonus = Random.Shared.Next(1, 11);
        int damage = AttackPower + bonus;
        Console.WriteLine($"{Name} rzuca zaklęcie za {damage} obrażeń.");
        target.TakeDamage(damage);
    }
}
