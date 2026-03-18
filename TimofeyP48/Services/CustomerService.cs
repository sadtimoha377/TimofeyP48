using Dapper;
using TimofeyP48.Models;

namespace TimofeyP48.Services;

public class CustomerService
{
    private readonly ShopContext _context;

    public CustomerService(ShopContext context)
    {
        _context = context;
    }

    public List<Customer> GetAll()
    {
        using var conn = _context.CreateConnection();
        return conn.Query<Customer>("SELECT * FROM Customers").ToList();
    }

    public void Add(Customer customer)
    {
        using var conn = _context.CreateConnection();
        conn.Execute(
            "INSERT INTO Customers (FullName, Email) VALUES (@FullName, @Email)",
            customer);
    }

    public void Delete(int id)
    {
        using var conn = _context.CreateConnection();
        conn.Execute("DELETE FROM Customers WHERE Id = @id", new { id });
    }
}