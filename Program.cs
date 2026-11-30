using System.Security.Cryptography.X509Certificates;

public class GameTimer
{
    private int seconds;
    public event Action? TimeUp;
    public GameTimer(int seconds)
    {
        this.seconds = seconds;
    }
    public void Tick()
    {
        seconds--;
        Console.WriteLine($"{seconds} left");
        if (seconds == 0)
        {
            TimeUp?.Invoke();
        }
    }
}
public class Weapon
{
    public Func<int, int>? DamageModifier;

    public int Attack(int baseDamage)
    {
        if (DamageModifier != null)
        {
            return DamageModifier(baseDamage);
        }
        return baseDamage;
    }
}
public class Monster
{
    public string Name { get; }
    public int HP { get; private set; }
    public event Action<string>? Died;

    public Monster(string name, int hp)
    {
        Name = name;
        HP = hp;
    }

    public void TakeDamage(int damage)
    {
        HP = Math.Max(0, HP - damage);
        Console.WriteLine($"{Name} recieved {damage} damage");
        if (HP == 0)
        {
            Died?.Invoke(Name);
        }
    }
}
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== 4 ===");
        GameTimer timer = new GameTimer(3);
        timer.TimeUp += () => Console.WriteLine("Time is up");
        timer.Tick();
        timer.Tick();
        timer.Tick();
        Console.WriteLine("=== 5 ===");
        Weapon sword = new Weapon();

        sword.DamageModifier = dmg => dmg * 2;
        Console.WriteLine(sword.Attack(10));
        sword.DamageModifier = dmg => dmg + 5;
        Console.WriteLine(sword.Attack(10));

        Console.WriteLine("=== 6 ===");
        Monster goblin = new Monster("Goblin", 30);
        goblin.Died += OnDeathLog;
        goblin.Died += OnDeathXP;

        goblin.TakeDamage(15);
        goblin.TakeDamage(20);

        Console.WriteLine("=== 7 ===");
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        List<int> evenNumbers = Filter(numbers, n => n % 2 == 0);

        Console.WriteLine("Even numbers: " + string.Join(", ", evenNumbers));
        List<int> greaterThan5 = Filter(numbers, n => n > 5);
        Console.WriteLine("Greater than 5: " + string.Join(", ", greaterThan5));
    }

    public static void OnDeathLog(string name) => Console.WriteLine($"[Log] Monster {name} is dead!");
    public static void OnDeathXP(string name) => Console.WriteLine($"[XP] +50XP for {name}!");

    public static List<int> Filter(List<int> numbers, Predicate<int> condition)
    {
        List<int> result = new List<int>();
        foreach (int number in numbers)
        {
            if (condition(number))
            {
                result.Add(number);
            }
        }
        return result;
    }
}
