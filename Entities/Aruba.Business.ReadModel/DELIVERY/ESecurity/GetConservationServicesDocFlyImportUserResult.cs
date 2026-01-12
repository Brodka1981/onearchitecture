using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.DELIVERY.ESecurity
{
    public class GetConservationServicesDocFlyImportUserResult
    {
        public int ID { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public DateTime? ExpireDate { get; set; }
        public bool Enabled { get; set; }
        public int? ServiceId { get; set; }
    }
}
