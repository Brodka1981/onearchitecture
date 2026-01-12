using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.ESecurity.DocFly
{
    public class CreateSubConservationServicesDocFlyImportRequest
    {
        public string Username { get; set; }
        public DateTime ExpireDate { get; set; }
        public string Email { get; set; }
    }
}
