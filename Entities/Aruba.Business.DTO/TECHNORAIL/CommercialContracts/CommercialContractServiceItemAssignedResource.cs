using System;

namespace Aruba.Business.DTO
{
    public class CommercialContractServiceItemAssignedResource
    {
        public int ServiceItemId { get; set; }

        public int ArticleId { get; set; }

        public string ResourceCode { get; set; }

        public DateTime? ResourceAssignDate { get; set; }

        public bool? ResourceIsCustomProduct { get; set; }

        public int Quantity { get; set; }
    }
}