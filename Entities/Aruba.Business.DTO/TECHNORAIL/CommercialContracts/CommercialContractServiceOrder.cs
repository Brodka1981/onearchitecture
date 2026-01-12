using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CommercialContractServiceOrder
    {
        public CommercialContractServiceOrder(int commContractServiceId)
        {
            this.CommContractServiceId = commContractServiceId;
            this.Articles = new List<DTO.CommercialContractServiceOrderItem>();
            this.ServicesAssigned = new List<CommercialContractAssignedService>();
        }
        public int OrderInserted { get; set; }
        public int CommContractServiceId { get; set; }
        public int ServiceQuantity { get; set; }
        public int ServiceArticleID { get; set; }
        public string ServiceName { get; set; }
        public string ServiceDescription { get; set; }
        public bool IsCustom { get; set; }
        public List<DTO.CommercialContractServiceOrderItem> Articles { get; set; }
        public List<CommercialContractAssignedService> ServicesAssigned { get; set; }
        public Enums.CommContractsServiceType ServiceType { get; set; }
        public Enums.CommContractsOrderType OrderType { get; set; }
        public int? PaymentTypeId { get; set; }
        public bool PaymentIsAnticipated { get; set; }
    }
}
