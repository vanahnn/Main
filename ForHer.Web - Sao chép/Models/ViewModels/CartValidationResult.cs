
using System.Collections.Generic;

namespace ForHer.Web.Models.ViewModels
{
    public class CartValidationResult
    {
        public bool IsValid { get; set; }

        public string Message { get; set; } = string.Empty;

        public List<CartItemVM> Items { get; set; } = new();

        public decimal TotalAmount { get; set; }
    }
}
