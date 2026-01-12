using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CustomerSmsProfileList
    {
        public List<CustomerSmsProfile> Items { get; set; }
        public int TotalRecords { get; set; }
        public bool isPersonaFisica { get; set; }
    }
}
