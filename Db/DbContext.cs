using DemoApp.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace DemoApp.Db
{
    public class DbContext
    {
        public IMongoCollection<Product> Products;
        public IMongoCollection<User> Users;

        public DbContext(IOptions<DatabaseSettings> options)
        {
            var client = new MongoClient(options.Value.ConnectionString);
            var database = client.GetDatabase(options.Value.DatabaseName);
            Products = database.GetCollection<Product>(options.Value.ProductCollectionName);
            Users = database.GetCollection<User>(options.Value.UserCollectionName);
        }
    }
}
