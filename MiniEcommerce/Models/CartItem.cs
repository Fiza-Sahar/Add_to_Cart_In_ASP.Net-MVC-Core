namespace MiniEcommerce.Models
{
    // This class is used to store details of each product added to the cart
    public class CartItem
    {
        // ProductId stores the unique ID of the product
        public int ProductId { get; set; }

        // ProductName stores the name of the product (for example: Laptop)
        public string? ProductName { get; set; }

        // Price stores the price of one item
        public decimal Price { get; set; }

        // Quantity stores how many pieces of this product the user added
        public int Quantity { get; set; }

        // Total calculates the total price for this product (Price × Quantity)
        public decimal Total => Price * Quantity;
    }
}
