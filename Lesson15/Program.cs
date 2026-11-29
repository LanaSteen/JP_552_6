namespace Lesson15
{
	internal class Program
	{
		static void Main(string[] args)
		{
			

			List<int> list = new List<int>() {20,30,60 };
			int[] arrr3 = [20, 30];


			arrr3.Print();
			list.Print();

			list.Add(1000);   ///20 30 60 1000
			list.Count();    // 4

			foreach (var item in list)
			{
				Console.WriteLine(item);
			}

			for (int i = 0; i < list.Count(); i++)
			{
				Console.WriteLine(list[i]);
			}

			Console.WriteLine(list[1]);
			list.Remove(20);
			list.AddRange(20, 60, 30);

				int[] numbers = [02, 30, 60];

			list.AddRange(numbers);
			list.RemoveRange(0,2);

			list.RemoveAll(x=> x==20);
			list.RemoveAt(0);


			List<int> newList = new List<int>() { };
			newList.Add(10);
			newList.Add(12);
			newList.Add(150);
			newList.Add(11);
			newList.Add(10);
			newList.Add(10);
			newList.Add(10);
			newList.Add(10);
			newList.Add(10);
			newList.Add(10);
			newList.Add(10);
			
			//newList.AddRange(1,2,3,6,5);
			Console.WriteLine(newList.Count);
			Console.WriteLine(newList.Capacity);


		    newList.TrimExcess();
			Console.WriteLine(newList.Count);
			Console.WriteLine(newList.Capacity);

			int[] arr = [10, 20, 30];
			List<int> newList2 = arr.ToList();  // 10 20 30
			newList2.Add(50);
			newList2.Add(60);
			var newArr2 = newList2.ToArray();  // 10 20 30 50 60


			//შექმენით სახელების ლისტი მომხმარეელს
			//შემოაყვენინეთ სახელი 10 ჯერ და შეინახეთ ლისტში
			//ბოლოს დაბეჭდეთ მთელი ლისტის ელემენტები




		}

	}
}
