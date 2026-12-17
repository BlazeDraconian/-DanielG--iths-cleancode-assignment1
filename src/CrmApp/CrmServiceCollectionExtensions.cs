using Microsoft.Extensions.DependencyInjection;

namespace CrmApp;

public static class CrmServiceCollectionExtensions
{
    public static IServiceCollection AddCrmServices(this IServiceCollection services)
    {
        services.AddSingleton<ICustomerRepository>(_ => new InMemoryCustomerRepository(SeedData.Customers()));
        services.AddSingleton<INoteRepository>(_ => new InMemoryNoteRepository(SeedData.Notes()));
        services.AddSingleton<ICustomerService, CrmService>();
        services.AddSingleton<INoteService, NoteService>();
        services.AddSingleton<IReportService, ReportService>();
        services.AddSingleton<IMailSender>(_ => new ConsoleMailSender(Console.Out));

        services.AddSingleton<IPricingRule, StandardPricing>();
        services.AddSingleton<IPricingRule, PremiumPricing>();
        services.AddSingleton<IPricingRule, VipPricing>();
        services.AddSingleton<PriceCalculator>();
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<NoteStatusChecker>();
        services.AddSingleton<IPricingRule, TrialPricing>();

        return services;
    }
}
