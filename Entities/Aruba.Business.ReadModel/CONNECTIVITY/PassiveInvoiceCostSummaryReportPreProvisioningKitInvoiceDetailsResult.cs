using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceCostSummaryReportPreProvisioningKitInvoiceDetailsResult
    {
        public List<PassiveInvoiceCostSummaryReportFixedInvoiceDetailsItem> Items { get; set; } = new List<PassiveInvoiceCostSummaryReportFixedInvoiceDetailsItem>();
        public DateTime? ReferenceDate { get; set; }
    }
}
