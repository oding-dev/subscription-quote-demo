if (args.Contains("--self-test", StringComparer.Ordinal))
{
    Environment.ExitCode = DemoTests.Run();
    return;
}

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));
app.MapPost("/api/quotes", (QuoteRequest request) =>
{
    try
    {
        return Results.Ok(QuoteCalculator.Calculate(request));
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});
app.Run();
