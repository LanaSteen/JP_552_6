using Lesson18.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson18.Menus
{
	internal class AdminMenu
	{
		private readonly string _path = "C:\\Users\\l4nst\\Desktop\\JP_552_6\\Lesson18\\Data\\CarData.txt";

		public void ShowMenu()
		{
			//1 showall
			//2 add
			// 3 search
			// 0 exit
			string choice = "";

			while (choice != "0")
			{
				Console.WriteLine("1. Show all");
				Console.WriteLine("2. Add");
				Console.WriteLine("3. Search");
				Console.WriteLine("4. Update");
				Console.WriteLine("0. Exit");

				Console.WriteLine("Enter your choice: ");
				choice = Console.ReadLine();

				switch(choice)
				{
					case "1":
						Console.ForegroundColor = ConsoleColor.Green;
						ShowAll(GetAllCars());
						Console.ResetColor();
						break;
					case "2":
						Console.ForegroundColor = ConsoleColor.Blue;
						AddCar();
						Console.ResetColor();
						break;
					case "3":
						Console.BackgroundColor = ConsoleColor.Red;
						Search();
						Console.ResetColor();
						break;
					case "4":

						UpdateCar();
						break;

					case "5":
						DeleteCar();
						break;

					default: 
						Console.WriteLine("Invalid input try again");
						break;

				}


			}

			
		}


		private void Search()
		{
			Console.WriteLine("Enter search keyword");
			string search = Console.ReadLine();
			var cars = GetAllCars();
			List<Car> filtered = 
				cars.Where(x => x.Brand.ToLower().Contains(search.ToLower())).ToList();

			if(filtered.Count > 0)
			{
				ShowAll(filtered);
			}
			else
			{
				Console.WriteLine("No cars found");
			}

			

		}  

		private List<Car> GetAllCars()
		{
			var lines = File.ReadAllLines(_path);
			List<Car> cars = new List<Car>();
			foreach (var item in lines)
			{
				Car car = new();
				var parts = item.Split("|");
				car.Brand = parts[0];
				car.Model = parts[1];
				car.ReleaseYear = int.Parse(parts[2]);
				car.Price = decimal.Parse(parts[3]);
				car.Color = Enum.Parse<Color>(parts[4]);

				cars.Add(car);
			}

			return cars;

		}
		private void ShowAll(List<Car> cars)
		{
			//var cars = GetAllCars();


			foreach (var item in cars)
			{
				Console.WriteLine(item);
			}

		}
	
	    private void AddCar()
		{
			Car car = new Car();
			Console.WriteLine("Enter brand");
			car.Brand = Console.ReadLine();
			Console.WriteLine("Enter Model");
			car.Model = Console.ReadLine();
			Console.WriteLine("Enter Year");
			car.ReleaseYear = int.Parse(Console.ReadLine());
			Console.WriteLine("Enter Price");
			car.Price = decimal.Parse(Console.ReadLine());
			Console.WriteLine("Enter Color");
			car.Color = Enum.Parse<Color>(Console.ReadLine());


			File.AppendAllLines(_path, [car.ToString()]);
		}

		private void UpdateCar()
		{
			Console.WriteLine("Enter car brand");
			string userenter = Console.ReadLine();

			var cars = GetAllCars();

			var cartoChage = cars.FirstOrDefault(x => x.Brand == userenter);
			Console.WriteLine("Enter chaned proce");
			cartoChage.Price = decimal.Parse(Console.ReadLine());


			var lines = cars.Select(x => x.ToString());

			File.WriteAllLines(_path, lines);

		}

		private void DeleteCar()
		{

			Console.WriteLine("Enter car brand");
			string userenter = Console.ReadLine();

			List<Car> cars = GetAllCars();

			var carToDelete = cars.FirstOrDefault(x => x.Brand == userenter);

			cars.Remove(carToDelete);

			var lines = cars.Select(x => x.ToString());
			File.WriteAllLines(_path, lines);

		}




	}
}
