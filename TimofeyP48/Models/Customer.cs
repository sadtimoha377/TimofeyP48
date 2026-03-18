namespace TimofeyP48.Models;

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";

    public decimal TotalSpent { get; set; }

    public void AddSpent(decimal value)
    {
        TotalSpent += value;
    }
}