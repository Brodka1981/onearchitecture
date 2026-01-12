using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class CommercialContractAssignedService
    {
        public int CommContractServiceId { get; set; }
        public int ServiceId { get; set; }
        public Enums.CommContractsServiceType ServiceType { get; set; }
        public string ServiceDescription { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public int StatusId { get; set; }
        public List<int> OrdersInserted { get; set; }   
    }
}
