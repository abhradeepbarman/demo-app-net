namespace DemoApp.Dto
{
    public class ProductRequestModel
    {
        public string ProductCode { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public double Price { get; set; }
    }
}
