namespace ECommerenceSession.Models
{
    public class Product
    {
        public Product(int id, string name, string description, decimal price, string category, int stockQuantity, string imageUrl)
        {
            Id = id;
            Name = name;
            Description = description;
            Price = price;
            Category = category;
            StockQuantity = stockQuantity;
            ImageUrl = imageUrl;
            
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public string  Description { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public int StockQuantity  { get; set; }
        public string? ImageUrl { get; set; } 
    }
}
