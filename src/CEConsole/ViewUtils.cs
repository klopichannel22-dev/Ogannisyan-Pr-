using libCompEmp;

namespace CEConsole;

public static class ViewUtils
{
    public static void PrintHeader(string title)
    {
        Console.Clear();
        Console.WriteLine(new string('=', 50));
        Console.WriteLine($"  {title}");
        Console.WriteLine(new string('=', 50));
    }

    public static void PrintCompanyInfo(Company company)
    {
        Console.WriteLine($"[ID: {company.Id}] {company.Name} (сотрудников: {company.Employees.Count})");
        foreach (var e in company.Employees)
        {
            Console.WriteLine($"   [Emp.ID: {e.Id}] {e.Name} -> Компания:[{company.Name}]");
        }
    }

    public static void PrintEmployeeInfo(Employee employee)
    {
        Console.WriteLine($"[Emp.ID: {employee.Id}] {employee.Name} (CompanyID: {employee.CompanyId})");
    }

    public static void PrintSeparator() => Console.WriteLine(new string('-', 50));

    public static void PrintMessage(string message) => Console.WriteLine(message);

    public static void PrintError(string message)
    {
        var old = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[ОШИБКА] {message}");
        Console.ForegroundColor = old;
    }
}