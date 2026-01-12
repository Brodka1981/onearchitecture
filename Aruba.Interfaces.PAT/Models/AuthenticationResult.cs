using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.PAT.Models
{
    public class AuthenticationResult
    {
        public string RequestToken { get; set; }
        public bool Success { get; set; }
    }
}
