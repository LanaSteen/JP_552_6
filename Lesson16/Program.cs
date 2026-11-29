using System.Collections;

namespace Lesson16
{
	internal class Program
	{
		static void Main(string[] args)
		{

			#region IList

			//List<User> users = new List<User>();

			//users.Add(new User
			//{
			//	Id = 10,
			//	Name = "John",
			//	Email = "sddsd"

			//});

			//users.Add(new User
			//{
			//	Id = 2,
			//	Name = "Jane",
			//	Email = "sddsd"

			//});

			//users.Add(new User
			//{
			//	Id = 3,
			//	Name = "James",
			//	Email = "sddsd"

			//});

			//var sorted = users.CustomSortAsc();

			//sorted.Print();



			#endregion


			//HashSet<int> numbers = new HashSet<int>();
			//numbers.Add(1);
			//numbers.Add(2);
			//numbers.Add(3);
			//numbers.Add(4);
			//numbers.Add(5);
			//numbers.Add(1);


			//foreach (var item in numbers)
			//{
			//	Console.WriteLine(item);
			//}


			//// აიღე არაი და მხოლოდ უნიკალურები ამოღე არაიდან

			//int[] uniqueNumbers = [20,20,30,60,50,20,20];

			//var unique = uniqueNumbers.ToHashSet();

			//foreach (var item in unique)
			//{
			//	Console.WriteLine(item);
			//}



			//LINQ


			//FIFO  - first in first out
			//Queue<int> numbers = new Queue<int>();

			//numbers.Enqueue(10);
			//numbers.Enqueue(30);
			//numbers.Enqueue(40);

			//numbers.Peek(); // 10

			//numbers.Dequeue(); // 10
			//numbers.Peek(); // 30




			//LIFO - last in first out

			//Stack<int> numbers2 = new Stack<int>();

			//numbers2.Push(10);
			//numbers2.Peek();
			//numbers2.Pop();


			//Print();


			//void Print()
			//{
			//	Console.WriteLine("hi");
			//	Print();
			//}
			Console.WriteLine(Power(2, 3));

		}

		//    2 ^ 3 
		//2 * 2 ^ 2
		//2 * 2 ^ 1
		//    2


		static int Power(int num, int pow)
		{
			if (pow == 1)
			{
				return num;
			}
			//2 ^ 1
			return num * Power(num, pow - 1);
		}


		//!5 = 5 * 4 * 3 * 2 * 1

		//!4 = 4 * 3 * 2 * 1
		//!3 = 3 * 2 * 1
		//!2 = 2 * 1
		//!1

	static int Factorial(int num)
	{

			if (num == 1)
			{
				return num;

			}
			return num * Factorial(num - 1);
		}

	
    }


}

