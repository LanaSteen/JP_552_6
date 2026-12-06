using Bank.Application.Services.Implementations;
using Bank.Domain.Models.Entities;
using Bank.Domain.Models.Enums;
using Bank.Infrastructure.Repositories;

namespace Bank.UI
{
	internal class Program
	{
		static void Main(string[] args)
		{

			User user = new User();
			user.Id = 1;	
			user.FirstName = "John";
			user.LastName = "Doe";
			user.Email = "dsf@dsds";
			user.Password = "123456";
			user.IsVerified = false;
			user.VerificationCode = "123456";
			user.Role =Role.User;
		
			UserRepository userRepository = new UserRepository();
			UserService userService = new UserService(userRepository);

			userService.RegisterUser(user);

		}
	}
}
