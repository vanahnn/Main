
using System;
using System.Collections.Generic;

namespace ForHer.Web.Models.Entities
{
	public class Store
	{
		public int StoreId { get; set; }

		public string StoreName { get; set; } = string.Empty;

		public string? Address { get; set; }

		public string? Phone { get; set; }

		public DateTime CreatedAt { get; set; }

		public ICollection<Order> Orders { get; set; }
			= new List<Order>();
	}
}
