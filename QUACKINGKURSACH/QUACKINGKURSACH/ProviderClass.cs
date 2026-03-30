using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUACKINGKURSACH
{
    internal class ProviderClass
    {
        public int ProviderId { get; set; }
        public string ProviderName { get; set; }
        public string Contacts { get; set; }

        public static IComparer<ProviderClass> SortById { get; } = new SortByProviderId();
        public static IComparer<ProviderClass> SortByName { get; } = new SortByProviderName();
    }
}
