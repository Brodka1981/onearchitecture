using Aruba.Business.ReadModel.Enums;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FWBulkProvisioningImportOrdersResult
    {
        public int Picked { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        //public int InError { get; set; }
        public List<FWBulkProvisioningImportOrdersDetail> Details { get; set; }
    }

    public class FWBulkProvisioningImportOrdersDetail
    {
        public int FileId { get; set; }
        public string FileName { get; set; }
        public string FileNamePrefix { get; set; }
        public FiberServiceFastwebBulkFileTypes FileType { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }
        public string ProcessingFail { get; set; }
    }
}