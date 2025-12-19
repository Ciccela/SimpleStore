using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimpleStore.Models;
using SimpleStore.Repositories;

namespace SimpleStore.Services
{
    public class AuthService
    {
        private readonly CustomerRepository _repo;

        public AuthService(CustomerRepository repo)
        {
            _repo = repo;
        }

        public Customer Login()
        {
            Console.Write("\nAnge namn: ");
            string name = Console.ReadLine();

            Console.Write("Ange lösenord: ");
            string pass = Console.ReadLine();

            var customer = _repo.GetCustomer(name, pass);

            if (customer == null)
            {
                Console.WriteLine("\nFel inloggning!\n");
                return null;
            }

            return customer;
        }

        public void RegisterCustomer()
        {
            Console.WriteLine("\n--- Skapa ny kund ---");

            Console.Write("Välj användarnamn: ");
            string name = Console.ReadLine();

            Console.Write("Välj lösenord: ");
            string password = Console.ReadLine();

            var existing = _repo
                .GetAllCustomers()
                .FirstOrDefault(c => c.Name.ToLower() == name.ToLower());

            if (existing != null)
            {
                Console.WriteLine("\nAnvändarnamnet är upptaget.\n");
                return;
            }

            var newCustomer = new Customer
            {
                Name = name,
                Password = password
            };

            _repo.CreateCustomer(newCustomer);

            Console.WriteLine($"\nKonto skapat! Välkommen {name}.\n");
        }
    }
}
