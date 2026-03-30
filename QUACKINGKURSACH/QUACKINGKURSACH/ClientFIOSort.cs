using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUACKINGKURSACH
{
    internal class ClientFIOSort: IComparer<Appointmentclass>
    {
        private List<Client> clients;

        public ClientFIOSort()
        {
            Clients a = new Clients();
            clients = a.GetClient();
        }

        private string GetFIO(int clientId)
        {
            foreach (Client emp in clients)
            {
                if (emp.Id == clientId)
                    return emp.FIO;
            }
            return string.Empty;
        }

        public int Compare(Appointmentclass x, Appointmentclass y)
        {
            string xName = GetFIO(x.ClientId);
            string yName = GetFIO(y.ClientId);
            return string.Compare(xName, yName, StringComparison.OrdinalIgnoreCase);
        }
    }
}
