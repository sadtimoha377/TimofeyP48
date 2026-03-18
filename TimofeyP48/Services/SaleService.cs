using Dapper;
using TimofeyP48.Models;

namespace TimofeyP48.Services;

public class SaleService
{
    private readonly ShopContext _context;

    public SaleService(ShopContext context)
    {
        _context = context;
    }

    public void Sell(int bookId, int customerId, decimal price)
    {
        using var conn = _context.CreateConnection();

        conn.Execute(
            "INSERT INTO Sales (BookId, CustomerId, Price, Date) VALUES (@bookId, @customerId, @price, @date)",
            new
            {
                bookId,
                customerId,
                price,
                date = DateTime.Now
            });
    }

    public List<Sale> GetAll()
    {
        using var conn = _context.CreateConnection();
        return conn.Query<Sale>("SELECT * FROM Sales").ToList();
    }
}