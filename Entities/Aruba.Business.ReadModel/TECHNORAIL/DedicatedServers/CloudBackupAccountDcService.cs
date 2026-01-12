using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudBackupAccountDcService
    {        
        public int DcServiceId { get; set; }
        public string DcServiceName { get; set; }
        public int CustomerId { get; set; }
        public string CustomerEmail { get; set; }        
    }
}
