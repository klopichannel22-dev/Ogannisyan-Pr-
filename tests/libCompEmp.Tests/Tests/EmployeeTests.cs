using libCompEmp;
using Xunit;

namespace libCompEmp.Tests;

public class EmployeeTests
{
    private static (Repository repo, CEFactory factory) Setup()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        return (repo, factory);
    }

    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var c = new Company("C", 1);
        Assert.Null(repo.AddEmployee("E", c));
    }

    [Fact]
    public void AddEmployee_ByCompany_SetsLinks()
    {
        var (repo, _) = Setup();
        var c = repo.AddCompany("C")!;
        var e = repo.AddEmployee("Ivan", c);
        Assert.NotNull(e);
        Assert.Equal(c.Id, e!.CompanyId);
        Assert.Same(c, e.Company);
        Assert.Contains(e, c.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompanyId_Creates()
    {
        var (repo, _) = Setup();
        var c = repo.AddCompany("C")!;
        var e = repo.AddEmployee("Petrov", c.Id);
        Assert.NotNull(e);
        Assert.Equal(c.Id, e!.CompanyId);
    }

    [Fact]
    public void AddMultipleEmployees_AssignsSequentialIds()
    {
        var (repo, _) = Setup();
        var c = repo.AddCompany("C")!;
        var e1 = repo.AddEmployee("A", c)!;
        var e2 = repo.AddEmployee("B", c)!;
        Assert.Equal(1, e1.Id);
        Assert.Equal(2, e2.Id);
    }

    [Fact]
    public void GetEmployees_ReturnsAll()
    {
        var (repo, _) = Setup();
        var c = repo.AddCompany("C")!;
        repo.AddEmployee("A", c);
        repo.AddEmployee("B", c);
        var list = repo.GetEmployees(c).ToList();
        Assert.Equal(2, list.Count);
    }

    [Fact]
    public void GetEmployee_ById_Found()
    {
        var (repo, _) = Setup();
        var c = repo.AddCompany("C")!;
        var e = repo.AddEmployee("A", c)!;
        var found = repo.GetEmployee(e.Id, c.Id);
        Assert.Same(e, found);
    }

    [Fact]
    public void GetEmployee_InvalidIds_ReturnsNull()
    {
        var (repo, _) = Setup();
        var c = repo.AddCompany("C")!;
        var e = repo.AddEmployee("A", c)!;
        Assert.Null(repo.GetEmployee(0, c.Id));
        Assert.Null(repo.GetEmployee(e.Id, 0));
        Assert.Null(repo.GetEmployee(-1, -1));
    }

    [Fact]
    public void UpdateEmployee_ChangesName_KeepsId()
    {
        var (repo, _) = Setup();
        var c = repo.AddCompany("C")!;
        var e = repo.AddEmployee("Old", c)!;
        e.Name = "New";
        var upd = repo.UpdateEmployee(e, c);
        Assert.NotNull(upd);
        Assert.Equal("New", upd!.Name);
        Assert.Equal(e.Id, upd.Id);
    }

    [Fact]
    public void RemoveEmployee_RemovesFromCollection()
    {
        var (repo, _) = Setup();
        var c = repo.AddCompany("C")!;
        var e = repo.AddEmployee("A", c)!;
        repo.RemoveEmployee(e, c);
        Assert.DoesNotContain(e, c.Employees);
    }
}