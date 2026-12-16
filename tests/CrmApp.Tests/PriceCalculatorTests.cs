using CrmApp;

namespace CrmApp.Tests;

public class PriceCalculatorTests
{
    private class GoldPricing : IPricingRule
    {
        public string CustomerType => "Gold";
        public double CalculatePrice(double price) => price * 0.8;
    }

    private static PriceCalculator CreateCalculator(params IPricingRule[] extraRules)
    {
        var rules = new List<IPricingRule> { new StandardPricing(), new PremiumPricing(), new VipPricing() };
        rules.AddRange(extraRules);
        return new PriceCalculator(rules);
    }

    [Fact]
    public void Standard_rule_adds_25_percent_vat()
    {
        var rule = new StandardPricing();

        Assert.Equal("Standard", rule.CustomerType);
        Assert.Equal(125, rule.CalculatePrice(100));
    }

    [Fact]
    public void Premium_rule_gives_ten_percent_off_before_vat()
    {
        var rule = new PremiumPricing();

        Assert.Equal("Premium", rule.CustomerType);
        Assert.Equal(112.5, rule.CalculatePrice(100));
    }


    [Fact]
    public void Calculator_uses_the_rule_that_matches_the_customer_type()
    {
        var calculator = CreateCalculator();

        Assert.Equal(125, calculator.Calc(new Customer { Type = "Standard" }, 100));
        Assert.Equal(112.5, calculator.Calc(new Customer { Type = "Premium" }, 100));
        Assert.Equal(105, calculator.Calc(new Customer { Type = "VIP" }, 100));
    }

    [Fact]
    public void Unknown_customer_type_is_priced_like_standard()
    {
        var calculator = CreateCalculator();

        Assert.Equal(125, calculator.Calc(new Customer { Type = "Okänd" }, 100));
    }

    [Fact]
    public void Customer_type_is_matched_with_exact_case()
    {
        var calculator = CreateCalculator();

        Assert.Equal(125, calculator.Calc(new Customer { Type = "vip" }, 100));
    }

    [Fact]
    public void A_new_rule_can_be_added_without_changing_the_calculator()
    {
        var calculator = CreateCalculator(new GoldPricing());

        Assert.Equal(80, calculator.Calc(new Customer { Type = "Gold" }, 100));
        Assert.Equal(125, calculator.Calc(new Customer { Type = "Standard" }, 100));
    }

    [Fact]
    public void Two_rules_for_the_same_customer_type_are_rejected()
    {
        var rules = new IPricingRule[] { new StandardPricing(), new StandardPricing() };

        Assert.Throws<ArgumentException>(() => new PriceCalculator(rules));
    }


    [Fact]
    public void Trial_rule_charges_no_vat()
    {
        var rule = new TrialPricing();

        Assert.Equal("Trial", rule.CustomerType);
        Assert.Equal(100, rule.CalculatePrice(100));
    }

    [Fact]
    public void Calculator_prices_a_trial_customer_without_vat()
    {
        var calculator = CreateCalculator(new TrialPricing());

        Assert.Equal(100, calculator.Calc(new Customer { Type = "Trial"}, 100));
    }

}

