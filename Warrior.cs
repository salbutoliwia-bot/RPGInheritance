public class Warrior : Character
{
    public Warrior(string name, int health, int attackPower)
        : base(name, health, attackPower) { }

    public override void Attack(Character target)
    {
        int damage = AttackPower + 5;
        Console.WriteLine($"{Name} uderza mieczem za {damage} obrażeń.");
        target.TakeDamage(damage);
    }
}
