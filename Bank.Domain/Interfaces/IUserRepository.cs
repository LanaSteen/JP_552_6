using Bank.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bank.Domain.Interfaces
{
	public interface IUserRepository
	{
	   public void CreateUser(User user);
	}
}
