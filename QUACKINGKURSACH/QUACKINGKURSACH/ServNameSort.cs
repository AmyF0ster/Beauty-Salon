using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUACKINGKURSACH
{
    internal class ServNameSort: IComparer<ServiceClass>
    {
        public int Compare(ServiceClass x, ServiceClass y)
        {
            return string.Compare(x.Name, y.Name);
        }
    }
}
