using System;

abstract class GameCharacter
{
    public string Name { get; set; }
    public int Health { get; set; }
    public int Damage { get; set; }

    public abstract GameCharacter Clone();

    public void ShowInfo()
    {
        Console.WriteLine($"Name: {Name}, Health: {Health}, Damage: {Damage}");
    }
}

class Enemy : GameCharacter
{
    public override GameCharacter Clone()
    {
        return (GameCharacter)this.MemberwiseClone();
    }
}

class Program
{
    static void Main(string[] args)
    {
        Enemy baseEnemy = new Enemy
        {
            Name = "Orc",
            Health = 100,
            Damage = 20
        };

        Enemy enemy1 = (Enemy)baseEnemy.Clone();
        enemy1.Health = 120;

        Enemy enemy2 = (Enemy)baseEnemy.Clone();
        enemy2.Damage = 30;

        Enemy enemy3 = (Enemy)baseEnemy.Clone();
        enemy3.Name = "Elite Orc";
        enemy3.Health = 150;
        enemy3.Damage = 40;

        Console.WriteLine("Base Enemy:");
        baseEnemy.ShowInfo();

        Console.WriteLine("\nEnemy 1:");
        enemy1.ShowInfo();

        Console.WriteLine("\nEnemy 2:");
        enemy2.ShowInfo();

        Console.WriteLine("\nEnemy 3:");
        enemy3.ShowInfo();
    }
}
