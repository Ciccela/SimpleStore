using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimpleStore.Models;
using SimpleStore.Repositories;
using static System.Formats.Asn1.AsnWriter;

namespace SimpleStore.Services
{
    public class StoreService
    {
        private readonly CartService _cartService;
        private readonly ProductRepository _productRepo;

        public StoreService(CartService cartService, ProductRepository productRepo)
        {
            _cartService = cartService;
            _productRepo = productRepo;
        }

        public void StoreMenu(Customer customer)
        {
            while (true)
            {
                Console.WriteLine($"\nVälkommen {customer.Name}!\n");
                Console.WriteLine("1. Lägg till produkt i kundvagn");
                Console.WriteLine("2. Ta bort produkt ur kundvagn");
                Console.WriteLine("3. Visa kundvagn");
                Console.WriteLine("4. Visa totalpris");
                Console.WriteLine("5. Produktadministration");
                Console.WriteLine("0. Logga ut");

                Console.Write("\nVal: ");
                var input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        _cartService.AddToCart(customer);
                        break;

                    case "2":
                        _cartService.RemoveFromCart(customer);
                        break;

                    case "3":
                        _cartService.ShowCart(customer);
                        break;

                    case "4":
                        _cartService.ShowTotal(customer);
                        break;
                    case "5":
                        ProductManagementMenu();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Fel val – försök igen.");
                        break;
                }
            }


        }
        public void ProductManagementMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- Produktadministration ---");
                Console.WriteLine("1. Lägg till produkt");
                Console.WriteLine("2. Ta bort produkt");
                Console.WriteLine("3. Visa alla produkter");
                Console.WriteLine("0. Tillbaka");

                Console.Write("\nVal: ");
                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        AddNewProduct();
                        break;

                    case "2":
                        RemoveProduct();
                        break;

                    case "3":
                        ShowAllProducts();
                        break;

                    case "0":
                        return;
                }
            }
        }
        private void AddNewProduct()
        {
            Console.Write("\nProduktnamn: ");
            string name = Console.ReadLine();

            Console.Write("Pris: ");
            decimal price = decimal.Parse(Console.ReadLine());

            var product = new Product
            {
                Name = name,
                Price = price
            };

            _productRepo.AddProduct(product);

            Console.WriteLine("\nProdukt tillagd!\n");
        }
        private void RemoveProduct()
        {
            Console.Write("\nAnge produktnamn att radera: ");
            string name = Console.ReadLine();

            _productRepo.DeleteProduct(name);

            Console.WriteLine("\nProdukt raderad!\n");
        }
        private void ShowAllProducts()
        {
            Console.WriteLine("\n--- Alla produkter ---");

            var products = _productRepo.GetAll();

            foreach (var p in products)
                Console.WriteLine($"{p.Name} - {p.Price} kr");
        }
    }
}