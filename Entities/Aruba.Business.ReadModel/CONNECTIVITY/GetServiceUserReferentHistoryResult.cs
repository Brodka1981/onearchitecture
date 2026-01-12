using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.CONNECTIVITY
{
    public class GetServiceUserReferentHistoryResult
    {
        public int ID { get; set; }
        public Nullable<int> FiberServiceID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string PhoneNumberCountryCode { get; set; }
        public string Login { get; set; }
        public string IPAddress { get; set; }
        public Nullable<System.DateTime> UpdateDate { get; set; }
    }
}
