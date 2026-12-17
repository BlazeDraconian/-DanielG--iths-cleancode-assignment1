using CrmApp;
using Microsoft.Extensions.DependencyInjection;

namespace CrmApp.Tests;

public class SeedDataTests
{
    [Fact]
    public void Customers_gives_a_fresh_list_every_time()
    {
        var first = SeedData.Customers();
        first.Clear();

        Assert.NotEmpty(SeedData.Customers());
    }

    [Fact]
    public void Notes_gives_a_fresh_list_every_time()
    {
        var first = SeedData.Notes();
        first.Clear();

        Assert.NotEmpty(SeedData.Notes());
    }

    [Fact]
    public void Two_applications_do_not_share_customers()
    {
        var appA = new ServiceCollection().AddCrmServices().BuildServiceProvider();
        var appB = new ServiceCollection().AddCrmServices().BuildServiceProvider();
        var startCount = appB.GetRequiredService<ICustomerService>().GetAll().Count;

        appA.GetRequiredService<ICustomerService>().Add(new Customer { Name = "Ny", Email = "ny@example.test" });

        Assert.Equal(startCount, appB.GetRequiredService<ICustomerService>().GetAll().Count);
    }
}
