using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson16
{
	internal static class CollectionHelper
	{

		public static void Print<T>(this IList<T> coll)
		{
			foreach (var item in coll)
			{
				Console.WriteLine(item);
			}
		}

		public static List<T> CustomSort<T>(this IList<T> coll) where T : IComparable<T>
		{

			for (int j = 0; j < coll.Count; j++)
			{
				for (int i = 0; i < coll.Count - 1; i++)
				{
					if (coll[i].CompareTo(coll[i + 1]) < 0)
					{
						T temp = coll[i];
						coll[i] = coll[i + 1];
						coll[i + 1] = temp;
					}
				}
			}
		
			

			return coll.ToList();
		}


		public static List<T> CustomSortAsc<T>(this IList<T> coll) where T : IComparable<T>
		{



			for (int j = 0; j < coll.Count; j++)
			{
				for (int i = 0; i < coll.Count - 1; i++)
				{
					if (coll[i].CompareTo(coll[i + 1]) > 0)
					{
						T temp = coll[i];
						coll[i] = coll[i + 1];
						coll[i + 1] = temp;
					}
				}
			}



			return coll.ToList();
		}
	}
}
