using Dapper;
using TimofeyP48.Models;

namespace TimofeyP48.Services;

public class PromotionService
{
    private readonly ShopContext _context;

    public PromotionService(ShopContext context)
    {
        _context = context;
    }

    public List<Promotion> GetAll()
    {
        using var conn = _context.CreateConnection();
        return conn.Query<Promotion>("SELECT * FROM Promotions").ToList();
    }

    public void Add(Promotion promo)
    {
        using var conn = _context.CreateConnection();
        conn.Execute(
            "INSERT INTO Promotions (Name, Genre, DiscountPercent, StartDate, EndDate) VALUES (@Name, @Genre, @DiscountPercent, @StartDate, @EndDate)",
            promo);
    }

    public void Delete(int id)
    {
        using var conn = _context.CreateConnection();
        conn.Execute("DELETE FROM Promotions WHERE Id = @id", new { id });
    }
}