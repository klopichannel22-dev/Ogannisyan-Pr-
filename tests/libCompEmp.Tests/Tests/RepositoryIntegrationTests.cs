using libCompEmp;
using Xunit;

namespace libCompEmp.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void FullScenario_CompaniesAndEmployees()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var c1 = repo.AddCompany("TechCorp")!;
        var c2 = repo.AddCompany("SoftStudio")!;

        var e1 = repo.AddEmployee("Ivan", c1)!;
        var e2 = repo.AddEmployee("Maria", c1)!;
        var e3 = repo.AddEmployee("Alex", c2)!;

        Assert.Contains(c1, repo.Context.Companies);
        Assert.Contains(c2, repo.Context.Companies);
        Assert.Same(c1, e1.Company);
        Assert.Same(c2, e3.Company);

        Assert.NotNull(repo.GetCompany(c1.Id));
        Assert.NotNull(repo.GetCompany(c2.Id));
        Assert.Same(e1, repo.GetEmployee(e1.Id, c1.Id));
        Assert.Same(e3, repo.GetEmployee(e3.Id, c2.Id));

        Assert.Equal(2, repo.GetEmployees(c1).Count());
        Assert.Single(repo.GetEmployees(c2));
    }

    [Fact]
    public void RemoveCompany_DisconnectsEmployees()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("CascadeCompany")!;
        var emp1 = repo.AddEmployee("Employee 1", company)!;
        var emp2 = repo.AddEmployee("Employee 2", company)!;

        repo.RemoveCompany(company);

        Assert.Null(repo.GetCompany(company.Id));
        Assert.Null(repo.GetEmployee(emp1.Id, company.Id));
        Assert.Null(emp1.Company);
        Assert.Null(emp2.Company);
    }
}