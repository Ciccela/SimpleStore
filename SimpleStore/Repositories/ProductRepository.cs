using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Driver;
using SimpleStore.Data;
using SimpleStore.Models;

namespace SimpleStore.Repositories
{
    public class ProductRepository
    {
        private readonly MongoDbService _db;

        public ProductRepository(MongoDbService db)
        {
            _db = db;
        }

        public List<Product> GetAll()
        {
            return _db.Products.Find(_ => true).ToList();
        }
        public void AddProduct(Product product)
        {
            _db.Products.InsertOne(product);
        }
        public void DeleteProduct(string name)
        {
            _db.Products.DeleteOne(p => p.Name.ToLower() == name.ToLower());
        }

        public void SeedInitialProducts()
        {
            if (!_db.Products.Find(_ => true).Any())
            {
                _db.Products.InsertMany(new[]
                {
                new Product { Name="Bröd", Price=20 },
                new Product { Name="Mjölk", Price=15 },
                new Product { Name="Ägg", Price=30 },
            });
            }
        }
    }
}
