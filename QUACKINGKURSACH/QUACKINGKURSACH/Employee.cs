using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUACKINGKURSACH
{
    internal class Employee
    {
        public string Phone { get; set; }
        public string FIO { get; set; }
        public string Experience { get; set; }
        public int Id { get; set; }

        public static IComparer<Employee> SortByFIO { get; } = new ClientStaffFIOSortcs();
        public static IComparer<Employee> SortById { get; } = new EmployeeIdSort();
        public static IComparer<Employee> SortByExp { get; } = new EmployeeExpSort();
    }
}
