using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUACKINGKURSACH
{
    internal class AppointmentPriceSort: IComparer<Appointmentclass>
    {
        public int Compare(Appointmentclass x, Appointmentclass y)
        {
            return decimal.Compare(x.Price, x.Price);
        }
    }
}
