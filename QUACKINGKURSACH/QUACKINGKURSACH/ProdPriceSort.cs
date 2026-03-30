using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUACKINGKURSACH
{
    internal class ProdPriceSort: IComparer<Productclass>
    {
        public int Compare(Productclass x, Productclass y)
        {
            return decimal.Compare(x.Price, y.Price);
        }
    }
}
