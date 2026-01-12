using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{

    public class PiracyShieldAgentItemsResult
    {
        public int? CurrentPage { get; set; }
        public int TotalRecord { get; set; }
        public List<PiracyShieldAgentItem> Items { get; set; }
    }

    public class PiracyShieldAgentItem
    {
        public string TicketId { get; set; }
        public PiracyShieldAgentProcessingStatuses PSAProcessingStatus { get; set; }
        public string Type { get; set; }
        public string Value { get; set; }
        public string ErrorDescription { get; set; }
        public DateTime? TicketCreationDate { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? LastUpdateDate { get; set; }
        public DateTime? ProcessingStartDate { get; set; }
        public DateTime? ProcessingEndDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
    }
}
