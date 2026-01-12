using Aruba.Business.ReadModel.Enums;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FWBulkProvisioningArchiveOrdersResult
    {
        public int ArchivePicked { get; set; }
        public int ArchiveProcessed { get; set; }
        public int ArchiveError { get; set; }
        public string ArchiveException { get; set; }
        public List<FWBulkProvisioningArchiveOrdersDetail> ArchiveDetails { get; set; }

        public int DeletePicked { get; set; }
        public int DeleteProcessed { get; set; }
        public int DeleteError { get; set; }
        public string DeleteException { get; set; }
        public List<FWBulkProvisioningArchiveOrdersDetail> DeleteDetails { get; set; }
    }

    public class FWBulkProvisioningArchiveOrdersDetail
    {
        public int FileId { get; set; }
        public string FileName { get; set; }
        public FiberServiceFastwebBulkFileKinds FileKind { get; set; }

        public bool IsSuccess { get; set; }
        public string ExceptionContent { get; set; }
    }
}