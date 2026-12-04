using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson18.Models
{
	internal class Car
	{
		public string Brand { get; set; }
		public string Model { get; set; }
		public int ReleaseYear { get; set; }
		public decimal Price { get; set; }
		public Color Color { get; set; }

		public override string? ToString()
		{
			return $"{Brand}|{Model}|{ReleaseYear}|{Price}|{Color}";
		}
	}


	public enum Color
	{
		Red,
		Blue,
		Green,
		Black,
		White
	}
}
