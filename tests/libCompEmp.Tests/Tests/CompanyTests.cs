using libCompEmp;
using Xunit;

namespace libCompEmp.Tests;

public class CompanyTests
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
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var result = repo.AddCompany("Test");
        Assert.Null(result);
    }

    [Fact]
    public void AddCompany_WithFactory_CreatesAndAddsToContext()
    {
        var (repo, _) = Setup();
        var c = repo.AddCompany("Test");
        Assert.NotNull(c);
        Assert.Equal(1, c!.Id);
        Assert.Contains(c, repo.Context.Companies);
    }

    [Fact]
    public void AddMultipleCompanies_AssignsSequentialIds()
    {
        var (repo, _) = Setup();
        var c1 = repo.AddCompany("A");
        var c2 = repo.AddCompany("B");
        var c3 = repo.AddCompany("C");
        Assert.Equal(1, c1!.Id);
        Assert.Equal(2, c2!.Id);
        Assert.Equal(3, c3!.Id);
    }

    [Fact]
    public void GetCompanies_ReturnsAll()
    {
        var (repo, _) = Setup();
        repo.AddCompany("A");
        repo.AddCompany("B");
        var all = repo.GetCompanies().ToList();
        Assert.Equal(2, all.Count);
    }

    [Fact]
    public void GetCompany_ById_ReturnsCorrect()
    {
        var (repo, _) = Setup();
        var c = repo.AddCompany("A");
        var found = repo.GetCompany(c!.Id);
        Assert.Same(c, found);
    }

    [Fact]
    public void GetCompany_InvalidId_ReturnsNull()
    {
        var (repo, _) = Setup();
        Assert.Null(repo.GetCompany(0));
        Assert.Null(repo.GetCompany(-1));
        Assert.Null(repo.GetCompany(999));
    }

    [Fact]
    public void UpdateCompany_ChangesName_KeepsId()
    {
        var (repo, _) = Setup();
        var c = repo.AddCompany("Old")!;
        c.Name = "New";
        var upd = repo.UpdateCompany(c);
        Assert.NotNull(upd);
        Assert.Equal("New", upd!.Name);
        Assert.Equal(c.Id, upd.Id);
    }

    [Fact]
    public void RemoveCompany_RemovesFromContext_AndDisconnectsEmployees()
    {
        var (repo, _) = Setup();
        var c = repo.AddCompany("ToDelete")!;
        var e1 = repo.AddEmployee("E1", c)!;
        var e2 = repo.AddEmployee("E2", c)!;

        repo.RemoveCompany(c);

        Assert.Null(repo.GetCompany(c.Id));
        Assert.Null(repo.GetEmployee(e1.Id, c.Id));
        Assert.Null(e1.Company);
        Assert.Null(e2.Company);
    }
}