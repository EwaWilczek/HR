namespace HR;

public class Analyst : Employee
{
    public string Tools { get; set; }

    public Analyst(string name, int id, double salary, string tools)
        : base(name, id, salary)
    {
        Tools = tools;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"[ANALYST]   ID: {Id} | {Name} | Pensja: {Salary:F2} zł | Narzędzia: {Tools} | Bonus: {CalculateBonus():F2} zł");
    }

    public override double CalculateBonus()
    {
        return Salary * 0.12;
    }
}