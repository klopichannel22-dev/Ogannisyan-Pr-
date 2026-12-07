using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly Repository _repo;

    public Menu()
    {
        _repo = AppContextInitializer.CreateRepository();
    }

    public void Run()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Менеджмент компаний и сотрудников");
            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр данных");
            Console.WriteLine("4. Очистка всех данных");
            Console.WriteLine("5. Выход");
            Console.Write("\nВыберите пункт: ");

            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1": CompaniesMenu(); break;
                case "2": EmployeesMenu(); break;
                case "3": ShowAllData(); break;
                case "4": ClearAll(); break;
                case "5": return;
                default: ViewUtils.PrintError("Некорректный пункт меню."); Pause(); break;
            }
        }
    }

    private void CompaniesMenu()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Управление компаниями");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Показать список компаний");
            Console.WriteLine("3. Обновить компанию");
            Console.WriteLine("4. Удалить компанию");
            Console.WriteLine("5. Назад");
            Console.Write("\nВыберите пункт: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    var name = ConsoleInput.ReadString("Название компании: ");
                    if (string.IsNullOrEmpty(name))
                    {
                        ViewUtils.PrintError("Название не может быть пустым.");
                        Pause();
                        break;
                    }
                    var c = _repo.AddCompany(name);
                    if (c is null)
                        ViewUtils.PrintError("Не удалось создать компанию.");
                    else
                        ViewUtils.PrintMessage($"Компания '{c.Name}' создана (ID={c.Id}).");
                    Pause();
                    break;

                case "2":
                    ViewUtils.PrintHeader("Список компаний");
                    var companies = _repo.GetCompanies().ToList();
                    foreach (var co in companies)
                        ViewUtils.PrintCompanyInfo(co);
                    if (companies.Count == 0)
                        ViewUtils.PrintMessage("Компаний нет.");
                    Pause();
                    break;

                case "3":
                    var updId = ConsoleInput.ReadInt("ID компании для обновления: ");
                    var upd = _repo.GetCompany(updId);
                    if (upd is null)
                    {
                        ViewUtils.PrintError("Компания не найдена.");
                        Pause();
                        break;
                    }
                    var newName = ConsoleInput.ReadString($"Новое название (текущее: {upd.Name}): ");
                    if (string.IsNullOrEmpty(newName))
                    {
                        ViewUtils.PrintError("Название не может быть пустым.");
                        Pause();
                        break;
                    }
                    upd.Name = newName;
                    var result = _repo.UpdateCompany(upd);
                    ViewUtils.PrintMessage(result is null ? "Не удалось обновить." : "Компания обновлена.");
                    Pause();
                    break;

                case "4":
                    var delId = ConsoleInput.ReadInt("ID компании для удаления: ");
                    var del = _repo.GetCompany(delId);
                    if (del is null)
                    {
                        ViewUtils.PrintError("Компания не найдена.");
                        Pause();
                        break;
                    }
                    if (!ConsoleInput.Confirm($"Удалить компанию '{del.Name}' и всех её сотрудников? (y/n): "))
                    {
                        ViewUtils.PrintMessage("Действие отменено.");
                        Pause();
                        break;
                    }
                    _repo.RemoveCompany(del);
                    ViewUtils.PrintMessage("Компания удалена.");
                    Pause();
                    break;

                case "5":
                    return;

                default:
                    ViewUtils.PrintError("Некорректный пункт.");
                    Pause();
                    break;
            }
        }
    }

    private void EmployeesMenu()
    {
        while (true)
        {
            ViewUtils.PrintHeader("Управление сотрудниками");
            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Показать сотрудников");
            Console.WriteLine("3. Обновить сотрудника");
            Console.WriteLine("4. Удалить сотрудника");
            Console.WriteLine("5. Назад");
            Console.Write("\nВыберите пункт: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    var companyId = ConsoleInput.ReadInt("ID компании: ");
                    var company = _repo.GetCompany(companyId);
                    if (company is null)
                    {
                        ViewUtils.PrintError("Компания не найдена.");
                        Pause();
                        break;
                    }
                    var empName = ConsoleInput.ReadString("Имя сотрудника: ");
                    if (string.IsNullOrEmpty(empName))
                    {
                        ViewUtils.PrintError("Имя не может быть пустым.");
                        Pause();
                        break;
                    }
                    var emp = _repo.AddEmployee(empName, company);
                    if (emp is null)
                        ViewUtils.PrintError("Не удалось создать сотрудника.");
                    else
                        ViewUtils.PrintMessage($"Сотрудник '{emp.Name}' создан (ID={emp.Id}).");
                    Pause();
                    break;

                case "2":
                    var listId = ConsoleInput.ReadInt("ID компании: ");
                    var listCo = _repo.GetCompany(listId);
                    if (listCo is null)
                    {
                        ViewUtils.PrintError("Компания не найдена.");
                        Pause();
                        break;
                    }
                    ViewUtils.PrintHeader($"Сотрудники компании '{listCo.Name}'");
                    var emps = _repo.GetEmployees(listCo).ToList();
                    foreach (var e in emps)
                        ViewUtils.PrintEmployeeInfo(e);
                    if (emps.Count == 0)
                        ViewUtils.PrintMessage("Сотрудников нет.");
                    Pause();
                    break;

                case "3":
                    var uCoId = ConsoleInput.ReadInt("ID компании: ");
                    var uCo = _repo.GetCompany(uCoId);
                    if (uCo is null)
                    {
                        ViewUtils.PrintError("Компания не найдена.");
                        Pause();
                        break;
                    }
                    var uEmpId = ConsoleInput.ReadInt("ID сотрудника: ");
                    var uEmp = _repo.GetEmployee(uEmpId, uCoId);
                    if (uEmp is null)
                    {
                        ViewUtils.PrintError("Сотрудник не найден.");
                        Pause();
                        break;
                    }
                    var newEName = ConsoleInput.ReadString($"Новое имя (текущее: {uEmp.Name}): ");
                    if (string.IsNullOrEmpty(newEName))
                    {
                        ViewUtils.PrintError("Имя не может быть пустым.");
                        Pause();
                        break;
                    }
                    uEmp.Name = newEName;
                    var updRes = _repo.UpdateEmployee(uEmp, uCo);
                    ViewUtils.PrintMessage(updRes is null ? "Не удалось обновить." : "Сотрудник обновлён.");
                    Pause();
                    break;

                case "4":
                    var dCoId = ConsoleInput.ReadInt("ID компании: ");
                    var dCo = _repo.GetCompany(dCoId);
                    if (dCo is null)
                    {
                        ViewUtils.PrintError("Компания не найдена.");
                        Pause();
                        break;
                    }
                    var dEmpId = ConsoleInput.ReadInt("ID сотрудника: ");
                    var dEmp = _repo.GetEmployee(dEmpId, dCoId);
                    if (dEmp is null)
                    {
                        ViewUtils.PrintError("Сотрудник не найден.");
                        Pause();
                        break;
                    }
                    if (!ConsoleInput.Confirm($"Удалить сотрудника '{dEmp.Name}'? (y/n): "))
                    {
                        ViewUtils.PrintMessage("Действие отменено.");
                        Pause();
                        break;
                    }
                    _repo.RemoveEmployee(dEmp, dCo);
                    ViewUtils.PrintMessage("Сотрудник удалён.");
                    Pause();
                    break;

                case "5":
                    return;

                default:
                    ViewUtils.PrintError("Некорректный пункт.");
                    Pause();
                    break;
            }
        }
    }

    private void ShowAllData()
    {
        ViewUtils.PrintHeader("Просмотр данных");
        var companies = _repo.GetCompanies().ToList();
        Console.WriteLine($"Всего компаний: {companies.Count}\n");
        foreach (var c in companies)
            ViewUtils.PrintCompanyInfo(c);
        if (companies.Count == 0)
            ViewUtils.PrintMessage("Данных нет.");
        Pause();
    }

    private void ClearAll()
    {
        ViewUtils.PrintHeader("Очистка всех данных");
        if (!ConsoleInput.Confirm("Вы уверены, что хотите удалить ВСЕ данные? (y/n): "))
        {
            ViewUtils.PrintMessage("Действие отменено.");
            Pause();
            return;
        }
        _repo.Context.Companies.Clear();
        ViewUtils.PrintMessage("Все данные очищены.");
        Pause();
    }

    private static void Pause()
    {
        Console.WriteLine("\nНажмите Enter для продолжения...");
        Console.ReadLine();
    }
}