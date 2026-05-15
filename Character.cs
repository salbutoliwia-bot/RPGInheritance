public abstract class Character
{
    public string Name { get; }
    public int Health { get; protected set; }
    public int AttackPower { get; }

    protected Character(string name, int health, int attackPower)
    {
        Name = name;
        Health = health;
        AttackPower = attackPower;
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        if (Health < 0)
            Health = 0;
    }

    public abstract void Attack(Character target);
}
