using Bank.Domain.Interfaces;
using Bank.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bank.Application.Services.Implementations
{
	public class UserService
	{

		private readonly IUserRepository _userRepository;

		public UserService(IUserRepository userRepository)
		{
			_userRepository = userRepository;
		}


		public void RegisterUser(User user)
		{
			_userRepository.CreateUser(user);
		}

		//CreateUser
	}
}
