using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUACKINGKURSACH
{
    internal class EmployeeExpSort: IComparer<Employee>
    {
        public int Compare(Employee x, Employee y)
        {
            return x.Experience.CompareTo(y.Experience);
        }
    }
}
