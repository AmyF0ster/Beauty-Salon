using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUACKINGKURSACH
{
    internal class ServiceClass
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public static IComparer<ServiceClass> SortById { get; } = new ServIdSort();
        public static IComparer<ServiceClass> SortByName { get; } = new ServNameSort();
        public static IComparer<ServiceClass> SortByPrice { get; } = new ServPriceSort();
    }
}
