namespace HR;

public class Designer : Employee
{
    public string Specialization { get; set; }

    public Designer(string name, int id, double salary, string specialization)
        : base(name, id, salary)
    {
        Specialization = specialization;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"[DESIGNER]  ID: {Id} | {Name} | Pensja: {Salary:F2} zł | Spec: {Specialization} | Bonus: {CalculateBonus():F2} zł");
    }

    public override double CalculateBonus()
    {
        return Salary * 0.10;
    }
}