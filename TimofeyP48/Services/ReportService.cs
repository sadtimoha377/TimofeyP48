using Dapper;

namespace TimofeyP48.Services;

public class ReportService
{
    private readonly ShopContext _context;

    public ReportService(ShopContext context)
    {
        _context = context;
    }

    public decimal GetTotalSales()
    {
        using var conn = _context.CreateConnection();
        return conn.ExecuteScalar<decimal>(
            "SELECT ISNULL(SUM(Price), 0) FROM Sales");
    }
}