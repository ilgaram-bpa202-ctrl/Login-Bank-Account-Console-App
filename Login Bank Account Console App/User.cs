using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Login_Bank_Account_Console_App
{
    internal class User
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public double Balance { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public Boolean IsAdmin { get; set; }
        public Boolean IsBlocked { get; set; }
        public Boolean IsLogged { get; set; }
    }
}
