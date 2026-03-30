using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUACKINGKURSACH
{
    internal class Productclass
    {
        public int ProductId {  get; set; }
        public int CompanyId { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string ProductCompany { get; set; }
        public decimal Price {  get; set; } 
        public int Amount { get; set; }
        public static IComparer<Productclass> SortById { get; } = new ProdNumbSort();
        public static IComparer<Productclass> SortByName { get; } = new ProdNameSort();
        public static IComparer<Productclass> SortByPrice { get; } = new ProdPriceSort();

    }
}
