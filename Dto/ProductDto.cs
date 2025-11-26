using CsvHelper.Configuration.Attributes;

namespace DemoApp.Dto
{
    public class ProductRequestModel
    {
        public string ProductCode { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public double Price { get; set; }
        public string UserId { get; set; } = null!;
    }

    public class ProductResponseModel
    {
        public string ProductCode { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public double Price { get; set; }
        public string UserName { get; set; } = null!;
        public string UserEmail { get; set; } = null!;
        public string UserAddress { get; set; } = null!;
    }

    public class ProductsCSV
    {
        [Name("product_code")]
        public string ProductCode { get; set; } = null!;

        [Name("product_name")]
        public string ProductName { get; set; } = null!;

        [Name("price")]
        public string Price { get; set; } = null!;
    }
}
