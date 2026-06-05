namespace HR;

public class Manager : Employee
{
    public int TeamSize { get; set; }

    public Manager(string name, int id, double salary, int teamSize)
        : base(name, id, salary)
    {
        TeamSize = teamSize;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"[MANAGER]   ID: {Id} | {Name} | Pensja: {Salary:F2} zł | Zespół: {TeamSize} osób | Bonus: {CalculateBonus():F2} zł");
    }

    public override double CalculateBonus()
    {
        return Salary * 0.20;
    }
}