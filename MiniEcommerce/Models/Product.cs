namespace MiniEcommerce.Models
{
    // This class is used to store information about each product
    public class Product
    {
        // Id is a unique number for every product (like 1, 2, 3)
        public int Id { get; set; }

        // Name stores the name of the product (for example: Laptop or Watch)
        public string? Name { get; set; }

        // Price stores the cost of the product
        public decimal Price { get; set; }

        // ImageUrl stores the path or link of the product image
        public string? ImageUrl { get; set; }
    }
}
