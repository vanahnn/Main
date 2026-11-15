
using System;
using System.Collections.Generic;

namespace ForHer.Web.Models.Entities
{
	public class Order
	{
		public int OrderId { get; set; }

		public int UserId { get; set; }

		public int? StoreId { get; set; }

		public DateTime OrderDate { get; set; }

		public decimal TotalAmount { get; set; }

		public string Status { get; set; } = "Pending";

		public string? ShippingAddress { get; set; }

		public User User { get; set; } = null!;

		public Store? Store { get; set; }

		public ICollection<OrderDetail> OrderDetails { get; set; }
			= new List<OrderDetail>();
	}
}
