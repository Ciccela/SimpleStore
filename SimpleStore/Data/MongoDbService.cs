using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using SimpleStore.Models;

namespace SimpleStore.Data
{
    public class MongoDbService
    {
        private readonly IMongoDatabase _db;

        public MongoDbService()
        {
            var client = new MongoClient("mongodb://localhost:27017");
            _db = client.GetDatabase("storedb");
        }

        public IMongoCollection<Product> Products =>
            _db.GetCollection<Product>("products");

        public IMongoCollection<Customer> Customers =>
            _db.GetCollection<Customer>("customers");
    }
}

