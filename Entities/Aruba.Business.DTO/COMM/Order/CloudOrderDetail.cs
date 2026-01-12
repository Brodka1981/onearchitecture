using System;

namespace Aruba.Business.DTO
{
    public class CloudOrderItemDetail
    {
        public int OrderDetailId { get; set; }
        public int CloudComputingId { get; set; }
        public int ItemsId { get; set; }
        public int StatusId { get; set; }
        public DateTime LastUdateDate { get; set; }
    }
}
