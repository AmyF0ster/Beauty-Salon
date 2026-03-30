using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUACKINGKURSACH
{
    internal class UserLoginSort: IComparer<Authorization>
    {
        public int Compare(Authorization x, Authorization y)
        {
            return string.Compare(x.Login, y.Login);
        }
    }
}
