namespace ECommerenceSession.Models
{
    public class CartItem
    {
        public CartItem(int productId, string productName, string description, decimal price, int quantity, string imageUrl)
        {
            ProductId = productId;
            ProductName = productName;
            Description = description;
            Price = price;
            Quantity = quantity;
            ImageUrl = imageUrl;
            
        }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string? Description {  get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string? ImageUrl {  get; set; }
    }
}
