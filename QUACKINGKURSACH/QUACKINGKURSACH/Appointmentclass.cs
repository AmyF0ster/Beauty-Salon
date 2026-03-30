using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUACKINGKURSACH
{
    internal class Appointmentclass
    {
        public int AppointmentId { get; set; }
        public int ClientId { get; set; }
        public int EmployeeId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
        
        public static IComparer<Appointmentclass> SortByEmployeeName { get; } = new EmployeeFIOSort();
        public static IComparer<Appointmentclass> SortByClientName { get; } = new ClientFIOSort();
        public static IComparer<Appointmentclass> SortByPrice{ get; } = new AppointmentPriceSort();


    }
}
