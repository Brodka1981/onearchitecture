using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba;

namespace Aruba.Business.DTO
{
    public class ChangePassword
    {
        public int IdAnagrafica { get; set; }
        public string Login { get; set; }
        public SecureString Password { get; set; }
        public SecureString CurrentPassword { get; set; }

    }
}
