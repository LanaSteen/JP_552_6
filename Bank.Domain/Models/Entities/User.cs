
using Bank.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bank.Domain.Models.Entities
{
	public class User
	{
		public int Id { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string Email { get; set; }
		public string Password { get; set; }
		public string VerificationCode { get; set; }
		public bool IsVerified  { get; set; }

		public Role	Role { get; set; }

		public override string? ToString()
		{
			return $"{Id}|{FirstName}|{LastName}|{Email}|{Password}|{VerificationCode}|{IsVerified}|{Role}";
		}
	}
}
