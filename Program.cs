class Program
{
    static void Main()
    {
        Character player = new Warrior("Conan", 100, 15);
        Enemy enemy = new Enemy("Goblin", 80, 10);

        Console.WriteLine("Start walki!");

        while (player.Health > 0 && enemy.Health > 0)
        {
            Console.WriteLine();
            player.Attack(enemy);

            if (enemy.Health <= 0)
                break;

            enemy.Attack(player);
            Console.WriteLine($"{player.Name} ma teraz {player.Health} HP.");
        }

        Console.WriteLine();

        if (player.Health > 0)
            Console.WriteLine("Wygrał gracz!");
        else
            Console.WriteLine("Wygrał przeciwnik!");
    }
}
