using TimofeyP48;
using TimofeyP48.Models;
using TimofeyP48.Services;

class Program
{
    static void Main()
    {
        var context = new ShopContext();

        var bookService = new BookService(context);
        var customerService = new CustomerService(context);
        var saleService = new SaleService(context);
        var promoService = new PromotionService(context);
        var reportService = new ReportService(context);

        while (true)
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Show Books");
            Console.WriteLine("2. Add Book");
            Console.WriteLine("3. Sell Book");
            Console.WriteLine("4. Show Customers");
            Console.WriteLine("5. Add Customer");
            Console.WriteLine("6. Show Promotions");
            Console.WriteLine("7. Add Promotion");
            Console.WriteLine("8. Show Sales");
            Console.WriteLine("9. Total Sales");
            Console.WriteLine("10. Delete Book");
            Console.WriteLine("11. Delete Customer");
            Console.WriteLine("12. Delete Promotion");
            Console.WriteLine("13. Update Book Price");
            Console.WriteLine("0. Exit");

            Console.Write("Select: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    foreach (var b in bookService.GetAll())
                        Console.WriteLine($"{b.Id}. {b.Title} - {b.Price}");
                    break;

                case "2":
                    Console.Write("Title: ");
                    var title = Console.ReadLine();

                    Console.Write("Author: ");
                    var author = Console.ReadLine();

                    Console.Write("Genre: ");
                    var genre = Console.ReadLine();

                    Console.Write("Price: ");
                    decimal price = decimal.Parse(Console.ReadLine());

                    Console.Write("Cost: ");
                    decimal cost = decimal.Parse(Console.ReadLine());

                    bookService.Add(new Book
                    {
                        Title = title,
                        Author = author,
                        Genre = genre,
                        Price = price,
                        Cost = cost
                    });

                    break;

                case "3":
                    Console.Write("Book ID: ");
                    int bookId = int.Parse(Console.ReadLine());

                    Console.Write("Customer ID: ");
                    int customerId = int.Parse(Console.ReadLine());

                    Console.Write("Price: ");
                    decimal salePrice = decimal.Parse(Console.ReadLine());

                    saleService.Sell(bookId, customerId, salePrice);
                    break;

                case "4":
                    foreach (var c in customerService.GetAll())
                        Console.WriteLine($"{c.Id}. {c.FullName}");
                    break;

                case "5":
                    Console.Write("Name: ");
                    var name = Console.ReadLine();

                    Console.Write("Email: ");
                    var email = Console.ReadLine();

                    customerService.Add(new Customer
                    {
                        FullName = name,
                        Email = email
                    });

                    break;

                case "6":
                    foreach (var p in promoService.GetAll())
                        Console.WriteLine($"{p.Id}. {p.Name}");
                    break;

                case "7":
                    Console.Write("Name: ");
                    var promoName = Console.ReadLine();

                    Console.Write("Genre: ");
                    var promoGenre = Console.ReadLine();

                    Console.Write("Discount: ");
                    decimal discount = decimal.Parse(Console.ReadLine());

                    promoService.Add(new Promotion
                    {
                        Name = promoName,
                        Genre = promoGenre,
                        DiscountPercent = discount,
                        StartDate = DateTime.Now,
                        EndDate = DateTime.Now.AddDays(7)
                    });

                    break;

                case "8":
                    foreach (var s in saleService.GetAll())
                        Console.WriteLine($"{s.Id}. {s.Price}");
                    break;

                case "9":
                    Console.WriteLine(reportService.GetTotalSales());
                    break;

                case "10":
                    Console.Write("Book ID: ");
                    bookService.Delete(int.Parse(Console.ReadLine()));
                    break;

                case "11":
                    Console.Write("Customer ID: ");
                    customerService.Delete(int.Parse(Console.ReadLine()));
                    break;

                case "12":
                    Console.Write("Promotion ID: ");
                    promoService.Delete(int.Parse(Console.ReadLine()));
                    break;

                case "13":
                    Console.Write("Book ID: ");
                    int id = int.Parse(Console.ReadLine());

                    Console.Write("New price: ");
                    decimal newPrice = decimal.Parse(Console.ReadLine());

                    bookService.UpdatePrice(id, newPrice);
                    break;

                case "0":
                    return;
            }
        }
    }
}