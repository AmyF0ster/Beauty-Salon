using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUACKINGKURSACH
{
    internal class SortByProviderId: IComparer<ProviderClass>
    {
        public int Compare(ProviderClass x, ProviderClass y)
        {
            return x.ProviderId.CompareTo(y.ProviderId);
        }
    }
}
