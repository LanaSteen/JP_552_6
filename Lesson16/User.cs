using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson16
{
	internal class User : IComparable<User>
	{
		
		public int Id { get; set; }

		public string Name { get; set; }

		public string Email { get; set; }

		public int CompareTo(User other)
		{
			return Id.CompareTo(other.Id);
		}

		public override string? ToString()
		{
			return $"{Id}: {Name} - {Email}";
		}
	}
}
