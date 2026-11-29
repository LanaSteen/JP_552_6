
using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson17
{
	internal class Product
	{
		public Product()
		{

		}
		public Product(int id, string name,decimal price)
		{
			Id = id;
			Name = name;
			Price = price;
		}
		public int Id { get; set; }
		public decimal Price { get; set; }
		public string Name { get; set; }

		public override string? ToString()
		{
			return $"{Id}|{Name}|{Price}";
			;
		}
	}
}
