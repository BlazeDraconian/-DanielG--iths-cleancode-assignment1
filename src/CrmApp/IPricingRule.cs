namespace CrmApp;

public interface IPricingRule
{
    string CustomerType { get; }
    double CalculatePrice(double price);
}

public class StandardPricing : IPricingRule
{
    public string CustomerType => "Standard";
    public double CalculatePrice(double price) => price * 1.25;
}

public class PremiumPricing : IPricingRule
{
    public string CustomerType => "Premium";
    public double CalculatePrice(double price) => (price - price * 0.1) * 1.25;
}

public class VipPricing : IPricingRule
{
    public string CustomerType => "VIP";
    public double CalculatePrice(double price) => price * 1.25 - price * 0.2;
}

public class TrialPricing : IPricingRule
{
    public string CustomerType => "Trial";
    public double CalculatePrice(double price) => price;
}

public class PriceCalculator
{
    private readonly Dictionary<string, IPricingRule> _rulesByCustomerType;
    private readonly IPricingRule _ruleForUnknownTypes = new StandardPricing();

    public PriceCalculator(IEnumerable<IPricingRule> rules)
    {
        _rulesByCustomerType = rules.ToDictionary(rule => rule.CustomerType);
    }

    public double Calc(Customer customer, double price)
    {
        var rule = _rulesByCustomerType.TryGetValue(customer.Type, out var found)
            ? found
            : _ruleForUnknownTypes;

        return rule.CalculatePrice(price);
    }
}
