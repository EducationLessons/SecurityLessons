namespace OwaspTop10.Api;

public static class ReportService
{
    // 11- Always fails, to show what the caller sees when something goes wrong.
    public static string Create() =>
        throw new InvalidOperationException("Cannot connect to Server=10.0.0.12;Database=shop;User=sa");
}
