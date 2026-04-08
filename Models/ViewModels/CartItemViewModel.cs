namespace CrownAndBrim.Models.ViewModels
{
    public class CartItemViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public string Material { get; set; } = string.Empty;
        public string BrimStyle { get; set; } = string.Empty;
        public decimal TotalPrice => UnitPrice * Quantity;
    }
}
