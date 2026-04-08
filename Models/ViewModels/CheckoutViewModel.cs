namespace CrownAndBrim.Models.ViewModels
{
    public class CheckoutViewModel
    {
        public List<CartItemViewModel> CartItems { get; set; } = new List<CartItemViewModel>();
        public decimal Subtotal { get; set; }
        public decimal ShippingFee { get; set; } = 15.00m; 
        public decimal Total => Subtotal + ShippingFee;

        // Dummy payment fields
        public string CardNumber { get; set; } = string.Empty;
        public string ExpiryDate { get; set; } = string.Empty;
        public string CVV { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
    }
}
