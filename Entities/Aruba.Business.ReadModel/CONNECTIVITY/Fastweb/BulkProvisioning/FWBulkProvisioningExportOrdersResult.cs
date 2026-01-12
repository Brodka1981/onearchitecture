using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FWBulkProvisioningExportOrdersResult
    {
        public string ActivationOrderFilePrefix { get; set; }
        public string ActivationOrderFileName { get; set; }
        public int OrdersToExport { get; set; }
        public int OrdersExported { get; set; }
        public int OrdersExportFailed { get; set; }

        public int RequestFileId { get; set; }

        public List<FWBulkProvisioningExportOrdersDetail> Details { get; set; }
    }

    public class FWBulkProvisioningExportOrdersDetail
    {
        public int ServiceId { get; set; }
        public string Stage { get; set; }
        public string ExceptionContent { get; set; }
    }
}