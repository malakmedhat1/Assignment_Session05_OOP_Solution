using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session05_OOP.Question02
{
    
    internal class BasicAuthenticationService : IAuthenticationService
    {
        public bool AuthenticateUser(string username, string password)
        {
            var _users = new Dictionary<string, string>
            {
                { "admin", "password123" },
                { "user1", "mypassword" }
            };

            if (_users.ContainsKey(username) && _users[username] == password)
            {
                return true; 
            }
            return false; 

        }

        public bool AuthorizeUser(string username, string role)
        {
            var userRoles = new Dictionary<string, string>
            {
                { "admin", "Administrator" },
                { "user1", "RegularUser" }
            };
            
            if (userRoles.ContainsKey(username) && userRoles[username] == role)
            {
                return true; 
            }
            return false; 

        }
    }
}
