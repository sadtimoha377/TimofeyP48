using Microsoft.Data.SqlClient;
using System.Data;

namespace TimofeyP48;

public class ShopContext
{
    private readonly string _connectionString;

    public ShopContext()
    {
        _connectionString =
    @"Data Source=(LocalDB)\MSSQLLocalDB;
      Initial Catalog=BookStoreDB;
      Integrated Security=True;";
    }

    public IDbConnection CreateConnection()
    {
        var connection = new SqlConnection(_connectionString);
        return connection;
    }
}