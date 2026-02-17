namespace ShoppingListApp.Models
{
    public class Product
    {
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public bool IsPurchased { get; set; }
        public bool IsImportant { get; set; }
    }
}