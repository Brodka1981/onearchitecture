using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractOrderDetail
    {
        public int OrderId { get; set; }
        public string OrderDescription { get; set; }
        public DateTime? OrderDate { get; set; }
        public string ClientName { get; set; }
        public List<CommercialContractItem> Items { get; set; }
    }
}