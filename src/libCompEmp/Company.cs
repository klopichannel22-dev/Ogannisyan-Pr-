namespace libCompEmp;

public class Company
{
    public int Id { get; private set; }
    public string Name { get; set; }
    public List<Employee> Employees { get; set; }

    public Company(string name, int id)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty.", nameof(name));
        if (id <= 0)
            throw new ArgumentException("Id must be positive.", nameof(id));

        Name = name;
        Id = id;
        Employees = new List<Employee>();
    }
}