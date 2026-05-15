public class Enemy : Character
{
    public Enemy(string name, int health, int attackPower)
        : base(name, health, attackPower) { }

    public override void Attack(Character target)
    {
        Console.WriteLine($"{Name} atakuje za {AttackPower} obrażeń.");
        target.TakeDamage(AttackPower);
    }

    public new void TakeDamage(int dmg)
    {
        base.TakeDamage(dmg);
        Console.WriteLine($"{Name} ma teraz {Health} HP.");
    }
}
