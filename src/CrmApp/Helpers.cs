namespace CrmApp;

public static class Helpers
{
    public static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || email.Any(char.IsWhiteSpace))
            return false;

        var parts = email.Split('@');
        if (parts.Length != 2)
            return false;

        var local = parts[0];
        var domain = parts[1];
        return local.Length > 0
            && domain.Contains('.')
            && !domain.StartsWith('.')
            && !domain.EndsWith('.');
    }
    

    public static string Money(double v)
    {
        return v + " kr";
    }

    // public static string Money2(double v) { return v.ToString("N2") + " SEK"; }

    public static string Fmt(Customer x)
    {
        string r = x.Name + " (" + x.Company + ")";
        if (x.Type == "VIP") r = "** " + r;
        if (x.Type == "Premium") r = "* " + r;
        return r;
    }

    public static double OldCalc(double a, int t)
    {
        // gammal prisberäkning, används inte längre
        if (t == 1) return a * 1.25;
        if (t == 2) return a * 1.125;
        return a * 1.05;
    }
}

public static class Pricing
{
    private static readonly PriceCalculator Calculator =
         new(new IPricingRule[] { new StandardPricing(), new PremiumPricing(), new VipPricing() });

    public static double Calc(Customer c, double price) => Calculator.Calc(c, price);
}
