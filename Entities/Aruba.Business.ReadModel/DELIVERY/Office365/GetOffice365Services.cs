using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class GetOffice365Services
    {
        public GetOffice365Services()
        {
            Items = new List<Office365ServiceDetailsItem>();
        }

        public int Count { get; set; }
        public List<Office365ServiceDetailsItem> Items { get; set; }
    }
}