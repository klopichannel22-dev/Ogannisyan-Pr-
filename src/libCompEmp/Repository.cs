namespace libCompEmp;

public class Repository : IRepository
{
    private CEFactory? _factory;
    public ApplicationContext Context { get; }

    public Repository(ApplicationContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void FactoryRegistration(CEFactory factory)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    // ---------- Companies ----------
    public Company? AddCompany(string companyName)
    {
        if (_factory is null) return null;
        if (string.IsNullOrWhiteSpace(companyName)) return null;
        return _factory.CreateCompany(companyName);
    }

    public int AddCompanies(List<Company> companieslist)
    {
        if (companieslist is null) throw new ArgumentNullException(nameof(companieslist));
        Context.Companies.Clear();
        foreach (var c in companieslist)
            Context.Companies.Add(c);
        return companieslist.Count;
    }

    public Company? UpdateCompany(Company company)
    {
        if (company is null) throw new ArgumentNullException(nameof(company));
        if (string.IsNullOrWhiteSpace(company.Name))
            throw new ArgumentException("Company name cannot be empty.");

        var existing = Context.Companies.FirstOrDefault(c => c.Id == company.Id);
        if (existing is null) return null;

        existing.Name = company.Name;
        return existing;
    }

    public void RemoveCompany(Company company)
    {
        if (company is null) return;
        foreach (var employee in company.Employees)
        {
            employee.Company = null;
        }
        company.Employees.Clear();
        Context.Companies.Remove(company);
    }

    public IEnumerable<Company> GetCompanies() => Context.Companies.ToList();

    public Company? GetCompany(int id)
    {
        if (id <= 0) return null;
        return Context.Companies.FirstOrDefault(c => c.Id == id);
    }

    // ---------- Employees ----------
    public Employee? AddEmployee(string employeeName, Company company)
    {
        if (_factory is null) return null;
        if (company is null) return null;
        if (string.IsNullOrWhiteSpace(employeeName)) return null;
        return _factory.CreateEmployee(employeeName, company);
    }

    public Employee? AddEmployee(string employeeName, int companyId)
    {
        if (_factory is null) return null;
        if (companyId <= 0) return null;
        var company = GetCompany(companyId);
        if (company is null) return null;
        return _factory.CreateEmployee(employeeName, company);
    }

    public int AddEmployees(List<Employee> emplist, Company company)
    {
        if (company is null) throw new ArgumentNullException(nameof(company));
        if (emplist is null) throw new ArgumentNullException(nameof(emplist));

        company.Employees.Clear();
        foreach (var e in emplist)
        {
            e.Company = company;
            e.CompanyId = company.Id;
            company.Employees.Add(e);
        }
        return emplist.Count;
    }

    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        if (employee is null) throw new ArgumentNullException(nameof(employee));
        if (company is null) throw new ArgumentNullException(nameof(company));

        var existing = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
        if (existing is null) return null;

        existing.Name = employee.Name;
        return existing;
    }

    public void RemoveEmployee(Employee employee, Company company)
    {
        if (employee is null || company is null) return;
        company.Employees.Remove(employee);
    }

    public IEnumerable<Employee> GetEmployees(Company company)
    {
        if (company is null) return Enumerable.Empty<Employee>();
        return company.Employees.ToList();
    }

    public Employee? GetEmployee(int employeeId, int companyId)
    {
        if (employeeId <= 0 || companyId <= 0) return null;
        var company = GetCompany(companyId);
        if (company is null) return null;
        return company.Employees.FirstOrDefault(e => e.Id == employeeId);
    }
}