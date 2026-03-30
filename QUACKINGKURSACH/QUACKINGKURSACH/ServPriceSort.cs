using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUACKINGKURSACH
{
    internal class ServPriceSort: IComparer<ServiceClass>
    {
        public int Compare(ServiceClass x, ServiceClass y)
        {
            return decimal.Compare(x.Price, y.Price);
        }
    }
}
