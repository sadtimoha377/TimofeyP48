namespace TimofeyP48.Models;

public class Sale
{
    public int Id { get; set; }

    public int BookId { get; set; }
    public int CustomerId { get; set; }

    public decimal Price { get; set; }
    public DateTime Date { get; set; }
}