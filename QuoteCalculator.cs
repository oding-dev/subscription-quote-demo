public sealed record QuoteRequest(
    DateOnly BillingMonth,
    DateOnly ServiceStart,
    DateOnly ServiceEnd,
    decimal MonthlyRate);

public sealed record QuoteResult(
    DateOnly BillingMonth,
    int DaysInMonth,
    int ActiveDays,
    decimal MonthlyRate,
    decimal QuoteAmount);

public static class QuoteCalculator
{
    // Independent demonstration rules; not derived from any client implementation.
    public static QuoteResult Calculate(QuoteRequest request)
    {
        var month = request.BillingMonth;
        if (month.Day != 1)
            throw new ArgumentException("Billing month must be the first day of the month.");
        if (request.MonthlyRate < 0 || request.MonthlyRate > 1_000_000_000m)
            throw new ArgumentException("Monthly rate must be between 0 and 1,000,000,000.");
        if (request.ServiceEnd < request.ServiceStart)
            throw new ArgumentException("Service end must not precede service start.");
        var daysInMonth = DateTime.DaysInMonth(month.Year, month.Month);
        var lastDay = new DateOnly(month.Year, month.Month, daysInMonth);
        if (request.ServiceStart < month || request.ServiceEnd > lastDay)
            throw new ArgumentException("Both service dates must be within the selected billing month.");

        int activeDays = request.ServiceEnd.DayNumber - request.ServiceStart.DayNumber + 1;
        var amount = Math.Round(request.MonthlyRate * activeDays / daysInMonth, 2,
            MidpointRounding.AwayFromZero);
        return new QuoteResult(month, daysInMonth, activeDays, request.MonthlyRate, amount);
    }
}
