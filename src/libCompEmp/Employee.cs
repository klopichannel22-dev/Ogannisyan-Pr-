namespace libCompEmp;

public class Employee
{
    public int Id { get; private set; }
    public string Name { get; set; }
    public int CompanyId { get; set; }
    public Company? Company { get; set; }

    public Employee(string name, int id, int companyId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty.", nameof(name));
        if (id <= 0)
            throw new ArgumentException("Id must be positive.", nameof(id));
        if (companyId <= 0)
            throw new ArgumentException("CompanyId must be positive.", nameof(companyId));

        Name = name;
        Id = id;
        CompanyId = companyId;
    }

    public Employee(string name, int id, Company company)
    {
        if (company is null)
            throw new ArgumentNullException(nameof(company));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty.", nameof(name));
        if (id <= 0)
            throw new ArgumentException("Id must be positive.", nameof(id));

        Name = name;
        Id = id;
        CompanyId = company.Id;
        Company = company;
    }
}