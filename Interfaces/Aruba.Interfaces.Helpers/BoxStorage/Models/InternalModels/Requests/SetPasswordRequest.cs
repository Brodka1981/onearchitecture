using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.BoxStorage.Models.InternalModels.Requests
{
    internal class SetPasswordRequest
    {
        public string pwd { get; set; }

        public SetPasswordRequest() { }

        public SetPasswordRequest(string password) 
        { 
            pwd = password;
        }
    }
}
