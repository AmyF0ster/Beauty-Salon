using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUACKINGKURSACH
{
    internal class ClientStaffFIOSortcs: IComparer<Employee>
    {
        public int Compare(Employee x, Employee y)
        {
            return string.Compare(x.FIO, y.FIO);
        }
    }
}
