
using System.Collections.Generic;
using System.Linq;

namespace ForHer.Web.Models.ViewModels
{
    public class CartVM
    {
        public List<CartItemVM> Items { get; set; } = new();

        public int TotalQuantity =>
            Items.Sum(x => x.Quantity);

        public decimal TotalAmount =>
            Items.Sum(x => x.TotalPrice);
    }
}
