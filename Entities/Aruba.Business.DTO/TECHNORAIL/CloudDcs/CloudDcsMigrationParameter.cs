using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsMigrationParameter
    {
        //12345678@aruba.it
        public List<string> Logins { get; set; }
        public bool IsAsync { get; set; }

        public CloudDcsMigrationParameter()
        {

        }
    }

    


}
