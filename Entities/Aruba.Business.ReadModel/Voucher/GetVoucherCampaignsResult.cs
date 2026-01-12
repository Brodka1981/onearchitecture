using System.Collections.Generic;

namespace Aruba.Business.ReadModel.Voucher
{

    public class Campaign
    {
        public int ID { get; set; }
        public string Description { get; set; }
        public string ExternalCode { get; set; }
    }

    public class GetVoucherCampaignsResult
    {
        public List<Campaign> Campaigns { get; set; }
    }
}
