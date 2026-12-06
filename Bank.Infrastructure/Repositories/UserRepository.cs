
using Bank.Domain.Interfaces;
using Bank.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bank.Infrastructure.Repositories
{
	public class UserRepository : IUserRepository
	{
		private readonly string _path 
			= "C:\\Users\\l4nst\\Desktop\\JP_552_6\\Bank.Infrastructure\\Data\\User.txt";


		public void CreateUser(User user)
		{
			File.AppendAllLines(_path, [user.ToString()]);
		}
	}
}
