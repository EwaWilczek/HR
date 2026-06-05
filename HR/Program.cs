namespace HR;

class Program
{
    static void Main()
    {
        List<Employee> employees = new List<Employee>
        {
            new Manager("Anna Kowalska", 1, 8000, 5),
            new Designer("Piotr Nowak", 2, 6000, "UI/UX"),
            new Tester("Maria Wiśniewska", 3, 5500, "Automatyczny"),
            new Analyst("Tomasz Zielinski", 4, 7000, "Excel, SQL, Power BI"),
            new Manager("Katarzyna Lis", 5, 9000, 10),
            new Designer("Jan Wójcik", 6, 5800, "Grafika 3D")
        };

        Console.WriteLine("===== SYSTEM HR - Lista pracowników =====\n");

        foreach (Employee emp in employees)
        {
            emp.ShowInfo(); // polimorfizm w akcji!
        }

        Console.WriteLine($"\nLiczba pracowników: {employees.Count}");
        Console.WriteLine($"Suma bonusów: {employees.Sum(e => e.CalculateBonus()):F2} zł");

        Console.WriteLine("\nNaciśnij dowolny klawisz...");
        Console.ReadKey();
    }
}