namespace HR;

public class Tester : Employee
{
    public string TestType { get; set; }

    public Tester(string name, int id, double salary, string testType)
        : base(name, id, salary)
    {
        TestType = testType;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"[TESTER]    ID: {Id} | {Name} | Pensja: {Salary:F2} zł | Typ testów: {TestType} | Bonus: {CalculateBonus():F2} zł");
    }

    public override double CalculateBonus()
    {
        return Salary * 0.08;
    }
}