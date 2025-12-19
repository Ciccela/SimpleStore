using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using SimpleStore.Models;
using SimpleStore.Repositories;

namespace SimpleStore.Services
{
    public class CartService
    {
        private readonly CustomerRepository _customerRepo;
        private readonly ProductRepository _productRepo;

        public CartService(CustomerRepository cr, ProductRepository pr)
        {
            _customerRepo = cr;
            _productRepo = pr;
        }

        public void AddToCart(Customer customer)
        {
            var products = _productRepo.GetAll();

            while (true)
            {
                Console.WriteLine("\n--- Produkter ---");

                for (int i = 0; i < products.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {products[i].Name} - {products[i].Price} kr");
                }

                Console.Write("\nAnge siffra att lägga till (eller '0' för att avsluta): ");
                string input = Console.ReadLine();

                if (input == "0")
                    break;

                if (!int.TryParse(input, out int index))
                {
                    Console.WriteLine("Fel format – ange en siffra.");
                    continue;
                }

                if (index < 1 || index > products.Count)
                {
                    Console.WriteLine("Siffran matchar ingen produkt – försök igen.");
                    continue;
                }

                var product = products[index - 1];

                customer.Cart.Add(product.Id);

                _customerRepo.UpdateCustomer(customer);

                Console.WriteLine($"{product.Name} lades till i kundvagnen!");
            }
        }

        public void RemoveFromCart(Customer customer)
        {
            var products = _productRepo.GetAll();

            while (true)
            {
                var cartProducts = products
                    .Where(p => customer.Cart.Contains(p.Id))
                    .ToList();

                if (!cartProducts.Any())
                {
                    Console.WriteLine("\nKundvagnen är tom.\n");
                    return;
                }

                Console.WriteLine("\n--- Kundvagn ---");

                for (int i = 0; i < cartProducts.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {cartProducts[i].Name} - {cartProducts[i].Price} kr");
                }

                Console.Write("\nAnge siffra att ta bort (eller '0' för att avsluta): ");
                string input = Console.ReadLine();

                if (input == "0")
                    break;

                if (!int.TryParse(input, out int index))
                {
                    Console.WriteLine("Fel format – ange en siffra.");
                    continue;
                }

                if (index < 1 || index > cartProducts.Count)
                {
                    Console.WriteLine("Siffran matchar ingen produkt – försök igen.");
                    continue;
                }

                var product = cartProducts[index - 1];

                customer.Cart.Remove(product.Id);

                _customerRepo.UpdateCustomer(customer);

                Console.WriteLine($"{product.Name} togs bort från kundvagnen!");
            }
        }

        public void ShowCart(Customer customer)
        {
            var products = _productRepo.GetAll();
            var cartProducts = products.Where(p => customer.Cart.Contains(p.Id)).ToList();

            Console.WriteLine("\n--- Kundvagn ---");
            foreach (var p in cartProducts)
                Console.WriteLine($"{p.Name} - {p.Price} kr");
        }

        public void ShowTotal(Customer customer)
        {
            var products = _productRepo.GetAll();
            var cartProducts = products.Where(p => customer.Cart.Contains(p.Id));
            decimal total = cartProducts.Sum(p => p.Price);

            Console.WriteLine($"\nTotalt: {total} kr\n");
        }
    }
}
