using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using SimpleStore.Data;
using SimpleStore.Models;

namespace SimpleStore.Repositories
{
    public class CustomerRepository
    {

        private readonly MongoDbService _db;

        public CustomerRepository(MongoDbService db)
        {
            _db = db;
        }

        public Customer GetCustomer(string name, string password)
        {
            return _db.Customers
                     .Find(c => c.Name == name && c.Password == password)
                     .FirstOrDefault();
        }

        public void CreateCustomer(Customer customer)
        {
            _db.Customers.InsertOne(customer);
        }

        public List<Customer> GetAllCustomers()
        {
            return _db.Customers.Find(_ => true).ToList();
        }

        public void UpdateCustomer(Customer customer)
        {
            _db.Customers.ReplaceOne(c => c.Id == customer.Id, customer);
        }

        public void SeedInitialCustomers()
        {
            if (!_db.Customers.Find(_ => true).Any())
            {
                _db.Customers.InsertMany(new[]
                {
                new Customer { Name="Knatte", Password="123" },
                new Customer { Name="Fnatte", Password="321" },
                new Customer { Name="Tjatte", Password="213" }
            });
            }
        }
    }
}
