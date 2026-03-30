using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUACKINGKURSACH
{
    internal class Authorization
    {
        string password;
        string login;
        string role;
        public string Password
        {
            get { return password; }
            set { password = value; }
        }
        public string Login
        {
            get { return login; }
            set { login = value; }
        }
        public string Role
        {
            get { return role; }
            set { role = value; }
        }
        public Authorization() : this("dom", "1234", "user ")
        { }
        public Authorization(string log, string pass, string role)
        {
            Password = pass;
            Login = log;
            Role = role;
        }
        public override bool Equals(object obj)
        {
            if (obj is Authorization other)
            {
                return Login == other.Login &&
                       Password == other.Password &&
                       Role == other.Role;
            }
            return false;
        }
        public static IComparer<Authorization> SortByLogin { get; } = new UserLoginSort();
        public static IComparer<Authorization> SortByRole { get; } = new UserRoleSort();
    }
}
