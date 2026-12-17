using CrmApp;
using Microsoft.Extensions.DependencyInjection;

namespace CrmApp.Tests;

public class DependencyInjectionTests
{
    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddCrmServices();
        return services.BuildServiceProvider();
    }

    [Fact]
    public void Each_interface_resolves_to_its_implementation()
    {
        var provider = BuildProvider();

        Assert.IsType<CrmService>(provider.GetRequiredService<ICustomerService>());
        Assert.IsType<NoteService>(provider.GetRequiredService<INoteService>());
        Assert.IsType<ReportService>(provider.GetRequiredService<IReportService>());
        Assert.IsType<ConsoleMailSender>(provider.GetRequiredService<IMailSender>());
    }

    [Fact]
    public void Services_are_singletons_so_every_page_shares_the_same_instance()
    {
        var provider = BuildProvider();

        Assert.Same(
            provider.GetRequiredService<ICustomerService>(),
            provider.GetRequiredService<ICustomerService>());
    }

    [Fact]
    public void Price_calculator_is_built_with_all_three_pricing_rules()
    {
        var calculator = BuildProvider().GetRequiredService<PriceCalculator>();

        Assert.Equal(125, calculator.Calc(new Customer { Type = "Standard" }, 100));
        Assert.Equal(112.5, calculator.Calc(new Customer { Type = "Premium" }, 100));
        Assert.Equal(105, calculator.Calc(new Customer { Type = "VIP" }, 100));
    }

    [Fact]
    public void Clock_resolves_to_the_system_clock()
    {
        Assert.IsType<SystemClock>(BuildProvider().GetRequiredService<IClock>());
    }

    [Fact]
    public void Note_status_checker_can_be_resolved_with_its_clock()
    {
        Assert.NotNull(BuildProvider().GetRequiredService<NoteStatusChecker>());
    }

    [Fact]
    public void Trial_customer_is_priced_without_vat_when_built_by_the_container()
    {
        var calculator = BuildProvider().GetRequiredService<PriceCalculator>();

        Assert.Equal(100, calculator.Calc(new Customer { Type = "Trial"}, 100));
    }


    [Fact]
    public void Repositories_resolve_to_the_in_memory_implementations()
    {
        var provider = BuildProvider();

        Assert.IsType<InMemoryCustomerRepository>(provider.GetRequiredService<ICustomerRepository>());
        Assert.IsType<InMemoryNoteRepository>(provider.GetRequiredService<INoteRepository>());
    }

    [Fact]
    public void Customer_service_and_report_service_share_the_same_repository()
    {
        var provider = BuildProvider();

        provider.GetRequiredService<ICustomerService>()
            .Add(new Customer { Name = "Ny Kund", Email = "ny@example.test", Status = "Active" });

        Assert.Contains("ny@example.test", provider.GetRequiredService<IReportService>().ExportCsv());
    }
}
