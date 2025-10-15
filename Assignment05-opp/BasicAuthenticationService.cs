using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment05_opp
{
    internal class BasicAuthenticationService : IAuthenticationService
    {
        private string storedUsername = "admin";
        private string storedPassword = "1234";
        private string storedRole = "Admin";
        public bool AuthenticateUser(string username, string password)
        {
           if(username == storedUsername && password == storedPassword)
           {
                Console.WriteLine("User Login successfully.");
                return true;
           }
           else
           {
                Console.WriteLine("Invalid UserName or Password");
                return false;
           }
        }

        public bool AuthorizeUser(string username, string role)
        {
            if (username == storedUsername && role == storedRole)
            {
                Console.WriteLine("User have a role: " + role);
                return true;
            }
            else
            {
                Console.WriteLine("User doesn't have a role.");
                return false;
            }
        }
    }
}
