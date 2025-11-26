using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DemoApp.Models
{
    public class IdNameModel
    {
        public ObjectId Id { get; set; }
        public string Name { get; set; } = null!;
    }

    public class Product
    {
        [BsonId, BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        [BsonElement("product_code")]
        public string ProductCode { get; set; } = null!;
        [BsonElement("product_name")]
        public string ProductName { get; set; } = null!;
        [BsonElement("price")]
        public double Price { get; set; }
        [BsonElement("user")]
        public IdNameModel User { get; set; } = new();
    }
}
