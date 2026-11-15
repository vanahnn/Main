
using System;
using System.Collections.Generic;

namespace ForHer.Web.Models.Entities
{
    public class Product
    {
        public ICollection<ProductVariant> ProductVariants { get; set; }
    = new List<ProductVariant>();
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public string? ImageUrl { get; set; }

        public int CategoryId { get; set; }

        public DateTime CreatedAt { get; set; }

        public Category Category { get; set; } = null!;

        public ICollection<OrderDetail> OrderDetails { get; set; }
            = new List<OrderDetail>();
    }
}
