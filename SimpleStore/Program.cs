using SimpleStore.Data;
using SimpleStore.Repositories;
using SimpleStore.Services;

namespace SimpleStore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var mongo = new MongoDbService();
            var productRepo = new ProductRepository(mongo);
            var customerRepo = new CustomerRepository(mongo);

            productRepo.SeedInitialProducts();
            customerRepo.SeedInitialCustomers();

            var auth = new AuthService(customerRepo);
            var cartService = new CartService(customerRepo, productRepo);
            var store = new StoreService(cartService, productRepo);

            while (true)
            {
                Console.WriteLine("\n--- Startmeny ---");
                Console.WriteLine("1. Logga in");
                Console.WriteLine("2. Skapa ny kund");
                Console.WriteLine("0. Avsluta");

                Console.Write("Val: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var customer = auth.Login();
                        if (customer != null)
                            store.StoreMenu(customer);
                        break;

                    case "2":
                        auth.RegisterCustomer();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Fel val. Försök igen.");
                        break;
                }
            }
        }
    }
}
