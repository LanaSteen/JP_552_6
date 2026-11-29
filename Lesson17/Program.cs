namespace Lesson17
{
	internal class Program 
	{
		static void Main(string[] args)
		{
			#region dd

			//int[] nums = [1, 2, 3, 4, 5, 6, 7, 8, 9];
			//var result = nums.Where(x=> x>5);
			//var result1 = nums.Select(x=>x.ToString());
			//var result2 = nums.OrderBy(x=>x);
			//var result3 = nums.OrderByDescending(x=>x);
			//var result4=nums.Min(x=>x);

			//List<Product> products= new List<Product>();
			//products.Add(new Product("Charger",500));
			//products.Add(new Product("Charger",700));
			//products.Max(x=>x.Price);
			//products.Where(x => x.Price > 500).Take(3);
			//products.Skip(3);
			//products.Sum(x=>x.Price);
			//products.Average(x=>x.Price);
			//products.FirstOrDefault(x => x.Name.StartsWith('x'));
			//products.First(x => x.Name.StartsWith('x'));
			//products.Single(x => x.Name == "Charger");


			//int[] nums = [1, 2, 3, 4, 5, 6, 7, 8, 9];
			//int[] nums2 = [1, 2, 3, 4, 5, 6, 7, 8, 9];
			//List<Product> products = new List<Product>();
			//products.Add(new Product("Charger", 500));
			//products.Add(new Product("Charger", 700));
			//nums.Distinct();
			//nums.Reverse();
			//nums.Count(x => x> 5);
			//nums.Contains(4);

			//nums.Concat(nums2).Distinct();
			//products.OrderBy(x => x.Price);
			//products.OrderByDescending(x => x.Price);


			#endregion



			string path = "C:\\Users\\l4nst\\Desktop\\JP_552_6\\Lesson17\\Data\\Products.txt";


			string[] lines = File.ReadAllLines(path);

			List<Product> products = new List<Product>();

			foreach (var item in lines)
			{
				//Console.WriteLine(item);  // "1|Phone|800"
										  //
				string[] parts = item.Split("|");   // ["1", "Phone", "800"]


				Product product = new Product(int.Parse(parts[0]), parts[1], decimal.Parse(parts[2]));
				products.Add(product);

			}

			//var filtered = products.Where(x => x.Price >= 800);

			//foreach (var item in filtered)
			//{
			//	Console.WriteLine(item);
			//}


			//decimal totalprice = products.Sum(x => x.Price);
			//Console.WriteLine(totalprice);


			//Product soledmaxPrice = products.MaxBy(x=>x.Price);

			//Console.WriteLine(soledmaxPrice);


			/// addProduct   int 
			/// 


			Product newProduct = new Product();
			Console.WriteLine("enter name");
			newProduct.Name = Console.ReadLine();
			Console.WriteLine("Enter Price");
			newProduct.Price = decimal.Parse(Console.ReadLine());

			int maxid = products.Max(x => x.Id);
			
			int newId = ++maxid;

			newProduct.Id = newId;  // todo 


			File.AppendAllLines(path, [newProduct.ToString()]);



			Thread.Sleep(1000);



			string[] lines2 = File.ReadAllLines(path);

			List<Product> products2 = new List<Product>();

			foreach (var item in lines2)
			{
				//Console.WriteLine(item);  // "1|Phone|800"
				//
				string[] parts = item.Split("|");   // ["1", "Phone", "800"]


				Product product = new Product(int.Parse(parts[0]), parts[1], decimal.Parse(parts[2]));
				products2.Add(product);

			}

			foreach (var item in products2)
			{
				Console.WriteLine(item);
			}
		}
	}
}
