using WebShop.ProductData;

namespace WebShop
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Product> inventory = new List<Product>()
            {
                new Book {Name = "potatolife", Brand = "Bonnier", Price = 99, Author = "Hans solo"}
                new Clothing {Name = "potatoshirt", Brand = "BonnierClothing", Price = 199, Size = "M"}
                new Electronics {Name = "PotatoPhone", Brand = "BonnierPhone", Price = 99, WarrantyYears = 3}
            };

            bool running = true;

            while (running)
            {
                Console.WriteLine("=== Kevins WebShop Admin Panel ===");
                Console.WriteLine("[1] Add product");
                Console.WriteLine("[2] List of products");
                Console.WriteLine("[3] Number of products");
                Console.WriteLine("[4] Total value");
                Console.WriteLine("[5] Change global discount");
                Console.WriteLine("[6] Exit");

                int choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        AddProductMenu(inventory);
                        break;

                    case 2:
                        ListProducts(inventory);
                        break;

                    case 3:
                       
                        break;

                    case 4:
                        Console.WriteLine($"The total value of your inventory is {CalulateTotalValue(inventory)}";
                        break;

                    case 5:
                        ChangeClobalDiscount();
                        Console.WriteLine("Discount is changed");
                        break;

                    case 6: 
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }

            static void AddProductMenu(List<Product> inventory)
            {
                Console.WriteLine("[1] Book");
                Console.WriteLine("[2] Electronics");
                Console.WriteLine("[3] Clothing");

                int choice = int.Parse(Console.ReadLine());

                switch (choice) 
                {
                    case 1:
                        Book b = new Book();
                        FillCommonFields(b);
                        Console.Write("Author: ");
                        b.Author = (Console.ReadLine());
                        inventory.Add(b);
                        break;
                    case 2:
                        Electronics e = new Electronics();
                        FillCommonFields(e);
                        Console.Write("Warranty years: ");
                        e.WarrantyYears = int.Parse(Console.ReadLine());
                        inventory.Add(e);
                        break;
                    case 3:
                        Clothing c = new Clothing();
                        FillCommonFields(c);
                        Console.Write("Clothing: ");
                        c.Size = (Console.ReadLine());
                        inventory.Add(c);
                        break;
                    default:
                        break;
                }
            }

            static void FillCommonFields(Product p)
            {
                Console.Write("Name: ");
                p.Name = Console.ReadLine();
                Console.Write("Brand: ");
                p.Brand = Console.ReadLine();
                Console.Write("Price: ");
                p.Price = double.Parse(Console.ReadLine());
            }
            static void ListProducts(List<Product> products)
            {
                foreach (Product p in products)
                {
                    Console.WriteLine(p.ProductDetails());
                }
            }

            static double CalulateTotalValue(List<Product>products)
            {
                double sum = 0;
                foreach (Product p in products)
                {
                    sum += p.Price;
                    return sum;
                }
            }
            static void ChangeClobalDiscount()
            {
                Console.WriteLine("New discount in %: ");
                double percent = double.Parse(Console.ReadLine());
                Product.SetGlobalDiscount(percent);
            }


        }
    }
}
