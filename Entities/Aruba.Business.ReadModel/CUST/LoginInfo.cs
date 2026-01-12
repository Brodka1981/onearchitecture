using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class LoginInfo
    {
        public int IDLogin { get; set; }
        public string Login { get; set; }
        public Nullable<int> IDAnagrafica { get; set; }
    }
}
