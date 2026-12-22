internal static class DemoTests
{
    public static int Run()
    {
        var cases = new (string Name, Action Test)[]
        {
            ("Full month", () => Check(new(2026, 1, 1), new(2026, 1, 1), new(2026, 1, 31), 3100m, 31, 3100m)),
            ("Partial month", () => Check(new(2026, 1, 1), new(2026, 1, 16), new(2026, 1, 31), 3100m, 16, 1600m)),
            ("Leap February", () => Check(new(2028, 2, 1), new(2028, 2, 28), new(2028, 2, 29), 2900m, 2, 200m)),
            ("One day and rounding", () => Check(new(2026, 1, 1), new(2026, 1, 1), new(2026, 1, 1), 100m, 1, 3.23m)),
            ("Zero rate", () => Check(new(2026, 4, 1), new(2026, 4, 1), new(2026, 4, 30), 0m, 30, 0m)),
            ("Invalid month", () => ExpectInvalid(new(new(2026, 1, 2), new(2026, 1, 2), new(2026, 1, 3), 100m))),
            ("Reversed dates", () => ExpectInvalid(new(new(2026, 1, 1), new(2026, 1, 2), new(2026, 1, 1), 100m))),
            ("Negative rate", () => ExpectInvalid(new(new(2026, 1, 1), new(2026, 1, 1), new(2026, 1, 2), -1m))),
            ("Cross-month service", () => ExpectInvalid(new(new(2026, 1, 1), new(2026, 1, 1), new(2026, 2, 1), 100m))),
        };
        var failures = 0;
        foreach (var (name, test) in cases)
        {
            try { test(); Console.WriteLine($"PASS: {name}"); }
            catch (Exception e) { failures++; Console.Error.WriteLine($"FAIL: {name}: {e.Message}"); }
        }
        Console.WriteLine($"{cases.Length - failures}/{cases.Length} passed");
        return failures == 0 ? 0 : 1;
    }

    private static void Check(DateOnly month, DateOnly start, DateOnly end, decimal rate, int days, decimal amount)
    {
        var result = QuoteCalculator.Calculate(new(month, start, end, rate));
        if (result.ActiveDays != days || result.QuoteAmount != amount)
            throw new Exception($"Expected {days} days and {amount}; got {result.ActiveDays} days and {result.QuoteAmount}.");
    }

    private static void ExpectInvalid(QuoteRequest request)
    {
        try { QuoteCalculator.Calculate(request); }
        catch (ArgumentException) { return; }
        throw new Exception("Expected validation error.");
    }
}
