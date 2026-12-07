namespace libCompEmp;

public class CEFactory : IDisposable
{
    private readonly Repository _repo;
    private bool _disposed;

    public CEFactory(Repository repository)
    {
        _repo = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Company CreateCompany(string companyName)
    {
        ThrowIfDisposed();
        if (string.IsNullOrWhiteSpace(companyName))
            throw new ArgumentException("Company name cannot be empty.", nameof(companyName));

        int newId = _repo.Context.Companies.Count == 0
            ? 1
            : _repo.Context.Companies.Max(c => c.Id) + 1;

        var company = new Company(companyName, newId);
        _repo.Context.Companies.Add(company);
        return company;
    }

    public Employee? CreateEmployee(string employeeName, int companyId)
    {
        ThrowIfDisposed();
        var company = _repo.Context.Companies.FirstOrDefault(c => c.Id == companyId);
        if (company is null) return null;
        return CreateEmployee(employeeName, company);
    }

    public Employee? CreateEmployee(string employeeName, Company company)
    {
        ThrowIfDisposed();
        if (company is null) return null;
        if (string.IsNullOrWhiteSpace(employeeName))
            throw new ArgumentException("Employee name cannot be empty.", nameof(employeeName));

        int newId = company.Employees.Count == 0
            ? 1
            : company.Employees.Max(e => e.Id) + 1;

        var employee = new Employee(employeeName, newId, company);
        company.Employees.Add(employee);
        return employee;
    }

    private void ThrowIfDisposed()
    {
        if (_disposed) throw new ObjectDisposedException(nameof(CEFactory));
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}