using System;

namespace Aruba.Business.DTO
{
    public class ModifiedCustomerContactDataCore : ModifiedCustomerContactData
    {
        public int SubjectLegalTypeID { get; set; }
        public DateTime BirthDate { get; set; }
        public int IdentityType { get; set; }
    }
}
