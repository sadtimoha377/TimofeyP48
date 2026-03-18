using Dapper;
using TimofeyP48.Models;

namespace TimofeyP48.Services;

public class BookService
{
    private readonly ShopContext _context;

    public BookService(ShopContext context)
    {
        _context = context;
    }

    public List<Book> GetAll()
    {
        using var conn = _context.CreateConnection();
        return conn.Query<Book>("SELECT * FROM Books").ToList();
    }

    public void Add(Book book)
    {
        using var conn = _context.CreateConnection();
        conn.Execute(
            "INSERT INTO Books (Title, Author, Genre, Price, Cost) VALUES (@Title, @Author, @Genre, @Price, @Cost)",
            book);
    }

    public void Delete(int id)
    {
        using var conn = _context.CreateConnection();
        conn.Execute("DELETE FROM Books WHERE Id = @id", new { id });
    }

    public List<Book> Search(string text)
    {
        using var conn = _context.CreateConnection();
        return conn.Query<Book>(
            "SELECT * FROM Books WHERE Title LIKE @t",
            new { t = $"%{text}%" }).ToList();
    }

    public void UpdatePrice(int id, decimal newPrice)
    {
        using var conn = _context.CreateConnection();
        conn.Execute(
            "UPDATE Books SET Price = @price WHERE Id = @id",
            new { id, price = newPrice });
    }
}