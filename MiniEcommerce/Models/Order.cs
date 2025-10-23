namespace MiniEcommerce.Models
{
    // This class is used to store order details when a user checks out
    public class Order
    {
        // Id is a unique number for every order (it increases automatically)
        public int Id { get; set; }

        // CustomerName stores the name of the person who placed the order
        public string? CustomerName { get; set; }

        // Email stores the customer's email address
        public string? Email { get; set; }

        // TotalAmount stores the total price of all items in the order
        public decimal TotalAmount { get; set; }

        // OrderDate stores the date and time when the order was created
        // DateTime.Now means the current date and time will be saved automatically
        public DateTime OrderDate { get; set; } = DateTime.Now;
    }
}
