using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUACKINGKURSACH
{
    internal class EmployeeFIOSort: IComparer<Appointmentclass>
    {
        private List<Employee> _employees;

        public EmployeeFIOSort()
        {
            Staff a = new Staff();
            _employees = a.GetStaff();
        }

        private string GetFIO(int employeeId)
        {
            foreach (Employee emp in _employees)
            {
                if (emp.Id == employeeId)
                    return emp.FIO; 
            }
            return string.Empty;
        }

        public int Compare(Appointmentclass x, Appointmentclass y)
        {
            string xName = GetFIO(x.EmployeeId);
            string yName = GetFIO(y.EmployeeId);
            return string.Compare(xName, yName, StringComparison.OrdinalIgnoreCase);
        }
    }
}

