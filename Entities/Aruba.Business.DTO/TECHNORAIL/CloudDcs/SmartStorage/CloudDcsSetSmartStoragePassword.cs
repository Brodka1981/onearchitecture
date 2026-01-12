using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsSetSmartStoragePassword
    {
        public string Password { get; set; }
        public int Id { get; set;}

        public CloudDcsSetSmartStoragePassword() { }

        public MyDatacenterBoxStorageSetPasswordParameter ToMyDatacenterParameter()
        {
            var result = new MyDatacenterBoxStorageSetPasswordParameter()
            {
                IdBoxStorage = this.Id,
                Password = new SecureString(Password, true)
            };

            return result;
        }
    }
}
